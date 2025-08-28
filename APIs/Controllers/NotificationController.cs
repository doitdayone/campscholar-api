using CleanBase.Core.Domain.Generic;
using CleanBase.Core.ViewModels.Response;
using CleanBase.Core.ViewModels.Response.Generic;
using Core.Services;
using Core.ViewModels.Requests.Notification;
using Core.ViewModels.Responses.Notification;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace APIs.Controllers
{
    [Route("api/notifications")]
    [ApiController]
    [ApiExplorerSettings(IgnoreApi = false)]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationService _notificationService;

        public NotificationController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ActionResponse<ListResult<NotificationResponse>>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> GetNotifications([FromQuery] GetAllNotificationsRequest request)
        {
            var result = await _notificationService.GetNotifications(request);
            return Ok(new ActionResponse<ListResult<NotificationResponse>>(result));
        }

        [HttpPut("{id}/read")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ActionResponse<ListResult<NotificationResponse>>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> ReadNotification(Guid id, [FromQuery] Guid receiverId)
        {
            await _notificationService.UpdateNotificationMappingAsync(id, receiverId, true);
            return Ok(new ActionResponse<string>("Action Success"));
        }
    }
}
