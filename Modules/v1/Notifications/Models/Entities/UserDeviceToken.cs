using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Notifications.Models.Enums;

namespace SchoolManagement.Modules.v1.Notifications.Models.Entities
{
    public class UserDeviceToken : AuditableEntity
    {
        public string ApplicationUserId { get; set; } = string.Empty;
        public DevicePlatform DevicePlatform { get; set; }
        public string DeviceToken { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime? LastSeenAt { get; set; }

        public ApplicationUser? ApplicationUser { get; set; }
    }

}
