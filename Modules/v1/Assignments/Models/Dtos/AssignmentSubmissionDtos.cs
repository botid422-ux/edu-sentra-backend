using SchoolManagement.Modules.v1.Assignments.Models.Enums;

namespace SchoolManagement.Modules.v1.Assignments.Models.Dtos;

public class SubmitAssignmentDto
{
    public string AssignmentId { get; set; } = string.Empty;
    public AssignmentSubmissionType SubmissionType { get; set; } = AssignmentSubmissionType.OnlineUpload;
    public List<string> FileIds { get; set; } = [];
    public string? Remarks { get; set; }
}

public class UpdateStudentSubmissionDto
{
    public AssignmentSubmissionType SubmissionType { get; set; } = AssignmentSubmissionType.OnlineUpload;
    public List<string> FileIds { get; set; } = [];
    public string? Remarks { get; set; }
}

public class MarkSubmissionCheckedDto
{
    public string? TeacherRemarks { get; set; }
}

public class AssignmentSubmissionAttachmentDto
{
    public string AttachmentId { get; set; } = string.Empty;
    public string FileId { get; set; } = string.Empty;
}

public class AssignmentSubmissionDto
{
    public string SubmissionId { get; set; } = string.Empty;
    public string AssignmentId { get; set; } = string.Empty;
    public string EnrollmentId { get; set; } = string.Empty;
    public string StudentId { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public AssignmentSubmissionType SubmissionType { get; set; }
    public AssignmentSubmissionStatus Status { get; set; }
    public DateTime SubmittedAt { get; set; }
    public DateTime? CheckedAt { get; set; }
    public string? CheckedByUserId { get; set; }
    public string? TeacherRemarks { get; set; }
    public List<AssignmentSubmissionAttachmentDto> Attachments { get; set; } = [];
}

public class AssignmentCompletionSummaryDto
{
    public string AssignmentId { get; set; } = string.Empty;
    public int TotalStudents { get; set; }
    public int SubmittedCount { get; set; }
    public int CheckedCount { get; set; }
    public decimal CompletionRatePercent { get; set; }
}

public class CompletionRateDto
{
    public decimal RatePercent { get; set; }
}
