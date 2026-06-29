using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Notifications.Models.Enums;

namespace SchoolManagement.Modules.v1.Fees.Models.Entities
{
    public class FeeReminderLog : AuditableEntity
    {
        public string StudentFeeDueId { get; set; } = string.Empty;
        public string SentToUserId { get; set; } = string.Empty;
        public NotificationChannelType ChannelType { get; set; }
        public DateTime SentAt { get; set; } = DateAndTime.NP;

        public StudentFeeDue? StudentFeeDue { get; set; }
        public ApplicationUser? SentToUser { get; set; }
    }
}
