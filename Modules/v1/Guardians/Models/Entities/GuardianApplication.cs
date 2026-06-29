using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Enums;
using SchoolManagement.Modules.v1.Students.Models.Entities;

namespace SchoolManagement.Modules.v1.Guardians.Models.Entities
{
    public class GuardianApplication:AuditableEntity
    {
        public string SchoolId { get; set; } = string.Empty;
        public string ApplicationUserId { get; set; } = string.Empty;
        public string StudentId { get; set; } = string.Empty;
        public string GuardianRelationshipTypeId { get; set; } = string.Empty;
        public ReviewStatus Status { get; set; } = ReviewStatus.Pending;
        public string? RejectionReason { get; set; }
        public string? ReviewedByUserId { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public string? ApprovedGuardianId { get; set; }

        public School? School { get; set; }
        public ApplicationUser? ApplicationUser { get; set; }
        public Student? Student { get; set; }
        public GuardianRelationshipType? GuardianRelationshipType { get; set; }
        public ApplicationUser? ReviewedByUser { get; set; }
    }
}
