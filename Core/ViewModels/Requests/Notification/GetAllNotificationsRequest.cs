namespace Core.ViewModels.Requests.Notification
{
    public class GetAllNotificationsRequest
    {
        public Guid ReceiverId { get; set; }

        public int PageIndex { get; set; } = 0;

        public int PageSize { get; set; } = 0;
    }
}
