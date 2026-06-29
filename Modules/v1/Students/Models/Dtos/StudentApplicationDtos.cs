using SchoolManagement.Modules.v1.Schools.Models.Enums;

namespace SchoolManagement.Modules.v1.Students.Models.Dtos;

public class CreateStudentApplicationDto
{
    public string SchoolId { get; set; } = string.Empty;
    public string ApplicationUserId { get; set; } = string.Empty;
    public string AcademicYearId { get; set; } = string.Empty;
    public string AcademicClassId { get; set; } = string.Empty;
}

public class ReviewStudentApplicationDto
{
    public string ReviewedByUserId { get; set; } = string.Empty;
    public string? RejectionReason { get; set; }
    public string? AcademicYearId { get; set; }
    public string? AcademicClassId { get; set; }
    public string? SectionId { get; set; }
    public string? RollNumber { get; set; }
    public DateOnly? StartDate { get; set; }
    public string? AdmissionNumber { get; set; }
}

public class StudentApplicationDto
{
    public string StudentApplicationId { get; set; } = string.Empty;
    public string SchoolId { get; set; } = string.Empty;
    public string ApplicationUserId { get; set; } = string.Empty;
    public string AcademicYearId { get; set; } = string.Empty;
    public string AcademicClassId { get; set; } = string.Empty;
    public ReviewStatus Status { get; set; }
    public int AttemptCount { get; set; }
    public int RejectionCount { get; set; }
    public string? RejectionReason { get; set; }
    public string? ReviewedByUserId { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public string? ApprovedStudentId { get; set; }
}
