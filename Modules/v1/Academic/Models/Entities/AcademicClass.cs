using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Entities;

namespace SchoolManagement.Modules.v1.Academic.Models.Entities
{
    public class AcademicClass:AuditableEntity
    {
        public string SchoolId { get; set; } = string.Empty;
        public string AcademicYearId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int SortOrder { get; set; }
        public int TotalPeriodsPerWeek { get; set; }
        public bool IsActive { get; set; } = true;

        public School? School { get; set; }
        public AcademicYear? AcademicYear { get; set; }

        public ICollection<Section> Sections { get; set; } = new List<Section>();
        public ICollection<Subject> Subjects { get; set; } = new List<Subject>();
    }
}
