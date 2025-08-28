namespace Core.ViewModels.Responses.Notification
{
    public class NotificationHistoryResponse
    {
        public Guid Id { get; set; }

        public Guid SenderId { get; set; }

        public required string Subject { get; set; }

        public string? Message { get; set; }

        public DateTime CreatedDate { get; set; }

        public Guid? ContestId { get; set; }

        public Guid? TeamId { get; set; }
    }
}
