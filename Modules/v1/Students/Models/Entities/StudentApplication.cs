using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Academic.Models.Entities;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Enums;

namespace SchoolManagement.Modules.v1.Students.Models.Entities
{
    public class StudentApplication:AuditableEntity
    {
        public string SchoolId { get; set; } = string.Empty;
        public string ApplicationUserId { get; set; } = string.Empty;
        public string AcademicYearId { get; set; } = string.Empty;
        public string AcademicClassId { get; set; } = string.Empty;
        public ReviewStatus Status { get; set; } = ReviewStatus.Pending;
        public int AttemptCount { get; set; } = 1;
        public int RejectionCount { get; set; }
        public string? RejectionReason { get; set; }
        public string? ReviewedByUserId { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public string? ApprovedStudentId { get; set; }

        public School? School { get; set; }
        public ApplicationUser? ApplicationUser { get; set; }
        public AcademicYear? AcademicYear { get; set; }
        public AcademicClass? AcademicClass { get; set; }
        public ApplicationUser? ReviewedByUser { get; set; }

    }
}
