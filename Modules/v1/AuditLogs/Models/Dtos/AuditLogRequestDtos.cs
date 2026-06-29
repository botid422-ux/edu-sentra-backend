using SchoolManagement.Modules.v1.AuditLogs.Models.Enums;

namespace SchoolManagement.Modules.v1.AuditLogs.Models.Dtos;

public class CreateAuditLogAccessRequestDto
{
    public string SchoolId { get; set; } = string.Empty;
    public string RequestedByUserId { get; set; } = string.Empty;
    public string? RequestedForRoleName { get; set; }
    public DateOnly FromDate { get; set; }
    public DateOnly ToDate { get; set; }
}

public class ReviewAuditLogAccessRequestDto
{
    public string RequestId { get; set; } = string.Empty;
    public string ReviewedByUserId { get; set; } = string.Empty;
}

public class AuditLogAccessRequestDto
{
    public string RequestId { get; set; } = string.Empty;
    public string SchoolId { get; set; } = string.Empty;
    public string RequestedByUserId { get; set; } = string.Empty;
    public string? RequestedForRoleName { get; set; }
    public DateOnly FromDate { get; set; }
    public DateOnly ToDate { get; set; }
    public AuditLogAccessRequestStatus Status { get; set; }
    public DateTime? AvailableFromUtc { get; set; }
    public string? FulfilledByUserId { get; set; }
    public DateTime? FulfilledAt { get; set; }
}
