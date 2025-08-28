using Core.Email.Constants;
using Core.Email.Enums;
using Core.Email.Interfaces;
using Core.Email.Models;

namespace Domain.Email
{
    public class EmailVerificationTemplate : IEmailClassifier
    {
        public bool Classified(EmailType type) => EmailType.Verification == type;

        public ClassifiedEmail GetEmail(IDictionary<string, string> parameters)
        {
            ClassifiedEmail classified =
                new()
                {
                    Subject = EmailSubject.Verification,
                    Body = EmailBody.Verification(parameters["fullName"], parameters["url"])
                };

            return classified;
        }
    }
}
