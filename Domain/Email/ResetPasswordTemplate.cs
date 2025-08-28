using Core.Email.Constants;
using Core.Email.Enums;
using Core.Email.Interfaces;
using Core.Email.Models;

namespace Domain.Email
{
    public class ResetPasswordTemplate : IEmailClassifier
    {
        public bool Classified(EmailType type) => EmailType.ResetPassword == type;

        public ClassifiedEmail GetEmail(IDictionary<string, string> bodyParameters)
        {
            ClassifiedEmail classified =
                new()
                {
                    Subject = EmailSubject.PasswordReset,
                    Body = EmailBody.PasswordReset(bodyParameters["fullName"], bodyParameters["url"])
                };

            return classified;
        }
    }
}
