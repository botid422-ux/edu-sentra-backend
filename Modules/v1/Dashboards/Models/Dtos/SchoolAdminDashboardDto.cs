namespace SchoolManagement.Modules.v1.Dashboards.Models.Dtos
{
    public class SchoolAdminDashboardDto
    {
        public string SchoolId { get; set; } = string.Empty;
        public string SchoolName { get; set; } = string.Empty;
        public string? SchoolPublicId { get; set; }
        public string? CityName { get; set; }
        public bool IsSchoolEmailVerified { get; set; }
        public bool IsSchoolActive { get; set; }

        public int TotalStudents { get; set; }
        public int TotalTeachers { get; set; }
        public int TotalGuardians { get; set; }
        public int TotalClasses { get; set; }
        public int TotalSections { get; set; }
        public int TotalSubjects { get; set; }

        public int PendingStudentApplications { get; set; }
        public int PendingTeacherApplications { get; set; }
        public int PendingGuardianApplications { get; set; }
        public int PendingSchoolAdminRequests { get; set; }
        public int PendingNotices { get; set; }

        public List<SchoolAdminRecentStudentDto> RecentStudents { get; set; } = [];
        public List<SchoolAdminRecentTeacherDto> RecentTeachers { get; set; } = [];
        public List<SchoolAdminPendingStudentApplicationDto> RecentStudentApplications { get; set; } = [];
        public List<SchoolAdminPendingTeacherApplicationDto> RecentTeacherApplications { get; set; } = [];
        public List<SchoolAdminPendingGuardianApplicationDto> RecentGuardianApplications { get; set; } = [];
        public List<SchoolAdminRecentNoticeDto> RecentNotices { get; set; } = [];
    }

    public class SchoolAdminRecentStudentDto
    {
        public string StudentId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? AcademicClassName { get; set; }
        public string? SectionName { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class SchoolAdminRecentTeacherDto
    {
        public string TeacherId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public bool IsHeadTeacher { get; set; }
        public bool IsLibrarian { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class SchoolAdminPendingStudentApplicationDto
    {
        public string ApplicationId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? ApplyingForClassName { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class SchoolAdminPendingTeacherApplicationDto
    {
        public string ApplicationId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? SubjectSpecialization { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class SchoolAdminPendingGuardianApplicationDto
    {
        public string ApplicationId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class SchoolAdminRecentNoticeDto
    {
        public string NoticeId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public bool IsPublished { get; set; }
        public DateTime? PublishedAt { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
