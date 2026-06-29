using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Academic.Models.Enums;
using SchoolManagement.Modules.v1.Schools.Models.Entities;

namespace SchoolManagement.Modules.v1.Academic.Models.Entities
{
    public class Subject:AuditableEntity
    {
        public string SchoolId { get; set; } = string.Empty;
        public string AcademicYearId { get; set; } = string.Empty;
        public string AcademicClassId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public SubjectType SubjectType { get; set; } = SubjectType.Compulsory;
        public int CreditHours { get; set; }
        public bool HasPractical { get; set; }        
        public bool IsActive { get; set; } = true;

        public School? School { get; set; }
        public AcademicYear? AcademicYear { get; set; }
        public AcademicClass? AcademicClass { get; set; }
    }
}
