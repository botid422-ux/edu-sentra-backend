using SchoolManagement.Modules.v1.Schools.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagement.Modules.v1.Schools.Models.Dtos;

public class CreateSchoolRegistrationRequestDto
{
    [Required(ErrorMessage = "School name is required.")]
    public string SchoolName { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    public string Email { get; set; } = string.Empty;

    public DateOnly? EstablishedDate { get; set; }

    [Required(ErrorMessage = "Country is required.")]
    public string CountryId { get; set; } = string.Empty;

    [Required(ErrorMessage = "State is required.")]
    public string StateId { get; set; } = string.Empty;

    [Required(ErrorMessage = "City is required.")]
    public string CityId { get; set; } = string.Empty;

    public string AcademicDetails { get; set; } = string.Empty;

    [Required(ErrorMessage = "Grade range from is required.")]
    public string GradeRangeFrom { get; set; } = string.Empty;

    [Required(ErrorMessage = "Grade range to is required.")]
    public string GradeRangeTo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Logo file is required.")]
    public IFormFile LogoFile { get; set; } = null!;

    public List<IFormFile>? DocumentFile { get; set; }

    [Required(ErrorMessage = "Admin name is required.")]
    public string AdminName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Admin phone number is required.")]
    public string AdminPhoneNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Admin email is required.")]
    public string AdminEmail { get; set; } = string.Empty;

    [Required(ErrorMessage = "Admin profile photo is required.")]
    public IFormFile AdminProfilePhoto { get; set; } = null!;

    [Required(ErrorMessage = "Admin password is required.")]
    [MinLength(6, ErrorMessage = "Password must be at least 6 characters long.")]
    public string AdminPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Admin confirm password is required.")]
    [Compare(nameof(AdminPassword), ErrorMessage = "Passwords do not match.")]
    public string AdminConfirmPassword { get; set; } = string.Empty;
}

public class SchoolRegistrationStatusDto
{    
    public string SchoolPublicId { get; set; } = string.Empty;
    public string SchoolName { get; set; } = string.Empty;
    public SchoolStatus Status { get; set; }
    public DateTime? VerifiedAt { get; set; }
}

public class ApproveSchoolRequestDto
{
    public string SchoolId { get; set; } = string.Empty;
    public string Remarks { get; set; } = string.Empty;
}

public class RejectSchoolRequestDto
{
    public string SchoooId { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
}

public class SuspendSchoolRequestDto
{
    public string SchoolId { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
}


public class ResendEmailOtpRequestDto
{
    public string SchoolId { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

} 