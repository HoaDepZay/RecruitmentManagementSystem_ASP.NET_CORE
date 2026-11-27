using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RMS.BLL.Services;

namespace RMS.Web.Services
{
    public class JobExpireHostedService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<JobExpireHostedService> _logger;

        public JobExpireHostedService(IServiceProvider serviceProvider, ILogger<JobExpireHostedService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("JobExpireHostedService đã bắt đầu chạy.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var scheduler = scope.ServiceProvider.GetRequiredService<JobExpireScheduler>();
                        scheduler.ExpireOutdatedJobs();
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Lỗi xảy ra trong tiến trình JobExpireHostedService.");
                }

                // Chạy kiểm tra mỗi 1 giờ
                await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
            }
        }
    }
}
