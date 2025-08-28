using CleanBase.Core.ViewModels.Response.Base;

namespace Core.ViewModels.Responses.ClassroomTopic
{
    public class ClassroomTopicResponse : EntityResponseBase
    {
        public Guid ClassroomId { get; set; }
        public Guid TopicId { get; set; }
    }
}
