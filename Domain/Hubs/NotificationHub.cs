using Microsoft.AspNetCore.SignalR;

namespace Domain.Hubs
{
    public class NotificationHub : Hub
    {
        public async Task IdentifyUser(string userId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, userId);
        }
    }
}
