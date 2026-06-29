using SchoolManagement.Modules.v1.Leave.Models.Enums;

namespace SchoolManagement.Modules.v1.Leave.Models.Dtos;

public class CreateLeaveRequestDto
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
}

public class ReviewLeaveRequestDto
{
    public string ReviewedByUserId { get; set; } = string.Empty;
    public string? RejectionReason { get; set; }
}

public class LeaveRequestDto
{
    public string LeaveRequestId { get; set; } = string.Empty;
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
    public LeaveRequestStatus Status { get; set; }
    public string? ReviewedByUserId { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public string? RejectionReason { get; set; }
}
