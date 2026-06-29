using SchoolManagement.Modules.v1.Schools.Models.Enums;

namespace SchoolManagement.Modules.v1.Guardians.Models.Dtos;

public class CreateGuardianApplicationDto
{
    public string SchoolId { get; set; } = string.Empty;
    public string ApplicationUserId { get; set; } = string.Empty;
    public string StudentId { get; set; } = string.Empty;
    public string GuardianRelationshipTypeId { get; set; } = string.Empty;
}

public class GuardianApplicationReviewDto
{
    public string ReviewedByUserId { get; set; } = string.Empty;
    public string? RejectionReason { get; set; }
}

public class GuardianApplicationDto
{
    public string GuardianApplicationId { get; set; } = string.Empty;
    public string SchoolId { get; set; } = string.Empty;
    public string ApplicationUserId { get; set; } = string.Empty;
    public string StudentId { get; set; } = string.Empty;
    public string GuardianRelationshipTypeId { get; set; } = string.Empty;
    public ReviewStatus Status { get; set; }
    public string? RejectionReason { get; set; }
    public string? ReviewedByUserId { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public string? ApprovedGuardianId { get; set; }
}
