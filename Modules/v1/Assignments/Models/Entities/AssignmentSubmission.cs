using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Assignments.Models.Enums;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Students.Models.Entities;

namespace SchoolManagement.Modules.v1.Assignments.Models.Entities
{
    public class AssignmentSubmission : AuditableEntity
    {
        public string AssignmentId { get; set; } = string.Empty;
        public string EnrollmentId { get; set; } = string.Empty;
        public AssignmentSubmissionType SubmissionType { get; set; }
        public AssignmentSubmissionStatus Status { get; set; } = AssignmentSubmissionStatus.Submitted;
        public DateTime SubmittedAt { get; set; } = DateAndTime.NP;
        public DateTime? CheckedAt { get; set; }
        public string? CheckedByUserId { get; set; }
        public string? TeacherRemarks { get; set; }

        public Assignment? Assignment { get; set; }
        public Enrollment? Enrollment { get; set; }
        public ApplicationUser? CheckedByUser { get; set; }

        public ICollection<AssignmentSubmissionAttachment> AssignmentSubmissionAttachments { get; set; } = new List<AssignmentSubmissionAttachment>();
    }
}
