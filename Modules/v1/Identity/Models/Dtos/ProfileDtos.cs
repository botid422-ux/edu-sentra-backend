using SchoolManagement.Modules.v1.Identity.Models.Enums;

namespace SchoolManagement.Modules.v1.Identity.Models.Dtos;

public class MyProfileDto
{
    public string UserId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? Email { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public string? Address { get; set; }
    public string? ProfilePhotoFileId { get; set; }
    public List<UserRoleType> Roles { get; set; } = [];
}

public class UpdateMyProfileRequestDto
{
    public string? Address { get; set; }
    public string? ProfilePhotoFileId { get; set; }
}

public class UserPreferenceDto
{
    public DateDisplayFormat PreferredDateFormat { get; set; }
}

public class UpdateUserPreferenceRequestDto
{
    public DateDisplayFormat PreferredDateFormat { get; set; }
}
