using Microsoft.AspNetCore.SignalR;

namespace RMS.Web.Hubs
{
    // C?u hình Hub SignalR d? d?y thông báo Real-time
    public class NotificationHub : Hub
    {
        // G?i thông báo t?i m?t user c? th? (d?a vào ConnectionId ho?c UserId)
        public void SendNotificationToUser(string userId, string message)
        {
            // Clients.User(userId) yêu c?u c?u hình IUserIdProvider trong Startup.cs
            Clients.User(userId).SendAsync("receiveNotification", message);
        }
    }
}
