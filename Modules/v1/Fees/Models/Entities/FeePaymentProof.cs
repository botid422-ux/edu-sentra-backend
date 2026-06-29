using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Fees.Models.Enums;
using SchoolManagement.Modules.v1.Files.Models.Entities;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Entities;
using SchoolManagement.Modules.v1.Students.Models.Entities;

namespace SchoolManagement.Modules.v1.Fees.Models.Entities
{
    public class FeePaymentProof : AuditableEntity
    {
        public string SchoolId { get; set; } = string.Empty;
        public string StudentId { get; set; } = string.Empty;
        public string PayerUserId { get; set; } = string.Empty;
        public string SchoolPaymentMethodId { get; set; } = string.Empty;
        public string ScreenshotFileId { get; set; } = string.Empty;
        public decimal ClaimedAmount { get; set; }
        public decimal? VerifiedAmount { get; set; }
        public PaymentProofStatus Status { get; set; } = PaymentProofStatus.Pending;
        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
        public string? ReviewedByUserId { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public string? RejectionReason { get; set; }

        public School? School { get; set; }
        public Student? Student { get; set; }
        public ApplicationUser? PayerUser { get; set; }
        public SchoolPaymentMethod? SchoolPaymentMethod { get; set; }
        public StoredFile? ScreenshotFile { get; set; }
        public ApplicationUser? ReviewedByUser { get; set; }

        public ICollection<FeePaymentAllocation> FeePaymentAllocations { get; set; } = new List<FeePaymentAllocation>();
        public ICollection<FeeReceipt> FeeReceipts { get; set; } = new List<FeeReceipt>();
    }
}
