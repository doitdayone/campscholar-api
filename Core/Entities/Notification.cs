using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{
    public class Notification
    {
        [Key]
        public Guid Id { get; set; }

        public Guid SenderId { get; set; }

        public string? Message { get; set; }

        public required string Subject { get; set; }

        public DateTime CreatedDate { get; set; }

        public Guid? ContestId { get; set; }

        public Guid? TeamId { get; set; }

        [ForeignKey(nameof(SenderId))]
        public virtual User? Sender { get; set; }

        public virtual ICollection<NotificationMapping>? NotificationMappings { get; set; }
    }
}
