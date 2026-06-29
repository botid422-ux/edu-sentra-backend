using SchoolManagement.Modules.v1.Attendance.Models.Enums;

namespace SchoolManagement.Modules.v1.Attendance.Models.Dtos;

public class StudentAttendanceReportItemDto
{
    public string AttendanceSessionId { get; set; } = string.Empty;
    public DateOnly AttendanceDate { get; set; }
    public string SubjectId { get; set; } = string.Empty;
    public StudentAttendanceStatus? Status { get; set; }
    public bool IsLeaveAdjusted { get; set; }
}

public class StudentAttendanceReportDto
{
    public string StudentId { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public int TotalSessions { get; set; }
    public int PresentCount { get; set; }
    public int AbsentCount { get; set; }
    public decimal AttendancePercentage { get; set; }
    public List<StudentAttendanceReportItemDto> Items { get; set; } = [];
}

public class SectionAttendanceStudentSummaryDto
{
    public string EnrollmentId { get; set; } = string.Empty;
    public string StudentId { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public int TotalSessions { get; set; }
    public int PresentCount { get; set; }
    public int AbsentCount { get; set; }
    public decimal AttendancePercentage { get; set; }
}

public class SectionAttendanceReportDto
{
    public string SchoolId { get; set; } = string.Empty;
    public string AcademicYearId { get; set; } = string.Empty;
    public string SectionId { get; set; } = string.Empty;
    public int TotalSessions { get; set; }
    public decimal SectionAttendancePercentage { get; set; }
    public List<SectionAttendanceStudentSummaryDto> Students { get; set; } = [];
}

public class AttendanceSummaryDto
{
    public int TotalSessions { get; set; }
    public int OpenSessions { get; set; }
    public int LockedSessions { get; set; }
    public int NotTakenSessions { get; set; }
    public int TotalStudentRecords { get; set; }
    public int PresentCount { get; set; }
    public int AbsentCount { get; set; }
}
