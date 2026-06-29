using SchoolManagement.Modules.v1.Attendance.Models.Enums;

namespace SchoolManagement.Modules.v1.Attendance.Models.Dtos;

public class AttendanceSessionDto
{
    public string AttendanceSessionId { get; set; } = string.Empty;
    public string SchoolId { get; set; } = string.Empty;
    public string AcademicYearId { get; set; } = string.Empty;
    public DateOnly AttendanceDate { get; set; }
    public string? AcademicClassId { get; set; }
    public string? SectionId { get; set; }
    public string SubjectId { get; set; } = string.Empty;
    public string TeacherId { get; set; } = string.Empty;
    public string WeeklyTimetableEntryId { get; set; } = string.Empty;
    public string BellScheduleSlotId { get; set; } = string.Empty;
    public int TeachingPeriodNumber { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public AttendanceSessionStatus Status { get; set; }
    public string? SubmittedByTeacherId { get; set; }
    public DateTime? SubmittedAt { get; set; }
    public DateTime? LockedAt { get; set; }
}

public class AttendanceSessionStudentDto
{
    public string? StudentAttendanceRecordId { get; set; }
    public string AttendanceSessionId { get; set; } = string.Empty;
    public AttendanceSessionStatus AttendanceSessionStatus { get; set; }
    public string EnrollmentId { get; set; } = string.Empty;
    public string StudentId { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public string? RollNumber { get; set; }
    public string? ProfilePictureId { get; set; }
    public StudentAttendanceStatus? Status { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedByUserId { get; set; }
    public DateTime? MarkedAt { get; set; }
}

public class StudentAttendanceMarkDto
{
    public string EnrollmentId { get; set; } = string.Empty;
    public StudentAttendanceStatus Status { get; set; }
}

public class MarkAttendanceRequestDto
{
    public List<StudentAttendanceMarkDto> Records { get; set; } = [];
}

public class TeacherTodayTimetableItemDto
{
    public string WeeklyTimetableEntryId { get; set; } = string.Empty;
    public string? AttendanceSessionId { get; set; }
    public string AcademicClassId { get; set; } = string.Empty;
    public string? SectionId { get; set; }
    public string ClassName { get; set; } = string.Empty;
    public string? SectionName { get; set; }
    public string SubjectName { get; set; } = string.Empty;
    public int TeachingPeriodNumber { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public AttendanceSessionStatus? SessionStatus { get; set; }
}

public class StudentSessionAttendanceDto
{
    public string AttendanceSessionId { get; set; } = string.Empty;
    public string EnrollmentId { get; set; } = string.Empty;
    public StudentAttendanceStatus? Status { get; set; }
    public DateTime? MarkedAt { get; set; }
}

public class ClassPeriodDto
{
    public string WeeklyTimetableEntryId { get; set; } = string.Empty;
    public int PeriodNumber { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public string SubjectName { get; set; } = string.Empty;
    public string TeacherName { get; set; } = string.Empty;
    public string? AttendanceSessionId { get; set; }
    public AttendanceSessionStatus? SessionStatus { get; set; }
}

public class AdminSessionStudentsResponseDto
{
    public AttendanceSessionDto Session { get; set; } = null!;
    public List<AttendanceSessionStudentDto> Students { get; set; } = [];
}

public class AdminAttendanceUpsertRecordDto
{
    public string AttendanceSessionId { get; set; } = string.Empty;
    public string EnrollmentId { get; set; } = string.Empty;
    public StudentAttendanceStatus Status { get; set; }
}

public class AdminAttendanceUpsertRequestDto
{
    public List<AdminAttendanceUpsertRecordDto> Records { get; set; } = [];
}
