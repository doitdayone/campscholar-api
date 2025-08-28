using CleanBase.Core.Domain.Generic;
using Core.Entities;
using Core.ViewModels.Requests.Notification;
using Core.ViewModels.Responses.Notification;

namespace Core.Services
{
    public interface INotificationService
    {
        public Task<Notification> AddNotificationAsync(Guid senderId, NotificationRequest request, Guid? contestId = null, Guid? teamId = null);
        public Task<ListResult<NotificationResponse>> GetNotifications(GetAllNotificationsRequest request);
        public Task<List<NotificationHistoryResponse>> Get5LatestNotifications(Guid? contestId = null, Guid? teamId = null);
        public Task AddNotificationMappingAsync(Guid notificationId, Guid receiverId);
        public Task AddNotificationMappingsAsync(Guid notificationId, List<Guid> receiverIds);
        public Task UpdateNotificationMappingAsync(Guid notificationId, Guid receiverId, bool isRead);
    }
}
