using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Entities;
using SchoolManagement.Modules.v1.Students.Models.Entities;

namespace SchoolManagement.Modules.v1.Guardians.Models.Entities
{
    public class GuardianStudentLink:AuditableEntity
    {
        public string GuardianId { get; set; } = string.Empty;
        public string StudentId { get; set; } = string.Empty;
        public string GuardianRelationshipTypeId { get; set; } = string.Empty;
        public bool IsPrimary { get; set; }
        public string? ApprovedByUserId { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public bool IsActive { get; set; } = true;

        public Guardian? Guardian { get; set; }
        public Student? Student { get; set; }
        public GuardianRelationshipType? GuardianRelationshipType { get; set; }
        public ApplicationUser? ApprovedByUser { get; set; }
    }
}
