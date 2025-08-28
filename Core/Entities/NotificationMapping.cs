using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{
    public class NotificationMapping
    {
        public Guid ReceiverId { get; set; }

        public Guid NotificationId { get; set; }

        public bool IsRead { get; set; } = false;

        [ForeignKey(nameof(ReceiverId))]
        public virtual User? Receiver { get; set; }

        [ForeignKey(nameof(NotificationId))]
        public virtual Notification? Notification { get; set; }
    }
}
