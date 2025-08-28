using CleanBase.Core.ViewModels.Response.Base;

namespace Core.ViewModels.Responses.User
{
    public class AccountResponse : EntityResponseBase
    {
        public required string Name { get; set; }
        public required string Code { get; set; }
        public required string Email { get; set; }
        public string? Role { get; set; }
        public required bool IsDeleted { get; set; }
    }
}
