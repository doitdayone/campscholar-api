using Core.ViewModels.Responses.Topic;

namespace Core.ViewModels.Responses.Classroom
{
    public class ClassroomWithTopicsResponse
    {
        public Guid Id { get; set; }

        public required string Name { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime UpdatedDate { get; set; }

        public List<TopicResponse> Topics { get; set; } = [];
    }
}
