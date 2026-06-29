using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Identity.Services;
using SchoolManagement.Modules.v1.Academic.Models.Entities;
using SchoolManagement.Modules.v1.Timetable.Models.Dtos;
using SchoolManagement.Modules.v1.Timetable.Models.Entities;
using SchoolManagement.Modules.v1.Timetable.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagement.Modules.v1.Timetable.Services
{
    public class TimetableService
    {
        private readonly ApplicationDbContext _context;
        private readonly AuthService _authService;

        public TimetableService(ApplicationDbContext context, AuthService authService)
        {
            _context = context;
            _authService = authService;
        }

        //=======================
        public async Task<List<WeeklyTimetableEntryDto>> GetSectionTimetableAsync(string schoolId, string academicYearId, string sectionId, CancellationToken cancellationToken = default)
        {
            return await _context.WeeklyTimetableEntries.AsNoTracking()
                .Where(x => x.SchoolId == schoolId && x.AcademicYearId == academicYearId && x.SectionId == sectionId && !x.IsDeleted)
                .Include(x => x.BellScheduleSlot)
                .Include(x => x.Subject)
                .Include(x => x.Teacher).ThenInclude(t => t.ApplicationUser)
                .OrderBy(x => x.Weekday)
                .ThenBy(x => x.BellScheduleSlot != null ? x.BellScheduleSlot.SlotOrder : int.MaxValue)
                .Select(x => MapDto(x))
                .ToListAsync(cancellationToken);
        }

        //=======================
        public async Task<List<WeeklyTimetableEntryDto>> GetTeacherTimetableAsync(string schoolId, string academicYearId, string teacherId, CancellationToken cancellationToken = default)
        {
            return await _context.WeeklyTimetableEntries.AsNoTracking()
                .Where(x => x.SchoolId == schoolId && x.AcademicYearId == academicYearId && x.TeacherId == teacherId && !x.IsDeleted)
                .Include(x => x.BellScheduleSlot)
                .OrderBy(x => x.Weekday)
                .ThenBy(x => x.BellScheduleSlot != null ? x.BellScheduleSlot.SlotOrder : int.MaxValue)
                .Select(x => MapDto(x))
                .ToListAsync(cancellationToken);
        }

        //=======================
        public async Task<WeeklyTimetableEntryDto> GetEntryByIdAsync(string weeklyTimetableEntryId, CancellationToken cancellationToken = default)
        {
            var entry = await _context.WeeklyTimetableEntries.AsNoTracking()
                .Include(x => x.BellScheduleSlot)
                .FirstOrDefaultAsync(x => x.Id == weeklyTimetableEntryId && !x.IsDeleted, cancellationToken);

            if (entry == null) throw new NotFoundException("Timetable entry not found.");
            return MapDto(entry);
        }

        //=======================
        public async Task<WeeklyTimetableEntryDto> CreateEntryAsync(WeeklyTimetableEntryUpsertDto request, string actorUserId, CancellationToken cancellationToken = default)
        {
            await ValidateEntryRequest(request, null, cancellationToken);

            var entry = new WeeklyTimetableEntry
            {
                Id = Guid.NewGuid().ToString(),
                SchoolId = request.SchoolId,
                AcademicYearId = request.AcademicYearId,
                AcademicClassId = request.AcademicClassId,
                SectionId = request.SectionId,
                Weekday = request.Weekday,
                BellScheduleSlotId = request.BellScheduleSlotId,
                SubjectId = request.SubjectId,
                TeacherId = request.TeacherId,
                IsDeleted = false,
                CreatedByUserId = actorUserId
            };

            _context.WeeklyTimetableEntries.Add(entry);
            await _context.SaveChangesAsync(cancellationToken);

            return await GetEntryByIdAsync(entry.Id, cancellationToken);
        }

        //=======================
        public async Task<WeeklyTimetableEntryDto> CreateClassTimetableEntryAsync(ClassTimetableEntryUpsertDto request, string actorUserId, CancellationToken cancellationToken = default)
        {
            var academicClass = await _context.AcademicClasses.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == request.AcademicClassId && x.SchoolId == request.SchoolId && x.IsActive, cancellationToken);

            if (academicClass == null) throw new NotFoundException("Academic class not found.");

            var hasSections = await _context.Sections.AsNoTracking()
                .AnyAsync(x => x.AcademicClassId == request.AcademicClassId && x.SchoolId == request.SchoolId
                            && x.AcademicYearId == request.AcademicYearId && x.IsActive, cancellationToken);

            if (hasSections)
                throw new ValidationException("Class has sections. Please create timetable at section level instead.");

            var section = await _context.Sections
                .FirstOrDefaultAsync(x => x.AcademicClassId == request.AcademicClassId && x.SchoolId == request.SchoolId
                                       && x.AcademicYearId == request.AcademicYearId && x.IsDefault && x.IsActive, cancellationToken);

            if (section == null)
            {
                section = new Section
                {
                    Id = Guid.NewGuid().ToString(),
                    SchoolId = request.SchoolId,
                    AcademicYearId = request.AcademicYearId,
                    AcademicClassId = request.AcademicClassId,
                    Name = "Default",
                    IsDefault = true,
                    IsActive = true
                };
                _context.Sections.Add(section);
                await _context.SaveChangesAsync(cancellationToken);
            }

            var entryDto = new WeeklyTimetableEntryUpsertDto
            {
                SchoolId = request.SchoolId,
                AcademicYearId = request.AcademicYearId,
                AcademicClassId = request.AcademicClassId,
                SectionId = section.Id,
                Weekday = request.Weekday,
                BellScheduleSlotId = request.BellScheduleSlotId,
                SubjectId = request.SubjectId,
                TeacherId = request.TeacherId
            };

            return await CreateEntryAsync(entryDto, actorUserId, cancellationToken);
        }

        //=======================
        public async Task<WeeklyTimetableEntryDto> UpdateEntryAsync(string weeklyTimetableEntryId, WeeklyTimetableEntryUpsertDto request, string actorUserId, CancellationToken cancellationToken = default)
        {
            var entry = await _context.WeeklyTimetableEntries.FirstOrDefaultAsync(x => x.Id == weeklyTimetableEntryId && !x.IsDeleted, cancellationToken);
            if (entry == null) throw new NotFoundException("Timetable entry not found.");

            await ValidateEntryRequest(request, entry.Id, cancellationToken);

            entry.AcademicClassId = request.AcademicClassId;
            entry.SectionId = request.SectionId;
            entry.Weekday = request.Weekday;
            entry.BellScheduleSlotId = request.BellScheduleSlotId;
            entry.SubjectId = request.SubjectId;
            entry.TeacherId = request.TeacherId;
            entry.UpdatedByUserId = actorUserId;
            entry.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);

            return await GetEntryByIdAsync(entry.Id, cancellationToken);
        }

        //=======================
        public async Task DeleteEntryAsync(string weeklyTimetableEntryId, string actorUserId, CancellationToken cancellationToken = default)
        {
            var entry = await _context.WeeklyTimetableEntries.FirstOrDefaultAsync(x => x.Id == weeklyTimetableEntryId && !x.IsDeleted, cancellationToken);
            if (entry == null) throw new NotFoundException("Timetable entry not found.");

            entry.IsDeleted = true;
            entry.DeletedByUserId = actorUserId;
            entry.DeletedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
        }

        //=======================
        public async Task<List<WeeklyTimetableEntryDto>> BulkUpsertClassTimetableAsync(string schoolId, string academicYearId, string academicClassId, BulkTimetableAssignDto request, string actorUserId, CancellationToken cancellationToken = default)
        {
            var academicClass = await _context.AcademicClasses.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == academicClassId && x.SchoolId == schoolId && x.IsActive, cancellationToken);

            if (academicClass == null) throw new NotFoundException("Academic class not found.");

            var hasSections = await _context.Sections.AsNoTracking()
                .AnyAsync(x => x.AcademicClassId == academicClassId && x.SchoolId == schoolId
                            && x.AcademicYearId == academicYearId && x.IsActive, cancellationToken);

            if (hasSections)
                throw new ValidationException("Class has sections. Please use the section-level bulk-upsert endpoint instead.");

            var section = await _context.Sections
                .FirstOrDefaultAsync(x => x.AcademicClassId == academicClassId && x.SchoolId == schoolId
                                       && x.AcademicYearId == academicYearId && x.IsDefault && x.IsActive, cancellationToken);

            if (section == null)
            {
                section = new Section
                {
                    Id = Guid.NewGuid().ToString(),
                    SchoolId = schoolId,
                    AcademicYearId = academicYearId,
                    AcademicClassId = academicClassId,
                    Name = "Default",
                    IsDefault = true,
                    IsActive = true
                };
                _context.Sections.Add(section);
                await _context.SaveChangesAsync(cancellationToken);
            }

            request.AcademicClassId = academicClassId;
            return await BulkUpsertSectionTimetableAsync(schoolId, academicYearId, section.Id, request, actorUserId, cancellationToken);
        }

        //=======================
        public async Task<List<WeeklyTimetableEntryDto>> BulkUpsertSectionTimetableAsync(string schoolId, string academicYearId, string sectionId, BulkTimetableAssignDto request, string actorUserId, CancellationToken cancellationToken = default)
        {
            if (request.Weekdays == null || request.Weekdays.Count == 0)
                throw new ValidationException("At least one weekday is required.");

            if (string.IsNullOrWhiteSpace(request.BellScheduleSlotId))
                throw new ValidationException("Bell schedule slot id is required.");
            if (string.IsNullOrWhiteSpace(request.SubjectId))
                throw new ValidationException("Subject id is required.");
            if (string.IsNullOrWhiteSpace(request.TeacherId))
                throw new ValidationException("Teacher id is required.");

            var templateSlot = await _context.BellScheduleSlots.AsNoTracking()
                .Include(x => x.BellScheduleDay)
                .FirstOrDefaultAsync(x => x.Id == request.BellScheduleSlotId && !x.IsDeleted, cancellationToken);

            if (templateSlot == null || templateSlot.BellScheduleDay == null || templateSlot.BellScheduleDay.IsDeleted)
                throw new NotFoundException("Bell schedule slot not found.");

            if (templateSlot.BellScheduleDay.SchoolId != schoolId || templateSlot.BellScheduleDay.AcademicYearId != academicYearId)
                throw new ValidationException("Bell schedule slot does not belong to the specified school/year.");

            var slotOrder = templateSlot.SlotOrder;

            var targetDays = await _context.BellScheduleDays.AsNoTracking()
                .Where(d => d.SchoolId == schoolId && d.AcademicYearId == academicYearId
                         && request.Weekdays.Contains(d.Weekday) && d.IsWorkingDay && !d.IsDeleted)
                .Include(d => d.BellScheduleSlots.Where(s => s.SlotOrder == slotOrder && !s.IsDeleted))
                .ToListAsync(cancellationToken);

            var weekdaySlotMap = new Dictionary<Weekday, string>();
            foreach (var day in targetDays)
            {
                var slot = day.BellScheduleSlots.FirstOrDefault();
                if (slot != null)
                    weekdaySlotMap[day.Weekday] = slot.Id;
            }

            var missingWeekdays = request.Weekdays.Where(w => !weekdaySlotMap.ContainsKey(w)).ToList();
            if (missingWeekdays.Count != 0)
            {
                var missingNames = string.Join(", ", missingWeekdays.Select(w => w.ToString()));
                throw new ValidationException($"No bell schedule slot found for slot order {slotOrder} on: {missingNames}.");
            }

            var teacherConflict = await _context.WeeklyTimetableEntries.AsNoTracking()
                .AnyAsync(x => x.SchoolId == schoolId
                            && x.AcademicYearId == academicYearId
                            && x.TeacherId == request.TeacherId
                            && request.Weekdays.Contains(x.Weekday)
                            && weekdaySlotMap.Values.Contains(x.BellScheduleSlotId)
                            && x.SectionId != sectionId
                            && !x.IsDeleted, cancellationToken);

            if (teacherConflict)
                throw new ConflictException("Teacher is already assigned to another section for this slot on one or more of the selected weekdays.");

            foreach (var weekday in request.Weekdays)
            {
                var resolvedSlotId = weekdaySlotMap[weekday];

                var existing = await _context.WeeklyTimetableEntries
                    .FirstOrDefaultAsync(x => x.SchoolId == schoolId
                                           && x.AcademicYearId == academicYearId
                                           && x.SectionId == sectionId
                                           && x.Weekday == weekday
                                           && x.BellScheduleSlotId == resolvedSlotId
                                           && !x.IsDeleted, cancellationToken);

                if (existing != null)
                {
                    existing.SubjectId = request.SubjectId;
                    existing.TeacherId = request.TeacherId;
                    existing.UpdatedByUserId = actorUserId;
                    existing.UpdatedAt = DateAndTime.NP;
                }
                else
                {
                    _context.WeeklyTimetableEntries.Add(new WeeklyTimetableEntry
                    {
                        Id = Guid.NewGuid().ToString(),
                        SchoolId = schoolId,
                        AcademicYearId = academicYearId,
                        AcademicClassId = request.AcademicClassId,
                        SectionId = sectionId,
                        Weekday = weekday,
                        BellScheduleSlotId = resolvedSlotId,
                        SubjectId = request.SubjectId,
                        TeacherId = request.TeacherId,
                        IsDeleted = false,
                        CreatedByUserId = actorUserId
                    });
                }
            }

            await _context.SaveChangesAsync(cancellationToken);
            return await GetSectionTimetableAsync(schoolId, academicYearId, sectionId, cancellationToken);
        }

        //=======================
        public Task<bool> ValidateEntryOwnershipAsync(string schoolId, string weeklyTimetableEntryId, CancellationToken cancellationToken = default)
        {
            return _context.WeeklyTimetableEntries.AsNoTracking()
                .AnyAsync(x => x.Id == weeklyTimetableEntryId && x.SchoolId == schoolId && !x.IsDeleted, cancellationToken);
        }

        //=======================
        public async Task<MasterTimetableDto> GetMasterTimetableAsync(ApplicationUser user, string academicYearId, CancellationToken cancellationToken = default)
        {
            string schoolId;
            if (!user.IsSuperAdmin)
            {
                var schoolIds = await _authService.GetUserSchoolIdsAsync(user.Id, cancellationToken);
                schoolId = schoolIds.First();
            }
            else
            {
                var academicYear = await _context.AcademicYears.AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == academicYearId && !x.IsDeleted, cancellationToken);
                if (academicYear == null) throw new NotFoundException("Academic year not found.");
                schoolId = academicYear.SchoolId;
            }

            var academicYearInfo = await _context.AcademicYears.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == academicYearId && !x.IsDeleted, cancellationToken);
            if (academicYearInfo == null) throw new NotFoundException("Academic year not found.");

            var schoolInfo = await _context.Schools.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == schoolId && !x.IsDeleted, cancellationToken);

            var days = await _context.BellScheduleDays.AsNoTracking()
                .Where(x => x.SchoolId == schoolId && x.AcademicYearId == academicYearId && !x.IsDeleted && x.IsWorkingDay)
                .Include(x => x.BellScheduleSlots.Where(s => !s.IsDeleted))
                .OrderBy(x => x.Weekday)
                .ToListAsync(cancellationToken);

            var classes = await _context.AcademicClasses.AsNoTracking()
                .Where(x => x.SchoolId == schoolId && x.IsActive)
                .OrderBy(x => x.SortOrder)
                .ToListAsync(cancellationToken);

            var sections = await _context.Sections.AsNoTracking()
                .Where(x => x.SchoolId == schoolId && x.AcademicYearId == academicYearId && x.IsActive)
                .OrderByDescending(x => x.IsDefault)
                .ThenBy(x => x.Name)
                .ToListAsync(cancellationToken);

            var entryInfos = await _context.WeeklyTimetableEntries.AsNoTracking()
                .Where(x => x.SchoolId == schoolId && x.AcademicYearId == academicYearId && !x.IsDeleted)
                .Select(x => new EntryInfo
                {
                    SectionId = x.SectionId,
                    Weekday = x.Weekday,
                    BellScheduleSlotId = x.BellScheduleSlotId,
                    SubjectName = x.Subject != null ? x.Subject.Name : string.Empty,
                    TeacherName = x.Teacher != null && x.Teacher.ApplicationUser != null ? x.Teacher.ApplicationUser.FullName : string.Empty
                })
                .ToListAsync(cancellationToken);

            var slotGroups = days
                .SelectMany(d => d.BellScheduleSlots)
                .GroupBy(s => s.SlotOrder)
                .OrderBy(g => g.Key)
                .ToList();

            var classList = classes.Select(c =>
            {
                var classSections = sections.Where(s => s.AcademicClassId == c.Id).ToList();

                if (classSections.Count == 0)
                {
                    return new MasterTimetableClassDto
                    {
                        AcademicClassId = c.Id,
                        AcademicClassName = c.Name,
                        SortOrder = c.SortOrder,
                        Sections = new List<MasterTimetableSectionDto>
                        {
                            new MasterTimetableSectionDto
                            {
                                SectionId = string.Empty,
                                SectionName = string.Empty,
                                Label = c.Name,
                                Periods = BuildPeriods(string.Empty, days, slotGroups, entryInfos)
                            }
                        }
                    };
                }

                return new MasterTimetableClassDto
                {
                    AcademicClassId = c.Id,
                    AcademicClassName = c.Name,
                    SortOrder = c.SortOrder,
                    Sections = classSections.Select(s => new MasterTimetableSectionDto
                    {
                        SectionId = s.Id,
                        SectionName = s.Name,
                        Label = $"{c.Name} ({s.Name})",
                        Periods = BuildPeriods(s.Id, days, slotGroups, entryInfos)
                    }).ToList()
                };
            }).ToList();

            return new MasterTimetableDto
            {
                AcademicYearId = academicYearId,
                AcademicYearName = academicYearInfo.Name,
                SchoolId = schoolId,
                SchoolName = schoolInfo?.Name ?? string.Empty,
                Classes = classList
            };
        }

        private static List<MasterTimetablePeriodDto> BuildPeriods(string sectionId, List<BellScheduleDay> days, List<IGrouping<int, BellScheduleSlot>> slotGroups, List<EntryInfo> entries)
        {
            return slotGroups.Select(slotGroup =>
            {
                var representative = slotGroup.First();
                var isTeaching = representative.SlotType == BellScheduleSlotType.Teaching;
                var header = isTeaching
                    ? $"Period {representative.TeachingPeriodNumber ?? representative.SlotOrder}"
                    : representative.SlotType.ToString();

                if (!isTeaching)
                {
                    return new MasterTimetablePeriodDto
                    {
                        SlotOrder = representative.SlotOrder,
                        TeachingPeriodNumber = representative.TeachingPeriodNumber,
                        Header = header,
                        TimeLabel = $"{representative.StartTime:HH:mm}-{representative.EndTime:HH:mm}",
                        StartTime = representative.StartTime,
                        EndTime = representative.EndTime,
                        SlotType = representative.SlotType,
                        IsTeachingPeriod = false,
                        DisplayText = header
                    };
                }

                var sectionEntries = string.IsNullOrWhiteSpace(sectionId)
                    ? new List<(Weekday Weekday, string SubjectName, string TeacherName)>()
                    : days.Select(day =>
                        {
                            var daySlot = day.BellScheduleSlots.FirstOrDefault(s => s.SlotOrder == slotGroup.Key);
                            if (daySlot == null) return null as (Weekday Weekday, string SubjectName, string TeacherName)?;

                            var entry = entries.FirstOrDefault(e =>
                                e.SectionId == sectionId &&
                                e.Weekday == day.Weekday &&
                                e.BellScheduleSlotId == daySlot.Id);

                            if (entry == null) return null;

                            return (
                                Weekday: day.Weekday,
                                SubjectName: entry.SubjectName,
                                TeacherName: entry.TeacherName
                            );
                        })
                        .Where(w => w.HasValue)
                        .Select(w => w!.Value)
                        .ToList();

                var merged = MergeDayEntries(sectionEntries);

                return new MasterTimetablePeriodDto
                {
                    SlotOrder = representative.SlotOrder,
                    TeachingPeriodNumber = representative.TeachingPeriodNumber,
                    Header = header,
                    TimeLabel = $"{representative.StartTime:HH:mm}-{representative.EndTime:HH:mm}",
                    StartTime = representative.StartTime,
                    EndTime = representative.EndTime,
                    SlotType = representative.SlotType,
                    IsTeachingPeriod = true,
                    DisplayText = merged.Count == 0 ? "+" : string.Join(" | ", merged.Select(m => m.DisplayText)),
                    MergedEntries = merged
                };
            }).ToList();
        }

        private static string GetSlotHeader(BellScheduleSlot slot)
        {
            return slot.SlotType == BellScheduleSlotType.Teaching
                ? $"Period {slot.TeachingPeriodNumber ?? slot.SlotOrder}"
                : slot.SlotType.ToString();
        }

        private static string AbbreviateWeekday(Weekday weekday)
        {
            return weekday switch
            {
                Weekday.Sunday => "Sun",
                Weekday.Monday => "Mon",
                Weekday.Tuesday => "Tue",
                Weekday.Wednesday => "Wed",
                Weekday.Thursday => "Thu",
                Weekday.Friday => "Fri",
                Weekday.Saturday => "Sat",
                _ => weekday.ToString()
            };
        }

        private static List<MergedDayEntryDto> MergeDayEntries(List<(Weekday Weekday, string SubjectName, string TeacherName)> entries)
        {
            if (entries.Count == 0) return new();

            var groups = entries.GroupBy(e => (e.SubjectName, e.TeacherName));
            var result = new List<MergedDayEntryDto>();

            foreach (var group in groups)
            {
                var sorted = group.Select(e => e.Weekday).OrderBy(w => (int)w).ToList();

                var ranges = new List<List<Weekday>>();
                var current = new List<Weekday> { sorted[0] };

                for (int i = 1; i < sorted.Count; i++)
                {
                    if ((int)sorted[i] == (int)sorted[i - 1] + 1)
                    {
                        current.Add(sorted[i]);
                    }
                    else
                    {
                        ranges.Add(current);
                        current = new List<Weekday> { sorted[i] };
                    }
                }
                ranges.Add(current);

                foreach (var range in ranges)
                {
                    var label = range.Count == 1
                        ? AbbreviateWeekday(range[0])
                        : $"{AbbreviateWeekday(range[0])}-{AbbreviateWeekday(range[^1])}";

                    result.Add(new MergedDayEntryDto
                    {
                        DayRangeLabel = label,
                        SubjectName = group.Key.SubjectName,
                        TeacherName = group.Key.TeacherName,
                        DisplayText = $"{group.Key.TeacherName}, {group.Key.SubjectName}, ({label})"
                    });
                }
            }

            return result;
        }

        //=======================
        private async Task ValidateEntryRequest(WeeklyTimetableEntryUpsertDto request, string? excludeEntryId, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.SchoolId)) throw new ValidationException("School id is required.");
            if (string.IsNullOrWhiteSpace(request.AcademicYearId)) throw new ValidationException("Academic year id is required.");
            if (string.IsNullOrWhiteSpace(request.SectionId)) throw new ValidationException("Section id is required.");
            if (string.IsNullOrWhiteSpace(request.BellScheduleSlotId)) throw new ValidationException("Bell schedule slot id is required.");
            if (string.IsNullOrWhiteSpace(request.SubjectId)) throw new ValidationException("Subject id is required.");
            if (string.IsNullOrWhiteSpace(request.TeacherId)) throw new ValidationException("Teacher id is required.");

            var slot = await _context.BellScheduleSlots.AsNoTracking()
                .Include(x => x.BellScheduleDay)
                .FirstOrDefaultAsync(x => x.Id == request.BellScheduleSlotId && !x.IsDeleted, cancellationToken);

            if (slot == null || slot.BellScheduleDay == null || slot.BellScheduleDay.IsDeleted)
                throw new NotFoundException("Bell schedule slot not found.");

            if (slot.BellScheduleDay.SchoolId != request.SchoolId || slot.BellScheduleDay.AcademicYearId != request.AcademicYearId)
                throw new ValidationException("Bell schedule slot does not belong to the same school/year.");

            if (slot.BellScheduleDay.Weekday != request.Weekday)
                throw new ValidationException("Bell schedule slot weekday does not match timetable weekday.");

            var sectionConflict = await _context.WeeklyTimetableEntries.AsNoTracking()
                .AnyAsync(x => x.SchoolId == request.SchoolId
                            && x.AcademicYearId == request.AcademicYearId
                            && x.SectionId == request.SectionId
                            && x.Weekday == request.Weekday
                            && x.BellScheduleSlotId == request.BellScheduleSlotId
                            && !x.IsDeleted
                            && (excludeEntryId == null || x.Id != excludeEntryId), cancellationToken);

            if (sectionConflict)
                throw new ConflictException("Section already has a timetable entry for this day and slot.");

            var teacherConflict = await _context.WeeklyTimetableEntries.AsNoTracking()
                .AnyAsync(x => x.SchoolId == request.SchoolId
                            && x.AcademicYearId == request.AcademicYearId
                            && x.TeacherId == request.TeacherId
                            && x.Weekday == request.Weekday
                            && x.BellScheduleSlotId == request.BellScheduleSlotId
                            && !x.IsDeleted
                            && (excludeEntryId == null || x.Id != excludeEntryId), cancellationToken);

            if (teacherConflict)
                throw new ConflictException("Teacher already assigned for another class in this day and slot.");
        }

        //=======================
        private static WeeklyTimetableEntryDto MapDto(WeeklyTimetableEntry x)
        {
            return new WeeklyTimetableEntryDto
            {
                WeeklyTimetableEntryId = x.Id,
                SchoolId = x.SchoolId,
                AcademicYearId = x.AcademicYearId,
                AcademicClassId = x.AcademicClassId,
                SectionId = x.SectionId,
                Weekday = x.Weekday,
                BellScheduleSlotId = x.BellScheduleSlotId,
                SlotOrder = x.BellScheduleSlot?.SlotOrder ?? 0,
                StartTime = x.BellScheduleSlot?.StartTime ?? default,
                EndTime = x.BellScheduleSlot?.EndTime ?? default,
                SubjectId = x.SubjectId,
                SubjectName = x.Subject != null ? x.Subject.Name : string.Empty,
                TeacherId = x.TeacherId,
                TeacherName = x.Teacher != null && x.Teacher.ApplicationUser != null ? x.Teacher.ApplicationUser.FullName : string.Empty
            };
        }
    }

    internal class EntryInfo
    {
        public string SectionId { get; set; } = string.Empty;
        public Weekday Weekday { get; set; }
        public string BellScheduleSlotId { get; set; } = string.Empty;
        public string SubjectName { get; set; } = string.Empty;
        public string TeacherName { get; set; } = string.Empty;
    }
}
