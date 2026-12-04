using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RMS.BLL.Services;

namespace RMS.Web.Services
{
    /// <summary>
    /// Tiến trình nền chạy hằng ngày vào khung giờ cấu hình để quét các tin tuyển dụng MỚI
    /// trong khoảng thời gian LookbackHours (mặc định 24 giờ) và gửi Email tổng hợp cho ứng viên.
    /// </summary>
    public class JobAlertHostedService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IConfiguration _configuration;
        private readonly ILogger<JobAlertHostedService> _logger;

        public JobAlertHostedService(
            IServiceProvider serviceProvider,
            IConfiguration configuration,
            ILogger<JobAlertHostedService> logger)
        {
            _serviceProvider = serviceProvider;
            _configuration = configuration;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            int runAtHour = _configuration.GetValue<int?>("JobAlertSchedule:RunAtHour") ?? 8;
            int runAtMinute = _configuration.GetValue<int?>("JobAlertSchedule:RunAtMinute") ?? 0;
            int lookbackHours = _configuration.GetValue<int?>("JobAlertSchedule:LookbackHours") ?? 24;
            string baseUrl = _configuration.GetValue<string>("JobAlertSchedule:BaseUrl") ?? "https://localhost:50992";

            _logger.LogInformation(
                "JobAlertHostedService đã khởi động (chạy hằng ngày lúc {Hour:D2}:{Minute:D2}, quét tin mới trong {Hours} giờ qua).",
                runAtHour, runAtMinute, lookbackHours);

            while (!stoppingToken.IsCancellationRequested)
            {
                var now = DateTime.Now;
                var nextRun = new DateTime(now.Year, now.Month, now.Day, runAtHour, runAtMinute, 0);
                if (now >= nextRun)
                {
                    nextRun = nextRun.AddDays(1);
                }

                var delay = nextRun - now;
                _logger.LogInformation("JobAlertHostedService sẽ quét và gửi email lúc {NextRun}.", nextRun);

                try
                {
                    await Task.Delay(delay, stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }

                try
                {
                    using var scope = _serviceProvider.CreateScope();
                    var alertService = scope.ServiceProvider.GetRequiredService<IJobAlertService>();
                    int sentCount = await alertService.SendDailyJobAlertEmailsAsync(TimeSpan.FromHours(lookbackHours), baseUrl);
                    _logger.LogInformation("JobAlertHostedService đã hoàn tất quét tin mới và gửi {Count} email thông báo Job Alert.", sentCount);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Lỗi xảy ra trong tiến trình JobAlertHostedService.");
                }
            }
        }
    }
}
