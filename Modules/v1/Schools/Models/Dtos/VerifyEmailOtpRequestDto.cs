namespace SchoolManagement.Modules.v1.Schools.Models.Dtos
{
    public class VerifyEmailOtpRequestDto
    {
        public string Email { get; set; } = string.Empty;
        public string OtpCode { get; set; } = string.Empty;
    }
}