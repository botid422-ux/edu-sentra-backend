using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Notices.Models.Enums;
using SchoolManagement.Modules.v1.Schools.Models.Entities;

namespace SchoolManagement.Modules.v1.Notices.Models.Entities
{
    public class Notice : SoftDeletableEntity
    {
        public string SchoolId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public VisibilityType VisibilityType { get; set; }
        public DateTime? PublishAt { get; set; }
        public DateTime? ExpireAt { get; set; }
        public bool IsPublished { get; set; }
        public string? PublishedByUserId { get; set; }
        public DateTime? PublishedAt { get; set; }

        public School? School { get; set; }
        public ApplicationUser? PublishedByUser { get; set; }

        public ICollection<NoticeAttachment> NoticeAttachments { get; set; } = new List<NoticeAttachment>();
    }
}
