using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Academic.Models.Entities;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Entities;

namespace SchoolManagement.Modules.v1.Exams.Models.Entities
{
    public class Exam : SoftDeletableEntity
    {
        public string SchoolId { get; set; } = string.Empty;
        public string AcademicYearId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string? Description { get; set; }
        public string CreatedByUserId { get; set; } = string.Empty;

        public School? School { get; set; }
        public AcademicYear? AcademicYear { get; set; }
        public ApplicationUser? CreatedByUser { get; set; }

        public ICollection<ExamSection> ExamSections { get; set; } = new List<ExamSection>();
    }
}
