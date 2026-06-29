using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.AuditLogs.Models.Enums;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Entities;

namespace SchoolManagement.Modules.v1.AuditLogs.Models.Entities
{
    public class AuditLogAccessRequest : AuditableEntity
    {
        public string SchoolId { get; set; } = string.Empty;
        public string RequestedByUserId { get; set; } = string.Empty;
        public string? RequestedForRoleName { get; set; }
        public DateOnly FromDate { get; set; }
        public DateOnly ToDate { get; set; }
        public AuditLogAccessRequestStatus Status { get; set; } = AuditLogAccessRequestStatus.Pending;
        public DateTime? AvailableFromUtc { get; set; }
        public string? FulfilledByUserId { get; set; }
        public DateTime? FulfilledAt { get; set; }

        public School? School { get; set; }
        public ApplicationUser? RequestedByUser { get; set; }
        public ApplicationUser? FulfilledByUser { get; set; }
    }
}
