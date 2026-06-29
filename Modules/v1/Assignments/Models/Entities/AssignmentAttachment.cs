using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Files.Models.Entities;

namespace SchoolManagement.Modules.v1.Assignments.Models.Entities
{
    public class AssignmentAttachment : AuditableEntity
    {
        public string AssignmentId { get; set; } = string.Empty;
        public string FileId { get; set; } = string.Empty;

        public Assignment? Assignment { get; set; }
        public StoredFile? File { get; set; }
    }
}
