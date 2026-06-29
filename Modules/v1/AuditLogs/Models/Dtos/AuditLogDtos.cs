using SchoolManagement.Modules.v1.AuditLogs.Models.Enums;

namespace SchoolManagement.Modules.v1.AuditLogs.Models.Dtos;

public class AuditLogQueryDto
{
    public string? SchoolId { get; set; }
    public string? EntityName { get; set; }
    public string? EntityId { get; set; }
    public AuditActionType? ActionType { get; set; }
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public class AuditLogDto
{
    public string AuditLogId { get; set; } = string.Empty;
    public string? SchoolId { get; set; }
    public string? ActorUserId { get; set; }
    public string? ActorRoleName { get; set; }
    public string EntityName { get; set; } = string.Empty;
    public string? EntityId { get; set; }
    public AuditActionType ActionType { get; set; }
    public string? OldValuesJson { get; set; }
    public string? NewValuesJson { get; set; }
    public string? IpAddress { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateAuditLogDto
{
    public string? SchoolId { get; set; }
    public string? ActorUserId { get; set; }
    public string? ActorRoleName { get; set; }
    public string EntityName { get; set; } = string.Empty;
    public string? EntityId { get; set; }
    public AuditActionType ActionType { get; set; }
    public string? OldValuesJson { get; set; }
    public string? NewValuesJson { get; set; }
    public string? IpAddress { get; set; }
}
