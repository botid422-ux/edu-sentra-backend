using System.ComponentModel.DataAnnotations;

namespace SchoolManagement.Modules.v1.Students.Models.Dtos;


public class OpenStudentRegistrationRequestDto
{
    [Required]
    public string SchoolPublicId { get; set; } = string.Empty;
    [Required]
    public string FullName { get; set; } = string.Empty;
    [Required]
    public string PhoneNumber { get; set; } = string.Empty;
    [Required]
    public string Email { get; set; } = string.Empty;
    [Required]
    public string Password { get; set; } = string.Empty;
    [Required]
    public DateOnly DateOfBirth { get; set; }
    [Required]
    public string? Address { get; set; }      
}

public class SchoolAdminCreateStudentRequestDto
{
    public string? ProfilePictureId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = null!;
    public string Password { get; set; } = string.Empty;
    public DateOnly? DateOfBirth { get; set; }
    public string? Address { get; set; }  
    public string AcademicYearId { get; set; } = string.Empty;
    public string AcademicClassId { get; set; } = string.Empty;
    public string? SectionId { get; set; } = null;  
    public string? RollNumber { get; set; }
}

public class StudentOperationResultDto
{
    public string UserId { get; set; } = string.Empty;
    public string SchoolId { get; set; } = string.Empty;
    public string? StudentId { get; set; }
    public string? StudentApplicationId { get; set; }
    public string Message { get; set; } = string.Empty;
}

public class StudentDto
{
    public string StudentId { get; set; } = string.Empty;
    public string SchoolId { get; set; } = string.Empty;
    public string ApplicationUserId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? ProfilePictureId { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public string? AdmissionNumber { get; set; }
    public bool IsActive { get; set; }
    public string? ApprovedByUserId { get; set; }
    public DateTime? ApprovedAt { get; set; }
}

public class UpdateStudentStatusDto
{
    public bool IsActive { get; set; }
}

public class StudentWithDetailsDto
{
    public string StudentId { get; set; } = string.Empty;
    public string SchoolId { get; set; } = string.Empty;
    public string SchoolName { get; set; } = string.Empty;
    public string ApplicationUserId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? ProfilePictureId { get; set; }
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
}

public class UpdateStudentDetailsDto
{
    public string? ProfilePictureId { get; set; }
    [Required]
    public string FullName { get; set; } = string.Empty;
    [Required]
    public string PhoneNumber { get; set; } = string.Empty;
    [Required]
    public string Email { get; set; } = string.Empty;
    public DateOnly? DateOfBirth { get; set; }
    public string? Address { get; set; }
    public string? RollNumber { get; set; }
    public string? AdmissionNumber { get; set; }
}
