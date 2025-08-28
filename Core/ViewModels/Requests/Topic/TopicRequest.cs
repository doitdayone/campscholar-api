using CleanBase.Core.ViewModels.Request.Base;
using System.ComponentModel.DataAnnotations;

namespace Core.ViewModels.Requests.Topic
{
    public class TopicRequest : EntityRequestBase
    {
        [Required]
        public bool IsExamMode { get; set; }
    }
}
