using SchoolManagement.Modules.v1.Schools.Models.Enums;

namespace SchoolManagement.Modules.v1.Guardians.Models.Dtos;

public class CreateGuardianLinkDto
{
    public string GuardianId { get; set; } = string.Empty;
    public string StudentId { get; set; } = string.Empty;
    public string GuardianRelationshipTypeId { get; set; } = string.Empty;
    public bool IsPrimary { get; set; }
    public string ApprovedByUserId { get; set; } = string.Empty;
}

public class GuardianLinkDto
{
    public string GuardianStudentLinkId { get; set; } = string.Empty;
    public string GuardianId { get; set; } = string.Empty;
    public string StudentId { get; set; } = string.Empty;
    public string GuardianRelationshipTypeId { get; set; } = string.Empty;
    public bool IsPrimary { get; set; }
    public bool IsActive { get; set; }
    public string? ApprovedByUserId { get; set; }
    public DateTime? ApprovedAt { get; set; }
}

public class CreateGuardianLinkRequestDto
{
    public string GuardianId { get; set; } = string.Empty;
    public string StudentId { get; set; } = string.Empty;
    public string GuardianRelationshipTypeId { get; set; } = string.Empty;
}

public class GuardianLinkRequestReviewDto
{
    public string ReviewedByUserId { get; set; } = string.Empty;
    public string? RejectionReason { get; set; }
}

public class GuardianLinkRequestDto
{
    public string GuardianStudentLinkRequestId { get; set; } = string.Empty;
    public string GuardianId { get; set; } = string.Empty;
    public string StudentId { get; set; } = string.Empty;
    public string GuardianRelationshipTypeId { get; set; } = string.Empty;
    public ReviewStatus Status { get; set; }
    public string? RejectionReason { get; set; }
    public string? ReviewedByUserId { get; set; }
    public DateTime? ReviewedAt { get; set; }
}
