using SchoolManagement.Modules.v1.Fees.Models.Enums;

namespace SchoolManagement.Modules.v1.Fees.Models.Dtos;

public class StudentFeeDueDto
{
    public string StudentFeeDueId { get; set; } = string.Empty;
    public string SchoolId { get; set; } = string.Empty;
    public string StudentId { get; set; } = string.Empty;
    public string EnrollmentId { get; set; } = string.Empty;
    public string AcademicYearId { get; set; } = string.Empty;
    public string FeeHeadId { get; set; } = string.Empty;
    public string FeeHeadName { get; set; } = string.Empty;
    public string Currency { get; set; } = string.Empty;
    public FeeDueType DueType { get; set; }
    public int? DueYear { get; set; }
    public int? DueMonth { get; set; }
    public DateOnly DueDate { get; set; }
    public decimal Amount { get; set; }
    public decimal PaidAmount { get; set; }
    public FeeDueStatus Status { get; set; }
    public bool IsSystemGenerated { get; set; }
    public string? Remarks { get; set; }
}

public class StudentFeeSummaryDto
{
    public decimal TotalDueAmount { get; set; }
    public decimal TotalPaidAmount { get; set; }
    public decimal TotalOutstandingAmount { get; set; }
    public int UnpaidCount { get; set; }
    public int PartiallyPaidCount { get; set; }
    public int PaidCount { get; set; }
}
