using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Project.Service.Service.OrganizationManager.OrganizationAndLink;

namespace Project.Service.Service.CronJob
{
    public class TokenCleanupService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<TokenCleanupService> _logger;
        private readonly TimeSpan _period = TimeSpan.FromHours(24); // Chạy mỗi 24 giờ

        public TokenCleanupService(IServiceProvider serviceProvider, ILogger<TokenCleanupService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var organizationLinkService = scope.ServiceProvider
                            .GetRequiredService<IOrganizationLinkService>();

                        var cleanedCount = await organizationLinkService.CleanupExpiredTokensAsync();

                        if (cleanedCount > 0)
                        {
                            _logger.LogInformation("Cleaned up {Count} expired tokens", cleanedCount);
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error during token cleanup");
                }

                await Task.Delay(_period, stoppingToken);
            }
        }
    }
}