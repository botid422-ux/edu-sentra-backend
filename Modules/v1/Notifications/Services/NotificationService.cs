using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.Notifications.Models.Dtos;
using SchoolManagement.Modules.v1.Notifications.Models.Entities;
using SchoolManagement.Modules.v1.Notifications.Models.Enums;

namespace SchoolManagement.Modules.v1.Notifications.Services
{
    public class NotificationService
    {
        private readonly ApplicationDbContext _context;

        public NotificationService(ApplicationDbContext context)
        {
            _context = context;
        }

        //=======================
        /// <summary>
        /// Creates a new notification for a user.
        /// </summary>
        public async Task<NotificationDto> CreateAsync(string userId, string title, string message,
            NotificationType notificationType, NotificationReferenceType referenceType,
            string? referenceId = null, string? schoolId = null, CancellationToken cancellationToken = default)
        {
            var entity = new Notification
            {
                Id = Guid.NewGuid().ToString(),
                ApplicationUserId = userId,
                SchoolId = schoolId,
                Title = title,
                Message = message,
                NotificationType = notificationType,
                ReferenceType = referenceType,
                ReferenceId = referenceId,
                IsRead = false,
                CreatedByUserId = userId
            };

            _context.Notifications.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return MapDto(entity);
        }

        //=======================
        /// <summary>
        /// Retrieves paginated notifications for the current user.
        /// </summary>
        public async Task<List<NotificationDto>> GetMyNotificationsAsync(string userId, NotificationListQueryDto query, CancellationToken cancellationToken = default)
        {
            query ??= new NotificationListQueryDto();
            var page = query.Page <= 0 ? 1 : query.Page;
            var pageSize = query.PageSize <= 0 ? 20 : query.PageSize;

            var notifications = _context.Notifications.AsNoTracking()
                .Where(n => n.ApplicationUserId == userId);

            if (query.IsRead.HasValue)
                notifications = notifications.Where(n => n.IsRead == query.IsRead.Value);

            if (query.NotificationType.HasValue)
                notifications = notifications.Where(n => n.NotificationType == query.NotificationType.Value);

            if (!string.IsNullOrWhiteSpace(query.SchoolId))
                notifications = notifications.Where(n => n.SchoolId == query.SchoolId);

            return await notifications
                .OrderByDescending(n => n.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(n => MapDto(n))
                .ToListAsync(cancellationToken);
        }

        //=======================
        /// <summary>
        /// Gets unread notification count for a user.
        /// </summary>
        public async Task<int> GetUnreadCountAsync(string userId, CancellationToken cancellationToken = default)
        {
            return await _context.Notifications.AsNoTracking()
                .CountAsync(n => n.ApplicationUserId == userId && !n.IsRead, cancellationToken);
        }

        //=======================
        /// <summary>
        /// Marks one or more notifications as read.
        /// </summary>
        public async Task<int> MarkAsReadAsync(string userId, MarkNotificationReadDto request, CancellationToken cancellationToken = default)
        {
            var notifications = await _context.Notifications
                .Where(n => n.ApplicationUserId == userId && request.NotificationIds.Contains(n.Id) && !n.IsRead)
                .ToListAsync(cancellationToken);

            foreach (var notification in notifications)
            {
                notification.IsRead = true;
                notification.ReadAt = DateAndTime.NP;
                notification.UpdatedAt = DateAndTime.NP;
            }

            await _context.SaveChangesAsync(cancellationToken);
            return notifications.Count;
        }

        //=======================
        /// <summary>
        /// Marks all notifications as read for a user.
        /// </summary>
        public async Task<int> MarkAllAsReadAsync(string userId, CancellationToken cancellationToken = default)
        {
            var notifications = await _context.Notifications
                .Where(n => n.ApplicationUserId == userId && !n.IsRead)
                .ToListAsync(cancellationToken);

            foreach (var notification in notifications)
            {
                notification.IsRead = true;
                notification.ReadAt = DateAndTime.NP;
                notification.UpdatedAt = DateAndTime.NP;
            }

            await _context.SaveChangesAsync(cancellationToken);
            return notifications.Count;
        }

        //=======================
        /// <summary>
        /// Deletes a specific notification.
        /// </summary>
        public async Task DeleteAsync(string notificationId, string userId, CancellationToken cancellationToken = default)
        {
            var notification = await _context.Notifications
                .FirstOrDefaultAsync(n => n.Id == notificationId && n.ApplicationUserId == userId, cancellationToken);

            if (notification == null)
                throw new NotFoundException("Notification not found.");

            _context.Notifications.Remove(notification);
            await _context.SaveChangesAsync(cancellationToken);
        }

        //=======================
        private static NotificationDto MapDto(Notification n)
        {
            return new NotificationDto
            {
                NotificationId = n.Id,
                ApplicationUserId = n.ApplicationUserId,
                SchoolId = n.SchoolId,
                Title = n.Title,
                Message = n.Message,
                NotificationType = n.NotificationType,
                ReferenceType = n.ReferenceType,
                ReferenceId = n.ReferenceId,
                IsRead = n.IsRead,
                ReadAt = n.ReadAt,
                CreatedAt = n.CreatedAt
            };
        }
    }
}
