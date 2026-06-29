using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Academic.Models.Entities;
using SchoolManagement.Modules.v1.Attendance.Models.Enums;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Entities;
using SchoolManagement.Modules.v1.Teachers.Models.Entities;
using SchoolManagement.Modules.v1.Timetable.Models.Entities;

namespace SchoolManagement.Modules.v1.Attendance.Models.Entities
{
    public class AttendanceSession : AuditableEntity
    {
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
        public AttendanceSessionStatus Status { get; set; } = AttendanceSessionStatus.Open;
        public string? SubmittedByTeacherId { get; set; }
        public DateTime? SubmittedAt { get; set; }
        public DateTime? LockedAt { get; set; }

        public School? School { get; set; }
        public AcademicYear? AcademicYear { get; set; }
        public AcademicClass? AcademicClass { get; set; }
        public Section? Section { get; set; }
        public Subject? Subject { get; set; }
        public Teacher? Teacher { get; set; }
        public WeeklyTimetableEntry? WeeklyTimetableEntry { get; set; }
        public BellScheduleSlot? BellScheduleSlot { get; set; }
        public ApplicationUser? SubmittedByTeacher { get; set; }

        public ICollection<StudentAttendanceRecord> StudentAttendanceRecords { get; set; } = new List<StudentAttendanceRecord>();
    }
}
