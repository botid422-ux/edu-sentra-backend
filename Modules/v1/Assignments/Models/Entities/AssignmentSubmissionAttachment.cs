using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Files.Models.Entities;

namespace SchoolManagement.Modules.v1.Assignments.Models.Entities
{
    public class AssignmentSubmissionAttachment : AuditableEntity
    {
        public string AssignmentSubmissionId { get; set; } = string.Empty;
        public string FileId { get; set; } = string.Empty;

        public AssignmentSubmission? AssignmentSubmission { get; set; }
        public StoredFile? File { get; set; }
    }
}
