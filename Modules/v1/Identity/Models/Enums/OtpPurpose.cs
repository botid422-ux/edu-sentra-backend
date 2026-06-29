namespace SchoolManagement.Modules.v1.Identity.Models.Enums
{
    public enum OtpPurpose
    {
        ForgotPassword = 1,
        ChangePassword = 2,
        ChangePhoneNumber = 3,
        ChangeEmailOld = 4,
        ChangeEmailNew = 5,
        SuperAdminLogin2Fa = 6,
        UserEmailVerification = 7,
        SchoolAdminEmailVerification = 7,
        SchoolRegistrationEmailVerification = 8,
    }
}