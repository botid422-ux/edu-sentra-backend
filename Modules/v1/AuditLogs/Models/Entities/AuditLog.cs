using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.AuditLogs.Models.Enums;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Entities;

namespace SchoolManagement.Modules.v1.AuditLogs.Models.Entities
{
    public class AuditLog : AuditableEntity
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

        public School? School { get; set; }
        public ApplicationUser? ActorUser { get; set; }
    }

}
