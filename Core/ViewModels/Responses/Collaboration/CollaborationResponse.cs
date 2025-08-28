using CleanBase.Core.ViewModels.Response.Base;
using System;

namespace Core.ViewModels.Responses.Collaboration
{
    public class CollaborationResponse : EntityAuditResponseBase
    {
        public Guid ContestId { get; set; }
        public Guid CollaboratorId { get; set; }
    }
}
