using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Identity.Models.Enums;

namespace SchoolManagement.Modules.v1.Identity.Models.Entities
{
    public class RefreshToken:AuditableEntity
    {
        public string ApplicationUserId { get; set; } = string.Empty;
        public string TokenHash { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
        public DateTime? RevokedAt { get; set; }
        public string? ReplacedByTokenId { get; set; }
        public string? CreatedByIpAddress { get; set; }
        public string? RevokedByIpAddress { get; set; }
        public string? UserAgent { get; set; }

        public UserRoleType RoleType { get; set; } 
        public string? SchoolId { get; set; }
        public string? SchoolName { get; set; }

        public ApplicationUser? ApplicationUser { get; set; }
    }
}
