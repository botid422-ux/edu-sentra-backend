using SchoolManagement.Modules.v1.Timetable.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagement.Modules.v1.Timetable.Models.Dtos;

public class BellScheduleDayUpsertDto
{
    public string SchoolId { get; set; } = string.Empty;
    public string AcademicYearId { get; set; } = string.Empty;
    public Weekday Weekday { get; set; }
    public bool IsWorkingDay { get; set; } = true;
}

public class BellScheduleSlotUpsertDto
{    
    public string BellScheduleDayId { get; set; } = string.Empty;
    /// <summary>
    /// It is the order of every time period like 1st, 2nd, 3rd, etc. It includes all teaching, break, and other periods. It is used to sort the time periods in a day.
    /// </summary>  
    [RegularExpression("^[1-9][0-9]*$", ErrorMessage = "SlotOrder must be a positive integer and not zero.")]
    public int SlotOrder { get; set; }
    public BellScheduleSlotType SlotType { get; set; }
    /// <summary>
    /// It is the teaching period number for the slot. It is only applicable for teaching periods and should be null for break and other periods. It is used to identify the teaching periods in a day and to link them with the timetable entries.
    /// </summary>
    [RegularExpression("^[1-9][0-9]*$", ErrorMessage = "TeachingPeriodNumber must be a positive integer and not zero.")]
    public int? TeachingPeriodNumber { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
}

public class BellScheduleSlotDto
{
    public string BellScheduleSlotId { get; set; } = string.Empty;
    public string BellScheduleDayId { get; set; } = string.Empty;
    public int SlotOrder { get; set; }
    public BellScheduleSlotType SlotType { get; set; }
    public int? TeachingPeriodNumber { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
}

public class BellScheduleDayDto
{
    public string BellScheduleDayId { get; set; } = string.Empty;
    public string SchoolId { get; set; } = string.Empty;
    public string AcademicYearId { get; set; } = string.Empty;
    public Weekday Weekday { get; set; }
    public bool IsWorkingDay { get; set; }
    public List<BellScheduleSlotDto> Slots { get; set; } = [];
}
