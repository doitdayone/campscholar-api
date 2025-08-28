using Core.ViewModels.Responses.Topic;

namespace Core.ViewModels.Responses.ClassroomTopic
{
    public class ClassroomDetailResponse
    {
        public Guid ClassroomId { get; set; }
        public string? ClassroomName { get; set; }
        public List<TopicResponse> Topics { get; set; } = new List<TopicResponse>();
    }
}
