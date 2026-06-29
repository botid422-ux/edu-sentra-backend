using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Fees.Models.Enums;
using SchoolManagement.Modules.v1.Schools.Models.Entities;

namespace SchoolManagement.Modules.v1.Fees.Models.Entities
{
    public class FeeHead : SoftDeletableEntity
    {
        public string SchoolId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public FeeFrequencyType FrequencyType { get; set; }
        public string Currency { get; set; } = "USD";
        public bool IsActive { get; set; } = true;

        public School? School { get; set; }

        public ICollection<ClassFeeStructureItem> ClassFeeStructureItems { get; set; } = new List<ClassFeeStructureItem>();
        public ICollection<StudentFeeDue> StudentFeeDues { get; set; } = new List<StudentFeeDue>();
    }
}
