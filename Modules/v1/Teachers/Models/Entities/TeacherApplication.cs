using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Enums;

namespace SchoolManagement.Modules.v1.Teachers.Models.Entities
{
    public class TeacherApplication:AuditableEntity
    {
        public string SchoolId { get; set; } = string.Empty;
        public string ApplicationUserId { get; set; } = string.Empty;
        public string? AppliedSubjectText { get; set; }
        public string? Level { get; set; }
        public ReviewStatus Status { get; set; } = ReviewStatus.Pending;
        public int AttemptCount { get; set; } = 1;
        public int RejectionCount { get; set; }
        public string? RejectionReason { get; set; }
        public string? ReviewedByUserId { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public string? ApprovedTeacherId { get; set; }

        public School? School { get; set; }
        public ApplicationUser? ApplicationUser { get; set; }
        public ApplicationUser? ReviewedByUser { get; set; }
    }
}
