using SchoolManagement.Modules.v1.Assignments.Models.Enums;

namespace SchoolManagement.Modules.v1.Assignments.Models.Dtos;

public class AssignmentUpsertDto
{
    public string AcademicYearId { get; set; } = string.Empty;
    public string AcademicClassId { get; set; } = string.Empty;
    public string? SectionId { get; set; }
    public string SubjectId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime DueAt { get; set; }
    public bool IsActive { get; set; } = true;
    public List<string> FileIds { get; set; } = [];
}

public class AssignmentAdminCreateDto
{
    public string SchoolId { get; set; } = string.Empty;
    public string AcademicYearId { get; set; } = string.Empty;
    public string AcademicClassId { get; set; } = string.Empty;
    public string? SectionId { get; set; }
    public string SubjectId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime DueAt { get; set; }
    public bool IsActive { get; set; } = true;
    public List<string> FileIds { get; set; } = [];
}

public class AssignmentListItemDto
{
    public string AssignmentId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string SubjectName { get; set; } = string.Empty;
    public string TeacherName { get; set; } = string.Empty;
    public string ClassName { get; set; } = string.Empty;
    public string? SectionName { get; set; }
    public DateTime DueAt { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<string> FileIds { get; set; } = [];
}

public class AssignmentDto
{
    public string AssignmentId { get; set; } = string.Empty;
    public string SchoolId { get; set; } = string.Empty;
    public string AcademicYearId { get; set; } = string.Empty;
    public string AcademicClassId { get; set; } = string.Empty;
    public string? SectionId { get; set; }
    public string SubjectId { get; set; } = string.Empty;
    public string TeacherId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime DueAt { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class AssignmentPracticalCalculationDto
{
    public string AssignmentId { get; set; } = string.Empty;
    public DateTime DueAt { get; set; }
    public int TotalSubmissions { get; set; }
    public int CheckedSubmissions { get; set; }
}

public class StudentCanSubmitDto
{
    public bool CanSubmit { get; set; }
    public string? Reason { get; set; }
}
