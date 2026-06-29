using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Notifications.Models.Enums;
using SchoolManagement.Modules.v1.Schools.Models.Entities;

namespace SchoolManagement.Modules.v1.Notifications.Models.Entities
{
    public class Notification : AuditableEntity
    {
        public string ApplicationUserId { get; set; } = string.Empty;
        public string? SchoolId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public NotificationType NotificationType { get; set; }
        public NotificationReferenceType ReferenceType { get; set; }
        public string? ReferenceId { get; set; }
        public bool IsRead { get; set; }
        public DateTime? ReadAt{ get; set; }

        public ApplicationUser? ApplicationUser { get; set; }
        public School? School { get; set; }
    }
}
