using CleanBase.Core.ViewModels.Response.Base;

namespace Core.ViewModels.Responses.Classroom
{
    public class ClassroomResponse : EntityResponseBase
    {
        public string? Name { get; set; }

        public Guid? CreatedBy { get; set; }
    }
}