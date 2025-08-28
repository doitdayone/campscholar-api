using System.ComponentModel.DataAnnotations;

namespace Core.ViewModels.Requests.Team
{
    public class InvitationRequest
    {
        [Required]
        public Guid TeamId { get; set; }
        [Required]
        public Guid UserId { get; set; }
    }
}
