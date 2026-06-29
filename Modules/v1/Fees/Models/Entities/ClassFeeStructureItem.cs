using SchoolManagement.Common.Entities;

namespace SchoolManagement.Modules.v1.Fees.Models.Entities
{
    public class ClassFeeStructureItem : SoftDeletableEntity
    {
        public string ClassFeeStructureId { get; set; } = string.Empty;
        public string FeeHeadId { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public int GraceDays { get; set; }
        public bool IsActive { get; set; } = true;

        public ClassFeeStructure? ClassFeeStructure { get; set; }
        public FeeHead? FeeHead { get; set; }
    }

}
