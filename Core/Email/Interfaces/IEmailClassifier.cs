using Core.Email.Enums;
using Core.Email.Models;

namespace Core.Email.Interfaces
{
    public interface IEmailClassifier
    {
        bool Classified(EmailType type);
        ClassifiedEmail GetEmail(IDictionary<string, string> parameters);
    }
}
