using SchoolManagement.Common.Entities;

namespace SchoolManagement.Modules.v1.Fees.Models.Entities
{
    public class FeePaymentAllocation : AuditableEntity
    {
        public string FeePaymentProofId { get; set; } = string.Empty;
        public string StudentFeeDueId { get; set; } = string.Empty;
        public decimal AmountAllocated { get; set; }

        public FeePaymentProof? FeePaymentProof { get; set; }
        public StudentFeeDue? StudentFeeDue { get; set; }
    }
}
