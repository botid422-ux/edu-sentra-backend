using SchoolManagement.Modules.v1.Academic.Models.Enums;

namespace SchoolManagement.Modules.v1.Academic.Models.Dtos;

public class AcademicYearUpsertDto
{
    public string Name { get; set; } = string.Empty;
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
}

public class AcademicClassUpsertDto
{
    public string Name { get; set; } = string.Empty;
    public int TotalPeriodsPerWeek { get; set; }
    public bool IsActive { get; set; } = true;
}

public class SectionUpsertDto
{
    public string Name { get; set; } = string.Empty;
    public bool IsDefault { get; set; }
    public bool IsActive { get; set; } = true;
}

public class SubjectUpsertDto
{
    public string Name { get; set; } = string.Empty;
    public SubjectType SubjectType { get; set; } = SubjectType.Compulsory;
    public int CreditHours { get; set; }
    public bool HasPractical { get; set; }
    public bool IsActive { get; set; } = true;
}

public class HolidayUpsertDto
{
    public string SchoolId { get; set; } = string.Empty;
    public string AcademicYearId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
}

public class GradeScaleUpsertDto
{
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public class LookupDto
{
    public string ProfilePictureId { get; set; } = string.Empty;
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Roll_NO { get; set; } = string.Empty;
}

public class AssignDefaultSubjectsResultDto
{
    public int CreatedCount { get; set; }
    public int SkippedCount { get; set; }
    public List<string> CreatedSubjects { get; set; } = new();
    public List<string> SkippedSubjects { get; set; } = new();
    public string ClassName { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}
