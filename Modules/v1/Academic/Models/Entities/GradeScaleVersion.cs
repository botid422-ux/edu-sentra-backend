using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Entities;

namespace SchoolManagement.Modules.v1.Academic.Models.Entities
{
    public class GradeScaleVersion:AuditableEntity
    {
        public string SchoolId { get; set; } = string.Empty;
        public string AcademicYearId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public bool IsLocked { get; set; }
        public string? LockedByUserId { get; set; }
        public DateTime? LockedAt { get; set; }

        public School? School { get; set; }
        public AcademicYear? AcademicYear { get; set; }
        public ApplicationUser? LockedByUser { get; set; }

        public ICollection<SubjectGradeScaleItem> SubjectGradeScaleItems { get; set; } = new List<SubjectGradeScaleItem>();
        public ICollection<FinalGpaGradeScaleItem> FinalGpaGradeScaleItems { get; set; } = new List<FinalGpaGradeScaleItem>();

    }
}
