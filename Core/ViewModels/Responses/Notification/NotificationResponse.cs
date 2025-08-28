namespace Core.ViewModels.Responses.Notification
{
    public class NotificationResponse
    {
        public Guid Id { get; set; }

        public Guid SenderId { get; set; }

        public Guid ReceiverId { get; set; }

        public required string Subject { get; set; }

        public string? Message { get; set; }

        public DateTime CreatedDate { get; set; }

        public bool IsRead { get; set; } = false;

        public Guid? ContestId { get; set; }

        public Guid? TeamId { get; set; }
    }
}
