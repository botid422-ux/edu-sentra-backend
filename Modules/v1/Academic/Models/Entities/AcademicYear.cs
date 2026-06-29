using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Academic.Models.Enums;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Entities;

namespace SchoolManagement.Modules.v1.Academic.Models.Entities
{
    public class AcademicYear:SoftDeletableEntity
    {
        public string SchoolId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public AcademicYearStatus Status { get; set; } = AcademicYearStatus.Draft;
        public string? PublishedByUserId { get; set; }
        public DateTime? PublishedAt { get; set; }
        public string? ClosedByUserId { get; set; }
        public DateTime? ClosedAt { get; set; }

        public School? School { get; set; }
        public ApplicationUser? PublishedByUser { get; set; }
        public ApplicationUser? ClosedByUser { get; set; }

        public ICollection<AcademicClass> Classes { get; set; } = new List<AcademicClass>();
        public ICollection<Holiday> Holidays { get; set; } = new List<Holiday>();
        public ICollection<GradeScaleVersion> GradeScaleVersions { get; set; } = new List<GradeScaleVersion>();

    }
}
