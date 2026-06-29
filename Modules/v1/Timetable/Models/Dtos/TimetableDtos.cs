using SchoolManagement.Modules.v1.Timetable.Models.Enums;

namespace SchoolManagement.Modules.v1.Timetable.Models.Dtos;

public class WeeklyTimetableEntryUpsertDto
{
    public string SchoolId { get; set; } = string.Empty;
    public string AcademicYearId { get; set; } = string.Empty;
    public string AcademicClassId { get; set; } = string.Empty;
    public string SectionId { get; set; } = string.Empty;
    public Weekday Weekday { get; set; }
    public string BellScheduleSlotId { get; set; } = string.Empty;
    public string SubjectId { get; set; } = string.Empty;
    public string TeacherId { get; set; } = string.Empty;
}

public class ClassTimetableEntryUpsertDto
{
    public string SchoolId { get; set; } = string.Empty;
    public string AcademicYearId { get; set; } = string.Empty;
    public string AcademicClassId { get; set; } = string.Empty;
    public Weekday Weekday { get; set; }
    public string BellScheduleSlotId { get; set; } = string.Empty;
    public string SubjectId { get; set; } = string.Empty;
    public string TeacherId { get; set; } = string.Empty;
}

public class BulkTimetableAssignDto
{
    public string AcademicClassId { get; set; } = string.Empty;
    public string BellScheduleSlotId { get; set; } = string.Empty;
    public string SubjectId { get; set; } = string.Empty;
    public string TeacherId { get; set; } = string.Empty;
    public List<Weekday> Weekdays { get; set; } = new();
}

public class WeeklyTimetableEntryDto
{
    public string WeeklyTimetableEntryId { get; set; } = string.Empty;
    public string SchoolId { get; set; } = string.Empty;
    public string AcademicYearId { get; set; } = string.Empty;
    public string? AcademicClassId { get; set; }
    public string SectionId { get; set; } = string.Empty;
    public Weekday Weekday { get; set; }
    public string BellScheduleSlotId { get; set; } = string.Empty;
    public int SlotOrder { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public string SubjectId { get; set; } = string.Empty;
    public string SubjectName { get; set; } = string.Empty;
    public string TeacherId { get; set; } = string.Empty;
    public string TeacherName { get; set; } = string.Empty;
}

public class MasterTimetableDto
{
    public string AcademicYearId { get; set; } = string.Empty;
    public string AcademicYearName { get; set; } = string.Empty;
    public string SchoolId { get; set; } = string.Empty;
    public string SchoolName { get; set; } = string.Empty;
    public List<MasterTimetableClassDto> Classes { get; set; } = new();
}

public class MasterTimetableClassDto
{
    public string AcademicClassId { get; set; } = string.Empty;
    public string AcademicClassName { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public List<MasterTimetableSectionDto> Sections { get; set; } = new();
}

public class MasterTimetableSectionDto
{
    public string SectionId { get; set; } = string.Empty;
    public string SectionName { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public List<MasterTimetablePeriodDto> Periods { get; set; } = new();
}

public class MasterTimetablePeriodDto
{
    public int SlotOrder { get; set; }
    public int? TeachingPeriodNumber { get; set; }
    public string Header { get; set; } = string.Empty;
    public string TimeLabel { get; set; } = string.Empty;
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public BellScheduleSlotType SlotType { get; set; }
    public bool IsTeachingPeriod { get; set; }
    public string DisplayText { get; set; } = string.Empty;
    public List<MergedDayEntryDto> MergedEntries { get; set; } = new();
}

public class MergedDayEntryDto
{
    public string DayRangeLabel { get; set; } = string.Empty;
    public string SubjectName { get; set; } = string.Empty;
    public string TeacherName { get; set; } = string.Empty;
    public string DisplayText { get; set; } = string.Empty;
}
