using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RMS.BLL.Services;

namespace RMS.Web.Services
{
    /// <summary>
    /// Tác vụ nền định kỳ kiểm tra hết hạn Placement (ghim Top/Section) và Subscription của Doanh nghiệp.
    /// </summary>
    public class SubscriptionMaintenanceHostedService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<SubscriptionMaintenanceHostedService> _logger;

        public SubscriptionMaintenanceHostedService(
            IServiceProvider serviceProvider,
            ILogger<SubscriptionMaintenanceHostedService> logger)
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
                        var curation = scope.ServiceProvider.GetRequiredService<ICurationService>();
                        var subscription = scope.ServiceProvider.GetRequiredService<ISubscriptionService>();

                        int expiredPlacements = curation.ExpireOutdatedPlacements();
                        int expiredSubs = subscription.ExpireOutdatedSubscriptions();

                        if (expiredPlacements > 0 || expiredSubs > 0)
                        {
                            _logger.LogInformation("SubscriptionMaintenance: Đã hết hạn {Placements} placements và {Subs} subscriptions.", expiredPlacements, expiredSubs);
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Lỗi khi chạy SubscriptionMaintenanceHostedService.");
                }

                await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
            }
        }
    }
}
