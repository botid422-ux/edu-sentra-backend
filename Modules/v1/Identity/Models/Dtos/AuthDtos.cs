using SchoolManagement.Modules.v1.Identity.Models.Enums;

namespace SchoolManagement.Modules.v1.Identity.Models.Dtos;

public class LoginRequestDto
{
    public string PhoneNumber { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class LoginResponseDto
{
    public bool RequiresRoleSelection { get; set; }
    public string? TemporaryToken { get; set; }
    public int? TemporaryTokenExpiresInSeconds { get; set; }
    public List<RoleOptionDto> Roles { get; set; } = [];
    public TokenResponseDto? Tokens { get; set; }
}

public class RoleOptionDto
{
    public UserRoleType RoleType { get; set; }
    public string? SchoolId { get; set; }
    public string? SchoolName { get; set; }
}

public class SelectRoleRequestDto
{
    public string TemporaryToken { get; set; } = string.Empty;
    public UserRoleType RoleType { get; set; }
}

public class TokenResponseDto
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime AccessTokenExpiresAt { get; set; }
    public DateTime RefreshTokenExpiresAt { get; set; }
    public UserRoleType RoleType { get; set; }
    public string? SchoolId { get; set; }
    public string? SchoolName { get; set; }
}

public class RefreshTokenRequestDto
{
    public string RefreshToken { get; set; } = string.Empty;
}

public class LogoutRequestDto
{
    public string RefreshToken { get; set; } = string.Empty;
}
