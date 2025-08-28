using System.ComponentModel.DataAnnotations;

namespace Core.ViewModels.Requests.Identity
{
    public class LoginGoogleRequest
    {
        [Required]
        public string AccessToken { get; set; }
    }
}
