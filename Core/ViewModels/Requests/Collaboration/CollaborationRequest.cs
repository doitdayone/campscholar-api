using CleanBase.Core.ViewModels.Request.Base;

namespace Core.ViewModels.Requests.Collaboration
{
    public class CollaborationRequest : EntityRequestBase
    {
        public Guid ContestId { get; set; }
        public Guid CollaboratorId { get; set; }
    }
}
