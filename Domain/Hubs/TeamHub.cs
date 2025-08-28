using Microsoft.AspNetCore.SignalR;

namespace Domain.Hubs
{
    public class TeamHub : Hub
    {
        public async Task JoinTeam(string teamId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, teamId);
        }

        public async Task LeaveTeam(string teamId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, teamId);
        }
    }
}
