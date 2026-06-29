using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Academic.Models.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Entities;
using SchoolManagement.Modules.v1.Teachers.Models.Entities;

namespace SchoolManagement.Modules.v1.Assignments.Models.Entities
{
    public class Assignment : SoftDeletableEntity
    {
        public string SchoolId { get; set; } = string.Empty;
        public string AcademicYearId { get; set; } = string.Empty;
        public string AcademicClassId { get; set; } = string.Empty;
        public string? SectionId { get; set; }
        public string SubjectId { get; set; } = string.Empty;
        public string TeacherId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime DueAt { get; set; }
        public bool IsActive { get; set; } = true;

        public School? School { get; set; }
        public AcademicYear? AcademicYear { get; set; }
        public AcademicClass? AcademicClass { get; set; }
        public Section? Section { get; set; }
        public Subject? Subject { get; set; }
        public Teacher? Teacher { get; set; }

        public ICollection<AssignmentSubmission> AssignmentSubmissions { get; set; } = new List<AssignmentSubmission>();
        public ICollection<AssignmentAttachment> AssignmentAttachments { get; set; } = new List<AssignmentAttachment>();
    }
}
