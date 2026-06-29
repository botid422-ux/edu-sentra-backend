namespace SchoolManagement.Modules.v1.Guardians.Models.Dtos;

public class GuardianSummaryDto
{
    public string GuardianId { get; set; } = string.Empty;
    public string SchoolId { get; set; } = string.Empty;
    public string ApplicationUserId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public string? ProfilePictureId { get; set; }
    public bool IsActive { get; set; }
    public string? ApprovedByUserId { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public int NoOfChildren { get; set; }
}

public class GuardianDto
{
    public string GuardianId { get; set; } = string.Empty;
    public string SchoolId { get; set; } = string.Empty;
    public string ApplicationUserId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public string? ProfilePictureId { get; set; }
    public bool IsActive { get; set; }
    public string? ApprovedByUserId { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public List<GuardianLinkDto> StudentLinks { get; set; } = [];
}

public class CreateGuardianFullDto
{
    public string SchoolId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Password { get; set; }
    public string? ProfilePictureId { get; set; }
    public List<GuardianStudentLinkInputDto> StudentLinks { get; set; } = [];
}

public class UpdateGuardianFullDto
{
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Password { get; set; }
    public string? ProfilePictureId { get; set; }
    public bool IsActive { get; set; } = true;
    public List<GuardianStudentLinkInputDto> StudentLinks { get; set; } = [];
}

public class GuardianStudentLinkInputDto
{
    public string StudentId { get; set; } = string.Empty;
    public string GuardianRelationshipTypeId { get; set; } = string.Empty;
    public bool IsPrimary { get; set; }
}

public class GuardianStudentWithDetailsDto
{
    public string StudentId { get; set; } = string.Empty;
    public string SchoolId { get; set; } = string.Empty;
    public string SchoolName { get; set; } = string.Empty;
    public string ApplicationUserId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public string? AdmissionNumber { get; set; }
    public bool IsActive { get; set; }
    public string? ApprovedByUserId { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public string? RollNumber { get; set; }
    public string? AcademicYearId { get; set; }
    public string? AcademicYearName { get; set; }
    public string? AcademicClassId { get; set; }
    public string? AcademicClassName { get; set; }
    public string? SectionId { get; set; }
    public string? SectionName { get; set; }
    public string? EnrollmentStatus { get; set; }
    public string GuardianStudentLinkId { get; set; } = string.Empty;
    public string GuardianRelationshipTypeId { get; set; } = string.Empty;
    public string GuardianRelationshipTypeName { get; set; } = string.Empty;
    public bool IsPrimary { get; set; }
}
