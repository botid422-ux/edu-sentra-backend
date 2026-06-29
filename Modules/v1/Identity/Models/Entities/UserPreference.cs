using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Identity.Models.Enums;

namespace SchoolManagement.Modules.v1.Identity.Models.Entities
{
    public class UserPreference:AuditableEntity
    {
        public string ApplicationUserId { get; set; } = string.Empty;
        public DateDisplayFormat PreferredDateFormat { get; set; } = DateDisplayFormat.AD;

        public ApplicationUser? ApplicationUser { get; set; }
    }
}
