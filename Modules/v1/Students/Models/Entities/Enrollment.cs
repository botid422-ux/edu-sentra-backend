using Microsoft.JSInterop;
using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Academic.Models.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Entities;
using SchoolManagement.Modules.v1.Students.Models.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolManagement.Modules.v1.Students.Models.Entities
{
    public class Enrollment:AuditableEntity
    {
        public string SchoolId { get; set; } = null!;
        public string AcademicYearId { get; set; } = null!;
        public string StudentId { get; set; } = null!;
        public string AcademicClassId { get; set; } = null!;
        public string? SectionId { get; set; } = null;
        public string? RollNumber { get; set; } = null;
        public DateOnly StartDate { get; set; }
        public DateOnly? EndDate { get; set; }
        public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Active;

        public School? School { get; set; }
        public AcademicYear? AcademicYear { get; set; }
        public Student? Student { get; set; }
        public AcademicClass? AcademicClass { get; set; }     
        public Section? Section { get; set; } = null;
    }
}
