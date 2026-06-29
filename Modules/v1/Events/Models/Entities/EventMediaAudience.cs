using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Events.Models.Enums;

namespace SchoolManagement.Modules.v1.Events.Models.Entities
{
    public class EventMediaAudience : AuditableEntity
    {
        public string EventMediaId { get; set; } = string.Empty;
        public AudienceTargetType TargetType { get; set; }
        public string? RoleName { get; set; }
        public string? SectionId { get; set; }

        public EventMedia? EventMedia { get; set; }
    }
}
