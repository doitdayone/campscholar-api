using CleanBase.Core.Constants;
using CleanBase.Core.CustomAttribute;
using CleanBase.Core.Entities.Base;
using CleanBase.Core.ViewModels.Request;
using TopicEntity = Core.Entities.Problem;

namespace Core.ViewModels.Requests.Topic
{
    public class GetAllTopicRequest : GetAllRequest
    {
        public new TopicFilter Filter { get; set; } = new();
    }

    public class TopicFilter : IFilterRequestBase
    {
        [FilterField(nameof(FilterType.Contains), nameof(TopicEntity.Name))]
        public string? Name { get; set; }
    }
}
