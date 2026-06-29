using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Academic.Models.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Entities;
using SchoolManagement.Modules.v1.Teachers.Models.Entities;
using SchoolManagement.Modules.v1.Timetable.Models.Enums;

namespace SchoolManagement.Modules.v1.Timetable.Models.Entities
{
    public class WeeklyTimetableEntry : SoftDeletableEntity
    {
        public string SchoolId { get; set; } = string.Empty;
        public string AcademicYearId { get; set; } = string.Empty;
        public string AcademicClassId { get; set; } = string.Empty;
        public string? SectionId { get; set; }
        public Weekday Weekday { get; set; }
        public string BellScheduleSlotId { get; set; } = string.Empty;
        public string SubjectId { get; set; } = string.Empty;
        public string TeacherId { get; set; } = string.Empty;

        public School? School { get; set; }
        public AcademicYear? AcademicYear { get; set; }
        public AcademicClass? AcademicClass { get; set; }
        public Section? Section { get; set; }
        public BellScheduleSlot? BellScheduleSlot { get; set; }
        public Subject? Subject { get; set; }
        public Teacher? Teacher { get; set; }
    }
}
