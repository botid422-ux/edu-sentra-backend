using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Attendance.Models.Enums;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Students.Models.Entities;

namespace SchoolManagement.Modules.v1.Attendance.Models.Entities
{
    public class StudentAttendanceRecord : AuditableEntity
    {
        public string AttendanceSessionId { get; set; } = string.Empty;
        public string EnrollmentId { get; set; } = string.Empty;
        public StudentAttendanceStatus Status { get; set; }
        public string? MarkedByUserId { get; set; }
        public DateTime? MarkedAt { get; set; }

        public AttendanceSession? AttendanceSession { get; set; }
        public Enrollment? Enrollment { get; set; }
        public ApplicationUser? MarkedByUser { get; set; }
    }
}
