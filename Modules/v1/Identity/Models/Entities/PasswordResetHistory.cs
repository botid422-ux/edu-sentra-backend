using SchoolManagement.Common.Entities;

namespace SchoolManagement.Modules.v1.Identity.Models.Entities
{
    public class PasswordResetHistory:AuditableEntity
    {
        public string ApplicationUserId { get; set; } = string.Empty;
        public DateTime ResetAt { get; set; } = DateAndTime.NP;

        public ApplicationUser? ApplicationUser { get; set; }
    }
}
