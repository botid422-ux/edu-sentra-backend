using SchoolManagement.Modules.v1.Students.Models.Enums;

namespace SchoolManagement.Modules.v1.Students.Models.Dtos;

public class EnrollmentUpsertDto
{
    public string SchoolId { get; set; } = string.Empty;
    public string AcademicYearId { get; set; } = string.Empty;
    public string StudentId { get; set; } = string.Empty;
    public string AcademicClassId { get; set; } = string.Empty;
    public string? SectionId { get; set; }
    public string? RollNumber { get; set; }
    public DateOnly StartDate { get; set; }
}

public class UpdateEnrollmentStatusDto
{
    public EnrollmentStatus Status { get; set; }
    public DateOnly? EndDate { get; set; }
}

public class EnrollmentDto
{
    public string EnrollmentId { get; set; } = string.Empty;
    public string SchoolId { get; set; } = string.Empty;
    public string AcademicYearId { get; set; } = string.Empty;
    public string StudentId { get; set; } = string.Empty;
    public string AcademicClassId { get; set; } = string.Empty;
    public string? SectionId { get; set; }
    public string? RollNumber { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public EnrollmentStatus Status { get; set; }
}
