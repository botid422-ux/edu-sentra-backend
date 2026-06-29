using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Files.Models.Entities;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Leave.Models.Enums;
using SchoolManagement.Modules.v1.Schools.Models.Entities;
using SchoolManagement.Modules.v1.Students.Models.Entities;
using SchoolManagement.Modules.v1.Teachers.Models.Entities;

namespace SchoolManagement.Modules.v1.Leave.Models.Entities
{
    public class LeaveRequest : AuditableEntity
    {
        public string SchoolId { get; set; } = string.Empty;
        public string RequestedByUserId { get; set; } = string.Empty;
        public LeaveApplicantRoleType ApplicantRoleType { get; set; }
        public string? StudentId { get; set; }
        public string? TeacherId { get; set; }
        public DateOnly FromDate { get; set; }
        public int NumberOfDays { get; set; }
        public TeacherLeaveReasonType? TeacherLeaveReasonType { get; set; }
        public string? ReasonText { get; set; }
        public string? AttachmentFileId { get; set; }
        public LeaveRequestStatus Status { get; set; } = LeaveRequestStatus.Pending;
        public string? ReviewedByUserId { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public string? RejectionReason { get; set; }

        public School? School { get; set; }
        public ApplicationUser? RequestedByUser { get; set; }
        public Student? Student { get; set; }
        public Teacher? Teacher { get; set; }
        public StoredFile? AttachmentFile { get; set; }
        public ApplicationUser? ReviewedByUser { get; set; }
    }
}
