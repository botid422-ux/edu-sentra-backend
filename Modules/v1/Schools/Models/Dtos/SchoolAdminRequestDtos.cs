using SchoolManagement.Modules.v1.Schools.Models.Enums;

namespace SchoolManagement.Modules.v1.Schools.Models.Dtos;

public class CreateSchoolAdminRequestDto
{
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? Email { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public string? Address { get; set; }
    public string Reason { get; set; } = string.Empty;
}

public class ReviewSchoolAdminRequestDto
{
    public ReviewStatus Action { get; set; }
    public bool SendInviteEmail { get; set; }
    public bool GenerateTemporaryPassword { get; set; }
    public string? Remarks { get; set; }
}

public class SchoolAdminRequestDto
{
    public string RequestId { get; set; } = string.Empty;
    public string SchoolId { get; set; } = string.Empty;
    public string RequestedByUserId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? Email { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public string? Address { get; set; }
    public string Reason { get; set; } = string.Empty;
    public ReviewStatus Status { get; set; }
    public string? ReviewedByUserId { get; set; }
    public DateTime? ReviewedAtUtc { get; set; }
}

public class SchoolAdminDto
{
    public string SchoolAdminId { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? Email { get; set; }
    public bool IsActive { get; set; }
}
