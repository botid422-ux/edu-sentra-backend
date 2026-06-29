using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Enums;

namespace SchoolManagement.Modules.v1.Schools.Models.Entities
{
    public class SchoolCodeChangeRequest:AuditableEntity
    {
        public string SchoolId { get; set; } = string.Empty;
        public string RequestedByUserId { get; set; } = string.Empty;
        public string RequestedCode { get; set; } = string.Empty;
        public string? Reason { get; set; }
        public ReviewStatus Status { get; set; } = ReviewStatus.Pending;
        public string? ReviewedByUserId { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public string? ReviewRemarks { get; set; }

        public School? School { get; set; }
        public ApplicationUser? RequestedByUser { get; set; }
        public ApplicationUser? ReviewedByUser { get; set; }

    }
}
