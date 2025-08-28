using CleanBase.Core.ViewModels.Response.Base;

namespace Core.ViewModels.Responses.User
{
    public class AuthorResponse : EntityResponseBase
    {
        public required string Name { get; set; }
    }
}
