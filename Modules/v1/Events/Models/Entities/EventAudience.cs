using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Events.Models.Enums;

namespace SchoolManagement.Modules.v1.Events.Models.Entities
{
    public class EventAudience : AuditableEntity
    {
        public string EventId { get; set; } = string.Empty;
        public AudienceTargetType TargetType { get; set; }
        public string? RoleName { get; set; }
        public string? SectionId { get; set; }

        public Event? Event { get; set; }
    }
}
