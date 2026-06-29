using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Entities;

namespace SchoolManagement.Modules.v1.Files.Models.Entities
{
    public class StoredFile : SoftDeletableEntity
    {
        public string SchoolId { get; set; } = string.Empty;
        public string OriginalFileName { get; set; } = string.Empty;
        public string StoredFileName { get; set; } = string.Empty;
        public string RelativePath { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public long SizeInBytes { get; set; }
        public string? UploadedByUserId { get; set; }
        public bool IsPublic { get; set; }

        public School? School { get; set; }
        public ApplicationUser? UploadedByUser { get; set; }
    }
}