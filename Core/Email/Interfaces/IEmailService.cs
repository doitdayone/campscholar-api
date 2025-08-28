using Core.Email.Enums;
using Core.Email.Models;
using Core.Entities;

namespace Core.Email.Interfaces
{
    public interface IEmailService
    {
        Task SendAsync(EmailType type, string email, Dictionary<string, string> paramters);
        ClassifiedEmail Classify(EmailType type, Dictionary<string, string> paramters);
        Dictionary<string, string> GenerateEmailConfirmationParameters(User member, string token);
        Dictionary<string, string> GenerateResetPasswordParameters(User member, string token);
    }
}
