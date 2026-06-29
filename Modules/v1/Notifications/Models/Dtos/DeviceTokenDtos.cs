using SchoolManagement.Modules.v1.Notifications.Models.Enums;

namespace SchoolManagement.Modules.v1.Notifications.Models.Dtos;

public class RegisterDeviceTokenDto
{
    public DevicePlatform DevicePlatform { get; set; }
    public string DeviceToken { get; set; } = string.Empty;
}

public class DeviceTokenDto
{
    public string DeviceTokenId { get; set; } = string.Empty;
    public string ApplicationUserId { get; set; } = string.Empty;
    public DevicePlatform DevicePlatform { get; set; }
    public string Token { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime? LastSeenAt { get; set; }
}
