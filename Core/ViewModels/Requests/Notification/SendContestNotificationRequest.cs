using System.ComponentModel.DataAnnotations;

namespace Core.ViewModels.Requests.Notification
{
    public class SendContestNotificationRequest
    {
        [Required]
        public Guid ContestId { get; set; }

        [Required]
        public required string Subject { get; set; }

        public string? Message { get; set; }
    }
}
