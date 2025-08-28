using Microsoft.AspNetCore.SignalR;

namespace Domain.Hubs
{
    public class ContestHub : Hub
    {
        public async Task RegisterContestHub(string contestId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, contestId);
        }

        public async Task CancelContestHub(string contestId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, contestId);
        }
    }
}
