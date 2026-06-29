using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Files.Models.Entities;

namespace SchoolManagement.Modules.v1.Notices.Models.Entities
{
    public class NoticeAttachment : AuditableEntity
    {
        public string NoticeId { get; set; } = string.Empty;
        public string FileId { get; set; } = string.Empty;

        public Notice? Notice { get; set; }
        public StoredFile? File { get; set; }
    }
}
