using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Identity.Models.Enums;

namespace SchoolManagement.Modules.v1.Identity.Models.Entities
{
    public class EmailOtp:AuditableEntity
    {
        public string ApplicationUserId { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public OtpPurpose Purpose { get; set; }
        public string CodeHash { get; set; } = string.Empty;
        public DateTime SentAt { get; set; } = DateAndTime.NP;
        public DateTime ExpiresAt { get; set; }
        public DateTime? VerifiedAt { get; set; }
        public int AttemptCount { get; set; }
        public bool IsUsed { get; set; }

        public ApplicationUser? ApplicationUser { get; set; }
    }
}
