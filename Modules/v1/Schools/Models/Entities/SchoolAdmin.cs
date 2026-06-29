using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Identity.Models.Entities;

namespace SchoolManagement.Modules.v1.Schools.Models.Entities
{
    public class SchoolAdmin: AuditableEntity
    {
        public string SchoolId { get; set; } = string.Empty;
        public string ApplicationUserId { get; set; } = string.Empty;
        public string? ApprovedByUserId { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public bool IsActive { get; set; } = true;

        public School? School { get; set; }
        public ApplicationUser? ApplicationUser { get; set; }
        public ApplicationUser? ApprovedByUser { get; set; }
    }
}
