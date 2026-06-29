using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Events.Models.Enums;
using SchoolManagement.Modules.v1.Files.Models.Entities;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Notices.Models.Enums;

namespace SchoolManagement.Modules.v1.Events.Models.Entities
{
    public class EventMedia : SoftDeletableEntity
    {
        public string EventId { get; set; } = string.Empty;
        public string FileId { get; set; } = string.Empty;
        public EventMediaType MediaType { get; set; }
        public string UploadedByUserId { get; set; } = string.Empty;
        public VisibilityType VisibilityType { get; set; } = VisibilityType.Private;
        public string? TargetClassId { get; set; }
        public string? TargetAcademicYearId { get; set; }
        public ContentPublicationStatus PublicationStatus { get; set; } = ContentPublicationStatus.PendingApproval;
        public string? PublishedByUserId { get; set; }
        public DateTime? PublishedAt { get; set; }

        public Event? Event { get; set; }
        public StoredFile? File { get; set; }
        public ApplicationUser? UploadedByUser { get; set; }
        public ApplicationUser? PublishedByUser { get; set; }

        public ICollection<EventMediaAudience> EventMediaAudiences { get; set; } = new List<EventMediaAudience>();
    }
}
