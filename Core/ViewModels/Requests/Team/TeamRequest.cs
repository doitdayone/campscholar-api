using CleanBase.Core.ViewModels.Request.Base;
using System.ComponentModel.DataAnnotations;

namespace Core.ViewModels.Requests.Team
{
    public class TeamRequest : EntityRequestBase
    {
        public Guid ContestId { get; set; }
    }
}
