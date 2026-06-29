namespace SchoolManagement.Modules.v1.Teachers.Models.Dtos;

public class AssignClassTeacherDto
{
    public string SchoolId { get; set; } = string.Empty;
    public string AcademicYearId { get; set; } = string.Empty;
    public string SectionId { get; set; } = string.Empty;
    public string TeacherId { get; set; } = string.Empty;
    public string AssignedByUserId { get; set; } = string.Empty;
}

public class ClassTeacherAssignmentDto
{
    public string ClassTeacherAssignmentId { get; set; } = string.Empty;
    public string SchoolId { get; set; } = string.Empty;
    public string AcademicYearId { get; set; } = string.Empty;
    public string SectionId { get; set; } = string.Empty;
    public string TeacherId { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public string? AssignedByUserId { get; set; }
    public DateTime AssignedAt { get; set; }
}

public class AssignSubjectTeacherDto
{
    public string SchoolId { get; set; } = string.Empty;
    public string AcademicYearId { get; set; } = string.Empty;
    public string SectionId { get; set; } = string.Empty;
    public string SubjectId { get; set; } = string.Empty;
    public string TeacherId { get; set; } = string.Empty;
    public string AssignedByUserId { get; set; } = string.Empty;
}

public class TeacherSubjectAssignmentDto
{
    public string TeacherSubjectAssignmentId { get; set; } = string.Empty;
    public string SchoolId { get; set; } = string.Empty;
    public string AcademicYearId { get; set; } = string.Empty;
    public string SectionId { get; set; } = string.Empty;
    public string SubjectId { get; set; } = string.Empty;
    public string TeacherId { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public string? AssignedByUserId { get; set; }
    public DateTime AssignedAt { get; set; }
}

public class TeacherRoleUpdateDto
{
    public string ApplicationUserId { get; set; } = string.Empty;
    public bool IsHeadTeacher { get; set; }
    public bool IsLibrarian { get; set; }
}
