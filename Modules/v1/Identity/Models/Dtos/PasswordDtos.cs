namespace SchoolManagement.Modules.v1.Identity.Models.Dtos;


//====================================================================================//
public class ForgotPasswordRequestDto
{
    public string PhoneNumber { get; set; } = string.Empty;
}

public class VerifyForgotPasswordRequestDto
{
    public string PhoneNumber { get; set; } = string.Empty;
    public string OtpCode { get; set; } = string.Empty;
}

public class OtpVerifiedResponseDto 
{
    public string passwordResetToken { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;

}


public class ResetPasswordRequestDto
{
    public string PhoneNumber { get; set; } = string.Empty;   
    public string PasswordResetToken { get; set; } = string.Empty;  
    public string NewPassword { get; set; } = string.Empty;
}


//====================================================================================//


public class SendChangePasswordOtpRequestDto
{
    public string CurrentPassword { get; set; } = string.Empty;
}

public class ChangePasswordRequestDto
{
    public string OtpCode { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
}

public class SendPhoneChangeOtpRequestDto
{
    public string NewPhoneNumber { get; set; } = string.Empty;
}

public class VerifyPhoneChangeRequestDto
{
    public string NewPhoneNumber { get; set; } = string.Empty;
    public string EmailOtpCode { get; set; } = string.Empty;
}

public class SendEmailChangeOtpRequestDto
{
    public string NewEmail { get; set; } = string.Empty;
}

public class VerifyEmailChangeRequestDto
{
    public string NewEmail { get; set; } = string.Empty;
    public string OldEmailOtpCode { get; set; } = string.Empty;
    public string NewEmailOtpCode { get; set; } = string.Empty;
}

public class VerifySuperAdminTwoFactorRequestDto
{
    public string OtpCode { get; set; } = string.Empty;
}
