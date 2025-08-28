using CleanBase.Core.ViewModels.Request.Base;

namespace Core.ViewModels.Requests.ClassroomTopic
{
    public class ClassroomTopicRequest : EntityRequestBase
    {
        public required Guid ClassroomId { get; set; }
        public required Guid TopicId { get; set; }
    }
}
