using SchoolManagement.Modules.v1.Fees.Models.Enums;

namespace SchoolManagement.Modules.v1.Fees.Models.Dtos;

public class GenerateReceiptDto
{
    public string SchoolId { get; set; } = string.Empty;
    public string AcademicYearId { get; set; } = string.Empty;
    public string StudentId { get; set; } = string.Empty;
    public string FeePaymentProofId { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public string GeneratedByUserId { get; set; } = string.Empty;
    public bool StudentDownloadOpen { get; set; }
    public bool GuardianDownloadOpen { get; set; }
}

public class ReverseReceiptDto
{
    public string ReversedByUserId { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
}

public class ReceiptDto
{
    public string FeeReceiptId { get; set; } = string.Empty;
    public string SchoolId { get; set; } = string.Empty;
    public string AcademicYearId { get; set; } = string.Empty;
    public string StudentId { get; set; } = string.Empty;
    public string FeePaymentProofId { get; set; } = string.Empty;
    public string ReceiptNumber { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public ReceiptStatus Status { get; set; }
    public string GeneratedByUserId { get; set; } = string.Empty;
    public DateTime GeneratedAt { get; set; }
    public bool StudentDownloadOpen { get; set; }
    public bool GuardianDownloadOpen { get; set; }
}
