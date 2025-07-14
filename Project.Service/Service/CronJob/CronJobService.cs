using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Project.Service.Service.UserManager.Permissons;

namespace Project.Service.Service.CronJob
{
    public class CronJobService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<CronJobService> _logger;
        private readonly TimeSpan _period = TimeSpan.FromSeconds(30); // 30 giây

        public CronJobService(
            IServiceProvider serviceProvider,
            ILogger<CronJobService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Permission Cleanup Background Service started");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await DoWorkAsync();
                    await Task.Delay(_period, stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    _logger.LogInformation("Permission Cleanup Background Service is stopping");
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred in Permission Cleanup Background Service");
                    // Tiếp tục chạy dù có lỗi
                    await Task.Delay(_period, stoppingToken);
                }
            }
        }

        private async Task DoWorkAsync()
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var permissionService = scope.ServiceProvider.GetRequiredService<IPermissionService>();

                var result = await permissionService.CleanupExpiredPermissionsAsync();

                if (result.IsSuccess)
                {
                    if (result.Data > 0)
                    {
                        _logger.LogInformation("Successfully marked {Count} permissions as expired", result.Data);
                    }
                }
                else
                {
                    _logger.LogWarning("Failed to cleanup expired permissions: {Error}", result.Error);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in DoWorkAsync");
            }
        }




        public override async Task StopAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Permission Cleanup Background Service is stopping");
            await base.StopAsync(stoppingToken);
        }
    }
}
