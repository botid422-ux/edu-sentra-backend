using SchoolManagement.Modules.v1.Notifications.Models.Enums;

namespace SchoolManagement.Modules.v1.Notifications.Models.Dtos;

public class NotificationDto
{
    public string NotificationId { get; set; } = string.Empty;
    public string ApplicationUserId { get; set; } = string.Empty;
    public string? SchoolId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public NotificationType NotificationType { get; set; }
    public NotificationReferenceType ReferenceType { get; set; }
    public string? ReferenceId { get; set; }
    public bool IsRead { get; set; }
    public DateTime? ReadAt { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class NotificationListQueryDto
{
    public string? SchoolId { get; set; }
    public bool? IsRead { get; set; }
    public NotificationType? NotificationType { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public class MarkNotificationReadDto
{
    public List<string> NotificationIds { get; set; } = new();
}

public class UnreadNotificationCountDto
{
    public int UnreadCount { get; set; }
}
