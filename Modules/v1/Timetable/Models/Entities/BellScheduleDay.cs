using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Academic.Models.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Entities;
using SchoolManagement.Modules.v1.Timetable.Models.Enums;

namespace SchoolManagement.Modules.v1.Timetable.Models.Entities
{
    public class BellScheduleDay : SoftDeletableEntity
    {
        public string SchoolId { get; set; } = string.Empty;
        public string AcademicYearId { get; set; } = string.Empty;
        public Weekday Weekday { get; set; }
        public bool IsWorkingDay { get; set; } = true;

        public School? School { get; set; }
        public AcademicYear? AcademicYear { get; set; }

        public ICollection<BellScheduleSlot> BellScheduleSlots { get; set; } = new List<BellScheduleSlot>();
    }

}
