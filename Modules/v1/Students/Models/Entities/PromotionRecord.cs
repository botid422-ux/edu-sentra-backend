using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Academic.Models.Entities;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Entities;
using SchoolManagement.Modules.v1.Students.Models.Enums;

namespace SchoolManagement.Modules.v1.Students.Models.Entities
{
    public class PromotionRecord:AuditableEntity
    {
        public string SchoolId { get; set; } = string.Empty;
        public string StudentId { get; set; } = string.Empty;
        public string FromEnrollmentId { get; set; } = string.Empty;
        public string ToAcademicYearId { get; set; } = string.Empty;
        public string ToAcademicClassId { get; set; } = string.Empty;
        public string? ToSectionId { get; set; }
        public string? NewRollNumber { get; set; }
        public PromotionOutcomeType Outcome { get; set; }
        public string PromotedByUserId { get; set; } = string.Empty;
        public DateTime PromotedAt { get; set; } = DateAndTime.NP;
        public string? Remarks { get; set; }

        public School? School { get; set; }
        public Student? Student { get; set; }
        public Enrollment? FromEnrollment { get; set; }
        public AcademicYear? ToAcademicYear { get; set; }
        public AcademicClass? ToAcademicClass { get; set; }
        public Section? ToSection { get; set; }
        public ApplicationUser? PromotedByUser { get; set; }
    }
}
