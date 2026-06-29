using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Events.Models.Enums;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Notices.Models.Enums;
using SchoolManagement.Modules.v1.Schools.Models.Entities;

namespace SchoolManagement.Modules.v1.Events.Models.Entities
{
    public class Event : SoftDeletableEntity
    {
        public string SchoolId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateOnly EventDate { get; set; }
        public VisibilityType VisibilityType { get; set; }
        public bool AllowStudentUploads { get; set; }
        public DateTime? StudentUploadsCloseAt{ get; set; }
        public ContentPublicationStatus PublicationStatus { get; set; } = ContentPublicationStatus.PendingApproval;
        public string CreatedByUserId { get; set; } = string.Empty;
        public string? PublishedByUserId { get; set; }
        public DateTime? PublishedAt { get; set; }

        public School? School { get; set; }
        public ApplicationUser? CreatedByUser { get; set; }
        public ApplicationUser? PublishedByUser { get; set; }

        public ICollection<EventAudience> EventAudiences { get; set; } = new List<EventAudience>();
        public ICollection<EventMedia> EventMediaItems { get; set; } = new List<EventMedia>();
    }

}
