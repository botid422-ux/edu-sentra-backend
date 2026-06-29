using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Academic.Models.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Entities;

namespace SchoolManagement.Modules.v1.Fees.Models.Entities
{
    public class ClassFeeStructure : SoftDeletableEntity
    {
        public string SchoolId { get; set; } = string.Empty;
        public string AcademicYearId { get; set; } = string.Empty;
        public string AcademicClassId { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;

        public School? School { get; set; }
        public AcademicYear? AcademicYear { get; set; }
        public AcademicClass? AcademicClass { get; set; }

        public ICollection<ClassFeeStructureItem> Items { get; set; } = new List<ClassFeeStructureItem>();
    }

}
