using SchoolManagement.Modules.v1.Schools.Models.Enums;

namespace SchoolManagement.Modules.v1.Schools.Models.Dtos;

public class ActiveSchoolForStudentRegistrationDto
{
    public string SchoolPublicId { get; set; } = string.Empty;
    public string SchoolName { get; set; } = string.Empty;
}
public class SchoolListQueryDto
{    
    public string? Search { get; set; }
    public string? CountryId { get; set; }
    public string? StateId { get; set; }
    public string? CityId { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public class SchoolListItemDto
{
    public string SchoolId { get; set; } = string.Empty;
    public string SchoolPublicId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string SchoolCode { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string CityName { get; set; } = string.Empty;
    public SchoolStatus Status { get; set; }
}

public class SchoolDetailDto
{
    public string SchoolId { get; set; } = string.Empty;
    public string SchoolPublicId { get; set; } = string.Empty;
    public string SchoolCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? Email { get; set; }
    public DateOnly? EstablishedDate { get; set; }
    public string CountryId { get; set; } = string.Empty;
    public string StateId { get; set; } = string.Empty;
    public string CityId { get; set; } = string.Empty;
    public string? AcademicDetails { get; set; }
    public string? GradeRangeFrom { get; set; }
    public string? GradeRangeTo { get; set; }
    public string? LogoFileId { get; set; }
    public SchoolStatus Status { get; set; }
    public int StudentBorrowLimit { get; set; }
    public int TeacherBorrowLimit { get; set; }
}

public class UpdateSchoolProfileRequestDto
{
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? Email { get; set; }
    public DateOnly? EstablishedDate { get; set; }
    public string? AcademicDetails { get; set; }
    public string? GradeRangeFrom { get; set; }
    public string? GradeRangeTo { get; set; }
    public string? LogoFileId { get; set; }
}

public class SchoolDocumentDto
{
    public string SchoolDocumentId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string FileId { get; set; } = string.Empty;
    public string DocumentType { get; set; } = string.Empty;
}

public class SchoolSettingsDto
{
    public int StudentBorrowLimit { get; set; }
    public int TeacherBorrowLimit { get; set; }
}

public class UpdateSchoolSettingsRequestDto
{
    public int StudentBorrowLimit { get; set; }
    public int TeacherBorrowLimit { get; set; }
}
