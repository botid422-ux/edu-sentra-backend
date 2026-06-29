using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Academic.Models.Entities;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Entities;

namespace SchoolManagement.Modules.v1.Teachers.Models.Entities
{
    public class TeacherSubjectAssignment:AuditableEntity
    {
        public string SchoolId { get; set; } = string.Empty;
        public string AcademicYearId { get; set; } = string.Empty;
        public string AcademicClassId { get; set; } = string.Empty;
        public string? SectionId { get; set; } = string.Empty;
        public string SubjectId { get; set; } = string.Empty;
        public string TeacherId { get; set; } = string.Empty;
        public string? AssignedByUserId { get; set; }
        public DateTime AssignedAt { get; set; } = DateAndTime.NP;
        public bool IsActive { get; set; } = true;

        public School? School { get; set; }
        public AcademicYear? AcademicYear { get; set; }
        public AcademicClass? AcademicClass { get; set; }   
        public Section? Section { get; set; }
        public Subject? Subject { get; set; }
        public Teacher? Teacher { get; set; }
        public ApplicationUser? AssignedByUser { get; set; }
    }
}
