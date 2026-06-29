using SchoolManagement.Modules.v1.Schools.Models.Enums;

namespace SchoolManagement.Modules.v1.Teachers.Models.Dtos;

public class CreateTeacherApplicationDto
{
    public string SchoolId { get; set; } = string.Empty;
    public string ApplicationUserId { get; set; } = string.Empty;
    public string? AppliedSubjectText { get; set; }
    public string? Level { get; set; }
}

public class TeacherApplicationReviewDto
{
    public string ReviewedByUserId { get; set; } = string.Empty;
    public string? RejectionReason { get; set; }
}

public class TeacherApplicationDto
{
    public string TeacherApplicationId { get; set; } = string.Empty;
    public string SchoolId { get; set; } = string.Empty;
    public string ApplicationUserId { get; set; } = string.Empty;
    public string? AppliedSubjectText { get; set; }
    public string? Level { get; set; }
    public ReviewStatus Status { get; set; }
    public int AttemptCount { get; set; }
    public int RejectionCount { get; set; }
    public string? RejectionReason { get; set; }
    public string? ReviewedByUserId { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public string? ApprovedTeacherId { get; set; }
}
