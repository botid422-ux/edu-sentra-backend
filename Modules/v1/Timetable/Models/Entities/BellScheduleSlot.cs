using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Timetable.Models.Enums;

namespace SchoolManagement.Modules.v1.Timetable.Models.Entities
{
    public class BellScheduleSlot : SoftDeletableEntity
    {
        public string BellScheduleDayId { get; set; } = string.Empty;
        public int SlotOrder { get; set; }
        public BellScheduleSlotType SlotType { get; set; }
        public int? TeachingPeriodNumber { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }

        public BellScheduleDay? BellScheduleDay { get; set; }

        public ICollection<WeeklyTimetableEntry> WeeklyTimetableEntries { get; set; } = new List<WeeklyTimetableEntry>();
    }
}
