namespace SchoolManagement.Modules.v1.Dashboards.Models.Dtos
{
    public class SuperAdminDashboardDto
    {
        public int TotalSchools { get; set; }
        public int PendingVerificationSchools { get; set; }
        public int ActiveSchools { get; set; }
        public int RejectedSchools { get; set; }
        public int SuspendedSchools { get; set; }

        public int TotalSchoolAdmins { get; set; }
        public int PendingSchoolAdminRequests { get; set; }
        public int PendingSchoolCodeChangeRequests { get; set; }
        public int PendingAuditLogAccessRequests { get; set; }

        public List<SuperAdminRecentSchoolDto> RecentSchoolRegistrations { get; set; } = [];
        public List<SuperAdminPendingSchoolDto> PendingSchools { get; set; } = [];
        public List<SuperAdminSchoolAdminRequestDto> RecentSchoolAdminRequests { get; set; } = [];
        public List<SuperAdminAuditLogRequestDto> RecentAuditLogRequests { get; set; } = [];
    }

    public class SuperAdminRecentSchoolDto
    {
        public string SchoolId { get; set; } = string.Empty;
        public string SchoolPublicId { get; set; } = string.Empty;
        public string SchoolName { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? CityName { get; set; }
        public string? LogoFileId { get; set; }
        public bool IsSchoolEmailVerified { get; set; }
        public bool IsAdminEmailVerified { get; set; }
        public DateTime CreatedAt { get; set; }
        public string AdminName { get; set; } = string.Empty;
        public string AdminPhoneNumber { get; set; } = string.Empty;
        public string AdminEmail { get; set; } = string.Empty;
    }

    public class SuperAdminPendingSchoolDto
    {
        public string SchoolId { get; set; } = string.Empty;
        public string SchoolPublicId { get; set; } = string.Empty;
        public string SchoolName { get; set; } = string.Empty;
        public string? CityName { get; set; }
        public string? Email { get; set; }
        public string AdminName { get; set; } = string.Empty;
        public string AdminEmail { get; set; } = string.Empty;
        public bool IsSchoolEmailVerified { get; set; }
        public bool IsAdminEmailVerified { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class SuperAdminSchoolAdminRequestDto
    {
        public string RequestId { get; set; } = string.Empty;
        public string SchoolId { get; set; } = string.Empty;
        public string SchoolName { get; set; } = string.Empty;
        public string RequestedByUserId { get; set; } = string.Empty;
        public string RequestedByName { get; set; } = string.Empty;
        public string ProposedAdminName { get; set; } = string.Empty;
        public string ProposedAdminPhoneNumber { get; set; } = string.Empty;
        public string ProposedAdminEmail { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class SuperAdminAuditLogRequestDto
    {
        public string RequestId { get; set; } = string.Empty;
        public string SchoolId { get; set; } = string.Empty;
        public string SchoolName { get; set; } = string.Empty;
        public string RequestedByUserId { get; set; } = string.Empty;
        public string RequestedByName { get; set; } = string.Empty;
        public string? RequestedForRole { get; set; }
        public DateOnly? FromDate { get; set; }
        public DateOnly? ToDate { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}