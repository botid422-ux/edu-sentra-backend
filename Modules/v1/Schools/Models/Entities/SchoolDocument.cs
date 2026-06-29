using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Files.Models.Entities;

namespace SchoolManagement.Modules.v1.Schools.Models.Entities
{
    public class SchoolDocument:SoftDeletableEntity
    {
        public string SchoolId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string DocumentType { get; set; } = string.Empty;
        public string FileId { get; set; } = string.Empty;

        public School? School { get; set; }
        public StoredFile? File { get; set; }
    }
}
