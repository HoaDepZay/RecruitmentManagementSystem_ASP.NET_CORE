using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;
using RMS.Core.Interfaces;

namespace RMS.Web.Hubs
{
    public class SignalRRealtimeNotifier : IRealtimeNotifier
    {
        private readonly IHubContext<NotificationHub> _hubContext;

        public SignalRRealtimeNotifier(IHubContext<NotificationHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public Task NotifyUserAsync(int userId, object payload)
        {
            return _hubContext.Clients.Group($"user_{userId}").SendAsync("ReceiveNotification", payload);
        }

        public Task NotifyCompanyAsync(int companyId, object payload)
        {
            return _hubContext.Clients.Group($"company_{companyId}").SendAsync("ReceiveNotification", payload);
        }
    }
}
