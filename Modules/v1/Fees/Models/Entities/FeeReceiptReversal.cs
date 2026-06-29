using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Identity.Models.Entities;

namespace SchoolManagement.Modules.v1.Fees.Models.Entities
{
    public class FeeReceiptReversal : AuditableEntity
    {
        public string FeeReceiptId { get; set; } = string.Empty;
        public string ReversedByUserId { get; set; } = string.Empty;
        public DateTime ReversedAt { get; set; } = DateAndTime.NP;
        public string Reason { get; set; } = string.Empty;

        public FeeReceipt? FeeReceipt { get; set; }
        public ApplicationUser? ReversedByUser { get; set; }
    }
}
