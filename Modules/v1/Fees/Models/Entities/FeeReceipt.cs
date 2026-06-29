using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Academic.Models.Entities;
using SchoolManagement.Modules.v1.Fees.Models.Enums;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Entities;
using SchoolManagement.Modules.v1.Students.Models.Entities;

namespace SchoolManagement.Modules.v1.Fees.Models.Entities
{
    public class FeeReceipt : AuditableEntity
    {
        public string SchoolId { get; set; } = string.Empty;
        public string AcademicYearId { get; set; } = string.Empty;
        public string StudentId { get; set; } = string.Empty;
        public string FeePaymentProofId { get; set; } = string.Empty;
        public string ReceiptNumber { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public ReceiptStatus Status { get; set; } = ReceiptStatus.Active;
        public string GeneratedByUserId { get; set; } = string.Empty;
        public DateTime GeneratedAt { get; set; } = DateAndTime.NP;
        public bool StudentDownloadOpen { get; set; }
        public bool GuardianDownloadOpen { get; set; }

        public School? School { get; set; }
        public AcademicYear? AcademicYear { get; set; }
        public Student? Student { get; set; }
        public FeePaymentProof? FeePaymentProof { get; set; }
        public ApplicationUser? GeneratedByUser { get; set; }

        public ICollection<FeeReceiptReversal> FeeReceiptReversals { get; set; } = new List<FeeReceiptReversal>();
    }

}
