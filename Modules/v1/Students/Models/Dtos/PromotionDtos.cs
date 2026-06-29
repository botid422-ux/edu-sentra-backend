using SchoolManagement.Modules.v1.Students.Models.Enums;

namespace SchoolManagement.Modules.v1.Students.Models.Dtos;

public class PromoteStudentDto
{
    public string SchoolId { get; set; } = string.Empty;
    public string StudentId { get; set; } = string.Empty;
    public string FromEnrollmentId { get; set; } = string.Empty;
    public string ToAcademicYearId { get; set; } = string.Empty;
    public string ToAcademicClassId { get; set; } = string.Empty;
    public string? ToSectionId { get; set; }
    public string? NewRollNumber { get; set; }
    public PromotionOutcomeType Outcome { get; set; } = PromotionOutcomeType.Promoted;
    public string PromotedByUserId { get; set; } = string.Empty;
    public string? Remarks { get; set; }
}

public class PromotionRecordDto
{
    public string PromotionRecordId { get; set; } = string.Empty;
    public string SchoolId { get; set; } = string.Empty;
    public string StudentId { get; set; } = string.Empty;
    public string FromEnrollmentId { get; set; } = string.Empty;
    public string ToAcademicYearId { get; set; } = string.Empty;
    public string ToAcademicClassId { get; set; } = string.Empty;
    public string? ToSectionId { get; set; }
    public string? NewRollNumber { get; set; }
    public PromotionOutcomeType Outcome { get; set; }
    public string PromotedByUserId { get; set; } = string.Empty;
    public DateTime PromotedAt { get; set; }
    public string? Remarks { get; set; }
}
