using SchoolManagement.Common.Entities;

namespace SchoolManagement.Modules.v1.ReferenceData.Models.Entities
{
    public class City:AuditableEntity
    {
        public string StateId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;

        public State? State { get; set; }
    }
}
