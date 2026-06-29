using SchoolManagement.Modules.v1.Fees.Models.Enums;

namespace SchoolManagement.Modules.v1.Fees.Models.Dtos;

public class SubmitPaymentProofDto
{
    public string SchoolId { get; set; } = string.Empty;
    public string StudentId { get; set; } = string.Empty;
    public string PayerUserId { get; set; } = string.Empty;
    public string SchoolPaymentMethodId { get; set; } = string.Empty;
    public string ScreenshotFileId { get; set; } = string.Empty;
    public decimal ClaimedAmount { get; set; }
}

public class ReviewPaymentProofDto
{
    public decimal VerifiedAmount { get; set; }
    public string? RejectionReason { get; set; }
}

public class PaymentProofDto
{
    public string FeePaymentProofId { get; set; } = string.Empty;
    public string SchoolId { get; set; } = string.Empty;
    public string StudentId { get; set; } = string.Empty;
    public string PayerUserId { get; set; } = string.Empty;
    public string SchoolPaymentMethodId { get; set; } = string.Empty;
    public string ScreenshotFileId { get; set; } = string.Empty;
    public decimal ClaimedAmount { get; set; }
    public decimal? VerifiedAmount { get; set; }
    public PaymentProofStatus Status { get; set; }
    public DateTime SubmittedAt { get; set; }
    public string? ReviewedByUserId { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public string? RejectionReason { get; set; }
}
