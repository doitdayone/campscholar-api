using CleanBase.Core.Domain.Generic;
using Core.Entities;
using Core.Services;
using Core.ViewModels.Requests.Notification;
using Core.ViewModels.Responses.Notification;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services
{
    public class NotificationService : INotificationService
    {
        private readonly AppDbContext _dbContext;

        public NotificationService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Notification> AddNotificationAsync(Guid senderId, NotificationRequest request, Guid? contestId = null, Guid? teamId = null)
        {
            var notification = new Notification
            {
                SenderId = senderId,
                Subject = request.Subject,
                Message = request.Message,
                CreatedDate = DateTime.UtcNow,
                ContestId = contestId,
                TeamId = teamId,
            };

            await _dbContext.AddAsync(notification);
            await _dbContext.SaveChangesAsync();

            return notification;
        }

        public async Task AddNotificationMappingAsync(Guid notificationId, Guid receiverId)
        {
            var notificationMappings = new NotificationMapping
            {
                NotificationId = notificationId,
                ReceiverId = receiverId,
                IsRead = false,
            };

            await _dbContext.AddRangeAsync(notificationMappings);
            await _dbContext.SaveChangesAsync();
        }

        public async Task AddNotificationMappingsAsync(Guid notificationId, List<Guid> receiverIds)
        {
            var notificationMappings = receiverIds.Select(receiverId => new NotificationMapping
            {
                NotificationId = notificationId,
                ReceiverId = receiverId,
                IsRead = false,
            });

            await _dbContext.AddRangeAsync(notificationMappings);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<List<NotificationHistoryResponse>> Get5LatestNotifications(Guid? contestId = null, Guid? teamId = null)
        {
            var query = _dbContext.Notification
                .Select(n => new NotificationHistoryResponse
                {
                    Id = n.Id,
                    Subject = n.Subject,
                    Message = n.Message,
                    CreatedDate = n.CreatedDate,
                    ContestId = n.ContestId,
                    TeamId = n.TeamId,
                    SenderId = n.SenderId,
                });

            if (contestId != null && contestId != Guid.Empty)
            {
                query = query.Where(n => n.ContestId == contestId);
            }

            if (teamId != null && teamId != Guid.Empty)
            {
                query = query.Where(n => n.TeamId == teamId);
            }

            return await query.OrderByDescending(n => n.CreatedDate)
                .Take(5)
                .ToListAsync();
        }

        public async Task<ListResult<NotificationResponse>> GetNotifications(GetAllNotificationsRequest request)
        {
            var query = _dbContext.Notification
                .SelectMany(n => n.NotificationMappings!)
                .Where(nm => nm.ReceiverId == request.ReceiverId)
                .Select(nm => new NotificationResponse
                {
                    Id = nm.NotificationId,
                    Subject = nm.Notification!.Subject,
                    Message = nm.Notification.Message,
                    CreatedDate = nm.Notification.CreatedDate,
                    IsRead = nm.IsRead,
                    ContestId = nm.Notification.ContestId,
                    TeamId = nm.Notification.TeamId,
                    ReceiverId = nm.ReceiverId,
                    SenderId = nm.Notification.SenderId,
                });

            var totalCount = await query.CountAsync();

            var notifications = await query
                .OrderByDescending(n => n.CreatedDate)
                .Skip((request.PageIndex - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();

            return new ListResult<NotificationResponse>(notifications, totalCount);
        }

        public async Task UpdateNotificationMappingAsync(Guid notificationId, Guid receiverId, bool isRead)
        {
            var notificationMapping = await _dbContext.NotificationMapping.FirstOrDefaultAsync(nm => nm.NotificationId == notificationId && nm.ReceiverId == receiverId);

            if (notificationMapping != null)
            {
                notificationMapping.IsRead = isRead;
            }

            await _dbContext.SaveChangesAsync();
        }
    }
}
