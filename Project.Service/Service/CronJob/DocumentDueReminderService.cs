using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Project.Business.Infrastructure;
using Project.Data.Entity;
using Project.Service.Service.Email.TemplateService;
using Project.Service.Service.Notifications;
using Project.Model.Model.EmailModel;
using Project.Common.Helper;

namespace Project.Service.Service.CronJob
{
    public class DocumentDueReminderService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<DocumentDueReminderService> _logger;
        private readonly IConfiguration _configuration;

        public DocumentDueReminderService(
            IServiceProvider serviceProvider,
            ILogger<DocumentDueReminderService> logger,
            IConfiguration configuration)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
            _configuration = configuration;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("DocumentDueReminderService started");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await RunOnceAsync(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in DocumentDueReminderService run");
                }

                // Wait until next run (once per day)
                var runAtHour = _configuration.GetValue<int>("DueReminder:RunAtHour", 2); // default 02:00
                var now = DateTimeOffset.Now;
                var next = new DateTimeOffset(now.Year, now.Month, now.Day, runAtHour, 0, 0, now.Offset).AddDays(1);
                var delay = next - now;
                if (delay < TimeSpan.FromMinutes(1)) delay = TimeSpan.FromHours(24);
                await Task.Delay(delay, stoppingToken);
            }
        }

        private async Task RunOnceAsync(CancellationToken stoppingToken)
        {
            using var scope = _serviceProvider.CreateScope();
            var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
            var notificationService = scope.ServiceProvider.GetRequiredService<INotificationService>();
            var emailTemplateService = scope.ServiceProvider.GetRequiredService<IEmailTemplateService>();

            var now = DateTime.Now;
            var threshold = now.AddDays(3);

            // Join documents with document_shared to get handlers and due date
            var docs = await unitOfWork.DocumentRepository.GetQuery()
                .Include(d => d.DocumentShared)
                    .ThenInclude(ds => ds.User)
                .Where(d => !d.IsDeleted && d.ProcessingEndDate != null && d.ProcessingEndDate >= now && d.ProcessingEndDate <= threshold)
                .Select(d => new
                {
                    d.Id,
                    d.Summary,
                    d.ProcessingEndDate,
                    Handlers = d.DocumentShared.Select(s => new { s.UserId, UserName = s.User.FirstName + " " + s.User.LastName, s.User.Email }).ToList()
                })
                .ToListAsync(stoppingToken);

            if (!docs.Any())
            {
                _logger.LogInformation("No documents due within 3 days found");
                return;
            }

            // Load email template once
            const string templateKeyword = "DOC_DUE_REMINDER";
            var templateDetailsResponse = await emailTemplateService.GetTemplateByKeywordAsync(templateKeyword);
            var hasTemplate = templateDetailsResponse.IsSuccess && templateDetailsResponse.Data != null;

            foreach (var doc in docs)
            {
                if (doc.Handlers == null || doc.Handlers.Count == 0) continue;

                var daysRemaining = (doc.ProcessingEndDate!.Value - now).Days;
                foreach (var handler in doc.Handlers)
                {
                    try
                    {
                        // Send in-app notification
                        var message = $"Công văn #{doc.Id} sắp đến hạn xử lý trong {daysRemaining} ngày: {doc.Summary}";
                        await notificationService.CreateNotificationAsync(
                            handler.UserId,
                            "DocumentDue",
                            message,
                            0,
                            doc.Id,
                            "Document",
                            $"/documents/{doc.Id}");

                        // Send email via template if available
                        if (hasTemplate)
                        {
                            var additional = new Dictionary<string, object>
                            {
                                { "RecipientEmail", handler.Email ?? string.Empty },
                                { "DocumentId", doc.Id },
                                { "Summary", doc.Summary ?? string.Empty },
                                { "DueDate", doc.ProcessingEndDate?.ToString("dd/MM/yyyy HH:mm") ?? string.Empty },
                                { "DaysRemaining", daysRemaining },
                                { "HandlerName", handler.UserName?.Trim() ?? string.Empty }
                            };

                            // Build parameters using template placeholders (similar to OrganizationLinkService)
                            var parameters = EmailTemplateParameterBuilder.BuildParameters(
                                additional, // use dictionary-like object
                                templateDetailsResponse.Data.AvailablePlaceholders,
                                additional);

                            var emailRequest = new EmailRequestDto
                            {
                                TemplateKeyword = templateKeyword,
                                Parameters = parameters,
                                OverrideToList = handler.Email
                            };

                            var response = await emailTemplateService.SendEmailAsync(emailRequest);
                            if (!response.IsSuccess)
                            {
                                _logger.LogError("Failed to queue due reminder email for user {Email} doc {DocId}: {Error}", handler.Email, doc.Id, response.Message);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error reminding handler {UserId} for doc {DocId}", handler.UserId, doc.Id);
                    }
                }
            }

            _logger.LogInformation("DocumentDueReminderService processed {Count} documents", docs.Count);
        }
    }
}



