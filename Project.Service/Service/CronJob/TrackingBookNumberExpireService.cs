using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Project.Service.Service.TrackingBookNumberManager;

namespace Project.Service.Service.CronJob
{
	public class TrackingBookNumberExpireService : BackgroundService
	{
		private readonly IServiceProvider _serviceProvider;
		private readonly ILogger<TrackingBookNumberExpireService> _logger;
		private readonly TimeSpan _period = TimeSpan.FromSeconds(30);

        public TrackingBookNumberExpireService(IServiceProvider serviceProvider, ILogger<TrackingBookNumberExpireService> logger)
		{
			_serviceProvider = serviceProvider;
			_logger = logger;
		}

		protected override async Task ExecuteAsync(CancellationToken stoppingToken)
		{
			_logger.LogInformation("TrackingBookNumberExpireService started");
			while (!stoppingToken.IsCancellationRequested)
			{
				try
				{
					using var scope = _serviceProvider.CreateScope();
					var service = scope.ServiceProvider.GetRequiredService<ITrackingBookNumberService>();
					var result = await service.AutoExpireAsync();
					if (result.IsSuccess && result.Data > 0)
					{
						_logger.LogInformation("Auto expired {Count} tracking book numbers", result.Data);
					}
					else if (!result.IsSuccess)
					{
						_logger.LogWarning("Auto expire failed: {Error}", result.Error);
					}
				}
				catch (Exception ex)
				{
					_logger.LogError(ex, "Error occurred in TrackingBookNumberExpireService");
				}
				await Task.Delay(_period, stoppingToken);
			}
		}
	}
}


