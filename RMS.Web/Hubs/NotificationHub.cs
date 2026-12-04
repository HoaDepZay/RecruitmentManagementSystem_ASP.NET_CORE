using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;
using RMS.Core.Interfaces;

namespace RMS.Web.Hubs
{
    public class NotificationHub : Hub
    {
        private readonly IUnitOfWork _unitOfWork;

        public NotificationHub(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public override async Task OnConnectedAsync()
        {
            var userIdStr = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdStr, out int userId) && userId > 0)
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, $"user_{userId}");

                var membership = _unitOfWork.CompanyMembers.GetAll()
                    .FirstOrDefault(m => m.UserId == userId);

                if (membership != null && membership.CompanyId > 0)
                {
                    await Groups.AddToGroupAsync(Context.ConnectionId, $"company_{membership.CompanyId}");
                }
            }

            await base.OnConnectedAsync();
        }

        public async Task SendNotificationToUser(string userId, string message)
        {
            if (int.TryParse(userId, out int parsedId) && parsedId > 0)
            {
                await Clients.Group($"user_{parsedId}").SendAsync("ReceiveNotification", new
                {
                    title = "Thông báo mới",
                    content = message,
                    timeAgo = "Vừa xong"
                });
            }
        }

        public async Task BroadcastNotification(string message)
        {
            await Clients.All.SendAsync("ReceiveBroadcast", message);
        }
    }
}
