using System.ComponentModel.DataAnnotations;

namespace Core.ViewModels.Requests.Notification
{
    public class NotificationRequest
    {
        [Required]
        public required string Subject { get; set; }

        public string? Message { get; set; }
    }
}
