using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Core.ViewModels.Requests.User
{
    public class UpdateUserProfileRequest
    {
        [MaxLength(160, ErrorMessage = "Bio cannot exceed 160 characters.")]
        public string? Bio { get; set; }

        public IFormFile? Avatar { get; set; }
    }
}