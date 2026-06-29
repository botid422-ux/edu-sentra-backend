using SchoolManagement.Common.Entities;

namespace SchoolManagement.Modules.v1.Schools.Models.Entities
{
    public class GuardianRelationshipType:SoftDeletableEntity
    {
        public string SchoolId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public bool IsDefault { get; set; }
        public bool IsActive { get; set; } = true;

        public School? School { get; set; }
    }
}
