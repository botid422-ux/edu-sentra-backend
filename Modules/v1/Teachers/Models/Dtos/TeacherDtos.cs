using System.ComponentModel.DataAnnotations;
using SchoolManagement.Modules.v1.Teachers.Models.Enums;

namespace SchoolManagement.Modules.v1.Teachers.Models.Dtos;



public record TeacherListItemDto
{
    public string TeacherId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string ProfilePictureId { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public class TeacherDto
{
    public string TeacherId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? ProfilePictureId { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public string? Level { get; set; }
    public string? Address { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public Qualification? Qualification { get; set; }
    public string? ExpertiseSubject { get; set; }
    public DateOnly? TeachingStartDate { get; set; }
    public bool IsActive { get; set; }
}







public class UpdateTeacherStatusDto
{
    public bool IsActive { get; set; }
}

public class UpdateTeacherDetailsDto
{
    public string? ProfilePictureId { get; set; }
    [Required]
    public string FullName { get; set; } = string.Empty;
    [Required]
    public string PhoneNumber { get; set; } = string.Empty;
    [Required]
    public string Email { get; set; } = string.Empty;
    public string? Password { get; set; }
    public string? Level { get; set; }
    public string? Address { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public Qualification? Qualification { get; set; }
    public string? ExpertiseSubject { get; set; }
    public DateOnly? TeachingStartDate { get; set; }
    public bool IsActive { get; set; } = true;
}

public class CreateTeacherByAdminDto
{
    public string? ProfilePictureId { get; set; } = null;
    public string FullName { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string? Level { get; set; }
    public string? Address { get; set; }
    public bool IsActive { get; set; }
    public DateOnly? DateOfBirth { get; set; } = null;
    public Qualification? Qualification { get; set; }
    public string? ExpertiseSubject { get; set; } =string.Empty;
    public DateOnly? TeachingStartDate { get; set; } = null;

}



