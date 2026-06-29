using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.Attendance.Models.Dtos;
using SchoolManagement.Modules.v1.Attendance.Models.Entities;
using SchoolManagement.Modules.v1.Academic.Models.Enums;
using SchoolManagement.Modules.v1.Attendance.Models.Enums;
using SchoolManagement.Modules.v1.Students.Models.Enums;
using SchoolManagement.Modules.v1.Timetable.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagement.Modules.v1.Attendance.Services
{
    public class AttendanceService
    {
        private readonly ApplicationDbContext _context;

        public AttendanceService(ApplicationDbContext context)
        {
            _context = context;
        }

        //=======================
        public async Task<List<AttendanceSessionDto>> GetTeacherAttendanceSessionsAsync(string teacherUserId, DateOnly? fromDate = null, DateOnly? toDate = null, CancellationToken cancellationToken = default)
        {
            var teacher = await GetTeacherByUserIdAsync(teacherUserId, cancellationToken);

            var query = _context.AttendanceSessions.AsNoTracking()
                .Where(x => x.TeacherId == teacher.Id);

            if (fromDate.HasValue) query = query.Where(x => x.AttendanceDate >= fromDate.Value);
            if (toDate.HasValue) query = query.Where(x => x.AttendanceDate <= toDate.Value);

            return await query
                .OrderByDescending(x => x.AttendanceDate)
                .ThenBy(x => x.StartTime)
                .Select(x => MapSessionDto(x))
                .ToListAsync(cancellationToken);
        }

        //=======================
        public async Task<AttendanceSessionDto> GetTeacherAttendanceSessionByIdAsync(string teacherUserId, string attendanceSessionId, CancellationToken cancellationToken = default)
        {
            var canAccess = await ValidateSessionAccessAsync(teacherUserId, attendanceSessionId, cancellationToken);
            if (!canAccess) throw new ForbiddenException("You do not have access to this attendance session.");

            var session = await _context.AttendanceSessions.AsNoTracking().FirstOrDefaultAsync(x => x.Id == attendanceSessionId, cancellationToken);
            if (session == null) throw new NotFoundException("Attendance session not found.");

            return MapSessionDto(session);
        }

        //=======================
        public async Task<AttendanceSessionDto> MarkAttendanceAsync(string actorUserId, string attendanceSessionId, MarkAttendanceRequestDto request, CancellationToken cancellationToken = default)
        {
            if (!await CanUserMarkAttendanceAsync(actorUserId, attendanceSessionId, cancellationToken))
                throw new ForbiddenException("Attendance cannot be marked for this session.");

            ValidateMarkRequest(request);

            var session = await _context.AttendanceSessions.FirstOrDefaultAsync(x => x.Id == attendanceSessionId, cancellationToken);
            if (session == null) throw new NotFoundException("Attendance session not found.");

            await UpsertAttendanceRecordsAsync(actorUserId, session, request.Records, cancellationToken);

            session.SubmittedByTeacherId = actorUserId;
            session.SubmittedAt = DateAndTime.NP;
            if (session.Status == AttendanceSessionStatus.NotTaken) session.Status = AttendanceSessionStatus.Open;

            await _context.SaveChangesAsync(cancellationToken);
            return MapSessionDto(session);
        }

        //=======================
        public async Task<AttendanceSessionDto> UpdateAttendanceAsync(string actorUserId, string attendanceSessionId, MarkAttendanceRequestDto request, CancellationToken cancellationToken = default)
        {
            if (!await ValidateSessionAccessAsync(actorUserId, attendanceSessionId, cancellationToken))
                throw new ForbiddenException("You do not have access to update this session.");

            var session = await _context.AttendanceSessions.FirstOrDefaultAsync(x => x.Id == attendanceSessionId, cancellationToken);
            if (session == null) throw new NotFoundException("Attendance session not found.");
            if (session.Status == AttendanceSessionStatus.Locked) throw new ConflictException("Locked session cannot be updated.");

            ValidateMarkRequest(request);
            await UpsertAttendanceRecordsAsync(actorUserId, session, request.Records, cancellationToken);

            session.SubmittedByTeacherId = actorUserId;
            session.SubmittedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
            return MapSessionDto(session);
        }

        //=======================
        public async Task<List<AttendanceSessionStudentDto>> GetAttendanceSessionStudentsAsync(string actorUserId, string attendanceSessionId, CancellationToken cancellationToken = default)
        {
            var canAccess = await ValidateSessionAccessAsync(actorUserId, attendanceSessionId, cancellationToken);
            if (!canAccess) throw new ForbiddenException("You do not have access to this attendance session.");

            var session = await _context.AttendanceSessions.AsNoTracking().FirstOrDefaultAsync(x => x.Id == attendanceSessionId, cancellationToken);
            if (session == null) throw new NotFoundException("Attendance session not found.");

            var records = await _context.StudentAttendanceRecords.AsNoTracking()
                .Where(x => x.AttendanceSessionId == attendanceSessionId)
                .ToListAsync(cancellationToken);

            var enrollmentQuery = _context.Enrollment.AsNoTracking()
                .Where(x => x.SchoolId == session.SchoolId
                         && x.AcademicYearId == session.AcademicYearId
                         && x.Status == EnrollmentStatus.Active);

            if (session.SectionId != null)
            {
                var isDefaultSection = await _context.Sections.AsNoTracking()
                    .AnyAsync(x => x.Id == session.SectionId && x.IsDefault, cancellationToken);

                enrollmentQuery = isDefaultSection
                    ? enrollmentQuery.Where(x => x.AcademicClassId == session.AcademicClassId)
                    : enrollmentQuery.Where(x => x.SectionId == session.SectionId);
            }
            else
            {
                enrollmentQuery = enrollmentQuery.Where(x => x.AcademicClassId == session.AcademicClassId);
            }

            var enrollments = await enrollmentQuery
                .Include(x => x.Student)
                .ThenInclude(s => s!.ApplicationUser)
                .OrderBy(x => x.RollNumber)
                .ToListAsync(cancellationToken);

            return enrollments.Select(e =>
            {
                var rec = records.FirstOrDefault(r => r.EnrollmentId == e.Id);
                return new AttendanceSessionStudentDto
                {
                    StudentAttendanceRecordId = rec?.Id,
                    AttendanceSessionId = session.Id,
                    AttendanceSessionStatus = session.Status,
                    EnrollmentId = e.Id,
                    StudentId = e.StudentId,
                    StudentName = e.Student?.ApplicationUser?.FullName ?? string.Empty,
                    RollNumber = e.RollNumber,
                    ProfilePictureId = e.Student?.ApplicationUser?.ProfilePhotoFileId,
                    Status = rec?.Status,
                    CreatedAt = rec?.CreatedAt,
                    UpdatedAt = rec?.UpdatedAt,
                    UpdatedByUserId = rec?.UpdatedByUserId ?? rec?.MarkedByUserId,
                    MarkedAt = rec?.MarkedAt
                };
            }).ToList();
        }

        //=======================
        public async Task<AttendanceSessionDto> CreateOrGetAttendanceSessionAsync(string teacherUserId, string weeklyTimetableEntryId, DateOnly attendanceDate, CancellationToken cancellationToken = default)
        {
            var teacher = await GetTeacherByUserIdAsync(teacherUserId, cancellationToken);

            var timetable = await _context.WeeklyTimetableEntries.AsNoTracking()
                .Include(x => x.BellScheduleSlot)
                .FirstOrDefaultAsync(x => x.Id == weeklyTimetableEntryId && !x.IsDeleted, cancellationToken);

            if (timetable == null) throw new NotFoundException("Timetable entry not found.");
            if (timetable.TeacherId != teacher.Id) throw new ForbiddenException("Teacher cannot create session for this timetable entry.");

            var weekday = ConvertToWeekday(attendanceDate.DayOfWeek);
            if (timetable.Weekday != weekday) throw new ValidationException("Attendance date does not match timetable weekday.");

            var existing = await _context.AttendanceSessions
                .FirstOrDefaultAsync(x => x.WeeklyTimetableEntryId == weeklyTimetableEntryId && x.AttendanceDate == attendanceDate, cancellationToken);

            if (existing != null) return MapSessionDto(existing);

            if (timetable.BellScheduleSlot == null) throw new NotFoundException("Bell schedule slot not found.");

            var session = new AttendanceSession
            {
                Id = Guid.NewGuid().ToString(),
                SchoolId = timetable.SchoolId,
                AcademicYearId = timetable.AcademicYearId,
                AttendanceDate = attendanceDate,
                AcademicClassId = timetable.AcademicClassId,
                SectionId = timetable.SectionId,
                SubjectId = timetable.SubjectId,
                TeacherId = timetable.TeacherId,
                WeeklyTimetableEntryId = timetable.Id,
                BellScheduleSlotId = timetable.BellScheduleSlotId,
                TeachingPeriodNumber = timetable.BellScheduleSlot.TeachingPeriodNumber ?? 0,
                StartTime = timetable.BellScheduleSlot.StartTime,
                EndTime = timetable.BellScheduleSlot.EndTime,
                Status = AttendanceSessionStatus.Open,
                CreatedByUserId = teacherUserId
            };

            _context.AttendanceSessions.Add(session);
            await _context.SaveChangesAsync(cancellationToken);

            return MapSessionDto(session);
        }

        //=======================
        public async Task<List<ClassPeriodDto>> EnsureTodaySessionsAsync(string schoolId, string academicYearId, string classId, string? sectionId, DateOnly date, string actorUserId, CancellationToken cancellationToken = default)
        {
            var today = DateOnly.FromDateTime(DateAndTime.NP);

            if (date > today)
                throw new ValidationException("You cannot take future attendance.");

            var weekday = ConvertToWeekday(date.DayOfWeek);

            var isHoliday = await _context.Holidays.AsNoTracking()
                .AnyAsync(x => x.SchoolId == schoolId
                            && x.AcademicYearId == academicYearId
                            && x.IsActive
                            && x.StartDate <= date
                            && x.EndDate >= date, cancellationToken);
            if (isHoliday)
                throw new ValidationException("Cannot create attendance sessions for a holiday.");

            var scheduleDay = await _context.BellScheduleDays.AsNoTracking()
                .FirstOrDefaultAsync(x => x.SchoolId == schoolId
                                       && x.AcademicYearId == academicYearId
                                       && x.Weekday == weekday, cancellationToken);
            if (scheduleDay == null || !scheduleDay.IsWorkingDay)
                throw new ValidationException("Cannot create attendance sessions for a non-working day.");

            if (string.IsNullOrWhiteSpace(sectionId))
            {
                var defaultSection = await _context.Sections.AsNoTracking()
                    .FirstOrDefaultAsync(x => x.AcademicClassId == classId
                                           && x.SchoolId == schoolId
                                           && x.AcademicYearId == academicYearId
                                           && x.IsDefault
                                           && x.IsActive, cancellationToken);
                if (defaultSection == null)
                    throw new NotFoundException("No section found for this class.");
                sectionId = defaultSection.Id;
            }

            var existingSessionIds = await _context.AttendanceSessions.AsNoTracking()
                .Where(x => x.SchoolId == schoolId
                         && x.AcademicYearId == academicYearId
                         && x.SectionId == sectionId
                         && x.AttendanceDate == date)
                .Select(x => x.WeeklyTimetableEntryId)
                .ToListAsync(cancellationToken);

            var existingSet = existingSessionIds.ToHashSet();

            var entries = await _context.WeeklyTimetableEntries.AsNoTracking()
                .Include(x => x.BellScheduleSlot)
                .Include(x => x.Subject)
                .Include(x => x.Teacher)
                    .ThenInclude(t => t!.ApplicationUser)
                .Where(x => x.SchoolId == schoolId
                         && x.AcademicYearId == academicYearId
                         && x.SectionId == sectionId
                         && x.Weekday == weekday
                         && !x.IsDeleted)
                .OrderBy(x => x.BellScheduleSlot!.StartTime)
                .ToListAsync(cancellationToken);

            var sessionsToAdd = new List<AttendanceSession>();
            foreach (var entry in entries)
            {
                if (existingSet.Contains(entry.Id)) continue;
                if (entry.BellScheduleSlot == null) continue;
                if (date < today) continue;

                sessionsToAdd.Add(new AttendanceSession
                {
                    Id = Guid.NewGuid().ToString(),
                    SchoolId = schoolId,
                    AcademicYearId = academicYearId,
                    AttendanceDate = date,
                    AcademicClassId = classId,
                    SectionId = sectionId,
                    SubjectId = entry.SubjectId,
                    TeacherId = entry.TeacherId,
                    WeeklyTimetableEntryId = entry.Id,
                    BellScheduleSlotId = entry.BellScheduleSlotId,
                    TeachingPeriodNumber = entry.BellScheduleSlot.TeachingPeriodNumber ?? 0,
                    StartTime = entry.BellScheduleSlot.StartTime,
                    EndTime = entry.BellScheduleSlot.EndTime,
                    Status = AttendanceSessionStatus.Open,
                    CreatedByUserId = actorUserId
                });
            }

            if (sessionsToAdd.Count > 0)
            {
                _context.AttendanceSessions.AddRange(sessionsToAdd);
                await _context.SaveChangesAsync(cancellationToken);
            }

            var allSessions = await _context.AttendanceSessions.AsNoTracking()
                .Where(x => x.SchoolId == schoolId
                         && x.AcademicYearId == academicYearId
                         && x.SectionId == sectionId
                         && x.AttendanceDate == date)
                .ToListAsync(cancellationToken);

            var sessionLookup = allSessions.ToLookup(x => x.WeeklyTimetableEntryId);

            return entries.Select(e => new ClassPeriodDto
            {
                WeeklyTimetableEntryId = e.Id,
                PeriodNumber = e.BellScheduleSlot?.TeachingPeriodNumber ?? 0,
                StartTime = e.BellScheduleSlot?.StartTime ?? default,
                EndTime = e.BellScheduleSlot?.EndTime ?? default,
                SubjectName = e.Subject?.Name ?? string.Empty,
                TeacherName = e.Teacher?.ApplicationUser?.FullName ?? string.Empty,
                AttendanceSessionId = sessionLookup.Contains(e.Id) ? sessionLookup[e.Id].First().Id : null,
                SessionStatus = sessionLookup.Contains(e.Id) ? sessionLookup[e.Id].First().Status : null
            }).ToList();
        }

        //=======================
        public async Task<AttendanceSessionDto?> GetOrCreateCurrentPeriodSessionAsync(string teacherUserId, string schoolId, CancellationToken cancellationToken = default)
        {
            var teacher = await _context.Teachers.AsNoTracking()
                .FirstOrDefaultAsync(x => x.ApplicationUserId == teacherUserId && x.IsActive && !x.IsDeleted, cancellationToken);
            if (teacher == null) throw new ForbiddenException("Teacher profile not found.");

            var today = DateOnly.FromDateTime(DateAndTime.NP);
            var nowTime = TimeOnly.FromDateTime(DateAndTime.NP);
            var weekday = ConvertToWeekday(today.DayOfWeek);

            var academicYear = await _context.AcademicYears.AsNoTracking()
                .Where(x => x.SchoolId == schoolId && !x.IsDeleted && x.Status == AcademicYearStatus.Published && x.StartDate <= today && x.EndDate >= today)
                .OrderByDescending(x => x.StartDate)
                .FirstOrDefaultAsync(cancellationToken);

            if (academicYear == null) return null;

            var slot = await _context.BellScheduleSlots.AsNoTracking()
                .Where(x => x.SlotType == BellScheduleSlotType.Teaching && x.StartTime <= nowTime && x.EndTime > nowTime)
                .FirstOrDefaultAsync(cancellationToken);

            if (slot == null) throw new ValidationException("No active teaching period matches the current time.");

            var timetableEntry = await _context.WeeklyTimetableEntries.AsNoTracking()
                .Include(x => x.BellScheduleSlot)
                .FirstOrDefaultAsync(x =>
                    x.SchoolId == schoolId &&
                    x.AcademicYearId == academicYear.Id &&
                    x.TeacherId == teacher.Id &&
                    x.BellScheduleSlotId == slot.Id &&
                    x.Weekday == weekday &&
                    !x.IsDeleted, cancellationToken);

            if (timetableEntry == null)
                throw new ValidationException("You have no class scheduled for this period.");

            var existing = await _context.AttendanceSessions
                .FirstOrDefaultAsync(x => x.WeeklyTimetableEntryId == timetableEntry.Id && x.AttendanceDate == today, cancellationToken);

            if (existing != null) return MapSessionDto(existing);

            if (timetableEntry.BellScheduleSlot == null)
                throw new NotFoundException("Bell schedule slot not found.");

            var session = new AttendanceSession
            {
                Id = Guid.NewGuid().ToString(),
                SchoolId = schoolId,
                AcademicYearId = academicYear.Id,
                AttendanceDate = today,
                AcademicClassId = timetableEntry.AcademicClassId,
                SectionId = timetableEntry.SectionId,
                SubjectId = timetableEntry.SubjectId,
                TeacherId = timetableEntry.TeacherId,
                WeeklyTimetableEntryId = timetableEntry.Id,
                BellScheduleSlotId = timetableEntry.BellScheduleSlotId,
                TeachingPeriodNumber = timetableEntry.BellScheduleSlot.TeachingPeriodNumber ?? 0,
                StartTime = timetableEntry.BellScheduleSlot.StartTime,
                EndTime = timetableEntry.BellScheduleSlot.EndTime,
                Status = AttendanceSessionStatus.Open,
                CreatedByUserId = teacherUserId
            };

            _context.AttendanceSessions.Add(session);
            await _context.SaveChangesAsync(cancellationToken);

            return MapSessionDto(session);
        }

        //=======================
        public async Task<List<AttendanceSessionDto>> GetTodaySessionsAsync(string schoolId, string academicClassId, string? sectionId, CancellationToken cancellationToken = default)
        {
            var today = DateOnly.FromDateTime(DateAndTime.NP);

            var query = _context.AttendanceSessions.AsNoTracking()
                .Where(x => x.SchoolId == schoolId && x.AttendanceDate == today && x.AcademicClassId == academicClassId);

            if (!string.IsNullOrWhiteSpace(sectionId))
                query = query.Where(x => x.SectionId == sectionId);

            return await query
                .OrderBy(x => x.StartTime)
                .Select(x => MapSessionDto(x))
                .ToListAsync(cancellationToken);
        }

        //=======================
        public async Task<List<TeacherTodayTimetableItemDto>> GetTeacherTodayTimetableAsync(string teacherUserId, string schoolId, CancellationToken cancellationToken = default)
        {
            var teacher = await _context.Teachers.AsNoTracking()
                .FirstOrDefaultAsync(x => x.ApplicationUserId == teacherUserId && x.IsActive && !x.IsDeleted, cancellationToken);
            if (teacher == null) return new List<TeacherTodayTimetableItemDto>();

            var today = DateOnly.FromDateTime(DateAndTime.NP);
            var weekday = ConvertToWeekday(today.DayOfWeek);

            var academicYear = await _context.AcademicYears.AsNoTracking()
                .Where(x => x.SchoolId == schoolId && !x.IsDeleted && x.Status == AcademicYearStatus.Published && x.StartDate <= today && x.EndDate >= today)
                .OrderByDescending(x => x.StartDate)
                .FirstOrDefaultAsync(cancellationToken);

            if (academicYear == null) return new List<TeacherTodayTimetableItemDto>();

            var todaySessions = await _context.AttendanceSessions.AsNoTracking()
                .Where(x => x.SchoolId == schoolId && x.AcademicYearId == academicYear.Id && x.AttendanceDate == today)
                .ToListAsync(cancellationToken);

            var sessionLookup = todaySessions.ToLookup(x => x.WeeklyTimetableEntryId);

            return await _context.WeeklyTimetableEntries.AsNoTracking()
                .Include(x => x.BellScheduleSlot)
                .Include(x => x.AcademicClass)
                .Include(x => x.Section)
                .Include(x => x.Subject)
                .Where(x => x.SchoolId == schoolId && x.AcademicYearId == academicYear.Id && !x.IsDeleted && x.Weekday == weekday && x.TeacherId == teacher.Id)
                .OrderBy(x => x.BellScheduleSlot!.StartTime)
                .Select(x => new TeacherTodayTimetableItemDto
                {
                    WeeklyTimetableEntryId = x.Id,
                    AttendanceSessionId = sessionLookup.Contains(x.Id) ? sessionLookup[x.Id].First().Id : null,
                    AcademicClassId = x.AcademicClassId ?? string.Empty,
                    SectionId = x.SectionId,
                    ClassName = x.AcademicClass != null ? x.AcademicClass.Name : string.Empty,
                    SectionName = x.Section != null ? x.Section.Name : null,
                    SubjectName = x.Subject != null ? x.Subject.Name : string.Empty,
                    TeachingPeriodNumber = x.BellScheduleSlot != null ? x.BellScheduleSlot.TeachingPeriodNumber ?? 0 : 0,
                    StartTime = x.BellScheduleSlot != null ? x.BellScheduleSlot.StartTime : default,
                    EndTime = x.BellScheduleSlot != null ? x.BellScheduleSlot.EndTime : default,
                    SessionStatus = sessionLookup.Contains(x.Id) ? sessionLookup[x.Id].First().Status : (AttendanceSessionStatus?)null
                })
                .ToListAsync(cancellationToken);
        }

        //=======================
        public async Task<int> LockExpiredAttendanceSessionsAsync(CancellationToken cancellationToken = default)
        {
            var now = DateAndTime.NP;
            var today = DateOnly.FromDateTime(now);
            var nowTime = TimeOnly.FromDateTime(now);

            var sessions = await _context.AttendanceSessions
                .Where(x => x.Status == AttendanceSessionStatus.Open &&
                            (x.AttendanceDate < today || (x.AttendanceDate == today && x.EndTime < nowTime)))
                .ToListAsync(cancellationToken);

            foreach (var session in sessions)
            {
                session.Status = AttendanceSessionStatus.Locked;
                session.LockedAt = now;
            }

            await _context.SaveChangesAsync(cancellationToken);
            return sessions.Count;
        }

        //=======================
        public async Task<int> MarkUntakenSessionsAsNotTakenAsync(CancellationToken cancellationToken = default)
        {
            var now = DateAndTime.NP;
            var today = DateOnly.FromDateTime(now);

            var sessions = await _context.AttendanceSessions
                .Where(x => x.Status == AttendanceSessionStatus.Open && x.AttendanceDate < today)
                .ToListAsync(cancellationToken);

            foreach (var session in sessions)
            {
                var hasRecords = await _context.StudentAttendanceRecords.AsNoTracking()
                    .AnyAsync(x => x.AttendanceSessionId == session.Id, cancellationToken);

                if (!hasRecords)
                {
                    session.Status = AttendanceSessionStatus.NotTaken;
                    session.LockedAt = now;
                }
            }

            await _context.SaveChangesAsync(cancellationToken);
            return sessions.Count(x => x.Status == AttendanceSessionStatus.NotTaken);
        }

        //=======================
        public async Task<int> LockExpiredClassSessionsAsync(string schoolId, string academicYearId, string classId, string? sectionId, CancellationToken cancellationToken = default)
        {
            var now = DateAndTime.NP;
            var today = DateOnly.FromDateTime(now);
            var nowTime = TimeOnly.FromDateTime(now);

            var query = _context.AttendanceSessions
                .Where(x => x.SchoolId == schoolId
                         && x.AcademicYearId == academicYearId
                         && x.AcademicClassId == classId
                         && x.Status == AttendanceSessionStatus.Open
                         && (x.AttendanceDate < today || (x.AttendanceDate == today && x.EndTime < nowTime)));

            if (!string.IsNullOrWhiteSpace(sectionId))
                query = query.Where(x => x.SectionId == sectionId);

            var sessions = await query.ToListAsync(cancellationToken);

            foreach (var session in sessions)
            {
                session.Status = AttendanceSessionStatus.Locked;
                session.LockedAt = now;
            }

            await _context.SaveChangesAsync(cancellationToken);
            return sessions.Count;
        }

        //=======================
        public async Task LockSingleSessionAsync(string attendanceSessionId, CancellationToken cancellationToken = default)
        {
            var now = DateAndTime.NP;
            var session = await _context.AttendanceSessions
                .FirstOrDefaultAsync(x => x.Id == attendanceSessionId && x.Status == AttendanceSessionStatus.Open, cancellationToken);
            if (session == null) throw new NotFoundException("Open attendance session not found.");

            session.Status = AttendanceSessionStatus.Locked;
            session.LockedAt = now;
            await _context.SaveChangesAsync(cancellationToken);
        }

        //=======================
        public async Task<int> MarkUntakenClassSessionsAsync(string schoolId, string academicYearId, string classId, string? sectionId, CancellationToken cancellationToken = default)
        {
            var now = DateAndTime.NP;
            var today = DateOnly.FromDateTime(now);

            var query = _context.AttendanceSessions
                .Where(x => x.SchoolId == schoolId
                         && x.AcademicYearId == academicYearId
                         && x.AcademicClassId == classId
                         && x.Status == AttendanceSessionStatus.Open
                         && x.AttendanceDate < today);

            if (!string.IsNullOrWhiteSpace(sectionId))
                query = query.Where(x => x.SectionId == sectionId);

            var sessions = await query.ToListAsync(cancellationToken);

            foreach (var session in sessions)
            {
                var hasRecords = await _context.StudentAttendanceRecords.AsNoTracking()
                    .AnyAsync(x => x.AttendanceSessionId == session.Id, cancellationToken);

                if (!hasRecords)
                {
                    session.Status = AttendanceSessionStatus.NotTaken;
                    session.LockedAt = now;
                }
            }

            await _context.SaveChangesAsync(cancellationToken);
            return sessions.Count(x => x.Status == AttendanceSessionStatus.NotTaken);
        }

        //=======================
        public async Task MarkSingleSessionAsNotTakenAsync(string attendanceSessionId, CancellationToken cancellationToken = default)
        {
            var now = DateAndTime.NP;
            var session = await _context.AttendanceSessions
                .FirstOrDefaultAsync(x => x.Id == attendanceSessionId && x.Status == AttendanceSessionStatus.Open, cancellationToken);
            if (session == null) throw new NotFoundException("Open attendance session not found.");

            var hasRecords = await _context.StudentAttendanceRecords.AsNoTracking()
                .AnyAsync(x => x.AttendanceSessionId == attendanceSessionId, cancellationToken);

            if (hasRecords) throw new ConflictException("Session has attendance records and cannot be marked as NotTaken.");

            session.Status = AttendanceSessionStatus.NotTaken;
            session.LockedAt = now;
            await _context.SaveChangesAsync(cancellationToken);
        }

        //=======================
        public async Task<bool> CanUserMarkAttendanceAsync(string actorUserId, string attendanceSessionId, CancellationToken cancellationToken = default)
        {
            var canAccess = await ValidateSessionAccessAsync(actorUserId, attendanceSessionId, cancellationToken);
            if (!canAccess) return false;

            var session = await _context.AttendanceSessions.AsNoTracking().FirstOrDefaultAsync(x => x.Id == attendanceSessionId, cancellationToken);
            if (session == null) return false;
            if (session.Status == AttendanceSessionStatus.Locked) return false;

            return true;
        }

        //=======================
        public async Task<bool> ValidateSessionAccessAsync(string actorUserId, string attendanceSessionId, CancellationToken cancellationToken = default)
        {
            var session = await _context.AttendanceSessions.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == attendanceSessionId, cancellationToken);
            if (session == null) return false;

            var isTeacher = await _context.Teachers.AsNoTracking()
                .AnyAsync(x => x.ApplicationUserId == actorUserId && x.Id == session.TeacherId && x.IsActive && !x.IsDeleted, cancellationToken);
            if (isTeacher) return true;

            var isSchoolAdmin = await _context.SchoolAdmins.AsNoTracking()
                .AnyAsync(x => x.ApplicationUserId == actorUserId && x.SchoolId == session.SchoolId, cancellationToken);
            if (isSchoolAdmin) return true;

            return false;
        }

        //=======================
        public Task<bool> ValidateAttendanceSessionOwnershipAsync(string schoolId, string attendanceSessionId, CancellationToken cancellationToken = default)
        {
            return _context.AttendanceSessions.AsNoTracking()
                .AnyAsync(x => x.Id == attendanceSessionId && x.SchoolId == schoolId, cancellationToken);
        }

        //=======================
        public async Task<StudentSessionAttendanceDto?> GetStudentAttendanceForSessionAsync(string studentUserId, string attendanceSessionId, CancellationToken cancellationToken = default)
        {
            var student = await _context.Students.AsNoTracking()
                .FirstOrDefaultAsync(x => x.ApplicationUserId == studentUserId && x.IsActive && !x.IsDeleted, cancellationToken);
            if (student == null) throw new ForbiddenException("Student profile not found.");

            var record = await _context.StudentAttendanceRecords.AsNoTracking()
                .Where(x => x.AttendanceSessionId == attendanceSessionId && x.Enrollment != null && x.Enrollment.StudentId == student.Id)
                .Select(x => new StudentSessionAttendanceDto
                {
                    AttendanceSessionId = x.AttendanceSessionId,
                    EnrollmentId = x.EnrollmentId,
                    Status = x.Status,
                    MarkedAt = x.MarkedAt
                })
                .FirstOrDefaultAsync(cancellationToken);

            return record;
        }

        //=======================
        public async Task<List<ClassPeriodDto>> GetClassPeriodsWithSessionStatusAsync(string schoolId, string academicYearId, string classId, string? sectionId, DateOnly date, CancellationToken cancellationToken = default)
        {
            var weekday = ConvertToWeekday(date.DayOfWeek);

            if (string.IsNullOrWhiteSpace(sectionId))
            {
                var defaultSection = await _context.Sections.AsNoTracking()
                    .FirstOrDefaultAsync(x => x.AcademicClassId == classId
                                           && x.SchoolId == schoolId
                                           && x.AcademicYearId == academicYearId
                                           && x.IsDefault
                                           && x.IsActive, cancellationToken);
                if (defaultSection == null)
                    return new List<ClassPeriodDto>();
                sectionId = defaultSection.Id;
            }

            var entries = await _context.WeeklyTimetableEntries.AsNoTracking()
                .Include(x => x.BellScheduleSlot)
                .Include(x => x.Subject)
                .Include(x => x.Teacher)
                    .ThenInclude(t => t!.ApplicationUser)
                .Where(x => x.SchoolId == schoolId
                         && x.AcademicYearId == academicYearId
                         && x.SectionId == sectionId
                         && x.Weekday == weekday
                         && !x.IsDeleted)
                .OrderBy(x => x.BellScheduleSlot!.StartTime)
                .ToListAsync(cancellationToken);

            var sessions = await _context.AttendanceSessions.AsNoTracking()
                .Where(x => x.SchoolId == schoolId
                         && x.AcademicYearId == academicYearId
                         && x.SectionId == sectionId
                         && x.AttendanceDate == date)
                .ToListAsync(cancellationToken);

            var sessionLookup = sessions.ToLookup(x => x.WeeklyTimetableEntryId);

            return entries.Select(e => new ClassPeriodDto
            {
                WeeklyTimetableEntryId = e.Id,
                PeriodNumber = e.BellScheduleSlot?.TeachingPeriodNumber ?? 0,
                StartTime = e.BellScheduleSlot?.StartTime ?? default,
                EndTime = e.BellScheduleSlot?.EndTime ?? default,
                SubjectName = e.Subject?.Name ?? string.Empty,
                TeacherName = e.Teacher?.ApplicationUser?.FullName ?? string.Empty,
                AttendanceSessionId = sessionLookup.Contains(e.Id) ? sessionLookup[e.Id].First().Id : null,
                SessionStatus = sessionLookup.Contains(e.Id) ? sessionLookup[e.Id].First().Status : null
            }).ToList();
        }

        //=======================
        public async Task<AdminSessionStudentsResponseDto> GetOrCreateSessionWithStudentsAsync(string actorUserId, string schoolId, string academicYearId, string classId, string? sectionId, string weeklyTimetableEntryId, DateOnly date, CancellationToken cancellationToken = default)
        {
            var entry = await _context.WeeklyTimetableEntries.AsNoTracking()
                .Include(x => x.BellScheduleSlot)
                .FirstOrDefaultAsync(x => x.Id == weeklyTimetableEntryId && !x.IsDeleted, cancellationToken);

            if (entry == null)
                throw new NotFoundException("Timetable entry not found.");

            var weekday = ConvertToWeekday(date.DayOfWeek);
            if (entry.Weekday != weekday)
                throw new ValidationException("Date does not match the timetable entry's weekday.");

            var session = await _context.AttendanceSessions
                .FirstOrDefaultAsync(x => x.WeeklyTimetableEntryId == weeklyTimetableEntryId && x.AttendanceDate == date, cancellationToken);

            if (session == null)
            {
                if (entry.BellScheduleSlot == null)
                    throw new NotFoundException("Bell schedule slot not found.");

                session = new AttendanceSession
                {
                    Id = Guid.NewGuid().ToString(),
                    SchoolId = schoolId,
                    AcademicYearId = academicYearId,
                    AttendanceDate = date,
                    AcademicClassId = classId,
                    SectionId = entry.SectionId,
                    SubjectId = entry.SubjectId,
                    TeacherId = entry.TeacherId,
                    WeeklyTimetableEntryId = entry.Id,
                    BellScheduleSlotId = entry.BellScheduleSlotId,
                    TeachingPeriodNumber = entry.BellScheduleSlot.TeachingPeriodNumber ?? 0,
                    StartTime = entry.BellScheduleSlot.StartTime,
                    EndTime = entry.BellScheduleSlot.EndTime,
                    Status = AttendanceSessionStatus.Open,
                    CreatedByUserId = actorUserId
                };

                _context.AttendanceSessions.Add(session);
                await _context.SaveChangesAsync(cancellationToken);
            }

            var resolvedSectionId = session.SectionId ?? entry.SectionId;

            var records = await _context.StudentAttendanceRecords.AsNoTracking()
                .Where(x => x.AttendanceSessionId == session.Id)
                .ToListAsync(cancellationToken);

            var enrollmentQuery = _context.Enrollment.AsNoTracking()
                .Where(x => x.SchoolId == schoolId
                         && x.AcademicYearId == academicYearId
                         && x.Status == EnrollmentStatus.Active);

            if (resolvedSectionId != null)
            {
                var isDefaultSection = await _context.Sections.AsNoTracking()
                    .AnyAsync(x => x.Id == resolvedSectionId && x.IsDefault, cancellationToken);

                enrollmentQuery = isDefaultSection
                    ? enrollmentQuery.Where(x => x.AcademicClassId == classId)
                    : enrollmentQuery.Where(x => x.SectionId == resolvedSectionId);
            }
            else
            {
                enrollmentQuery = enrollmentQuery.Where(x => x.AcademicClassId == classId);
            }

            var enrollments = await enrollmentQuery
                .Include(x => x.Student)
                    .ThenInclude(s => s!.ApplicationUser)
                .OrderBy(x => x.RollNumber)
                .ToListAsync(cancellationToken);

            return new AdminSessionStudentsResponseDto
            {
                Session = MapSessionDto(session),
                Students = enrollments.Select(e =>
                {
                    var rec = records.FirstOrDefault(r => r.EnrollmentId == e.Id);
                    return new AttendanceSessionStudentDto
                    {
                        StudentAttendanceRecordId = rec?.Id,
                        AttendanceSessionId = session.Id,
                        AttendanceSessionStatus = session.Status,
                        EnrollmentId = e.Id,
                        StudentId = e.StudentId,
                        StudentName = e.Student?.ApplicationUser?.FullName ?? string.Empty,
                        RollNumber = e.RollNumber,
                        ProfilePictureId = e.Student?.ApplicationUser?.ProfilePhotoFileId,
                        Status = rec?.Status,
                        CreatedAt = rec?.CreatedAt,
                        UpdatedAt = rec?.UpdatedAt,
                        UpdatedByUserId = rec?.UpdatedByUserId ?? rec?.MarkedByUserId,
                        MarkedAt = rec?.MarkedAt
                    };
                }).ToList()
            };
        }

        //=======================
        public async Task<int> AdminUpsertAttendanceAsync(List<AdminAttendanceUpsertRecordDto> records, string actorUserId, CancellationToken cancellationToken = default)
        {
            if (records == null || records.Count == 0)
                throw new ValidationException("At least one attendance record is required.");

            var upsertedCount = 0;

            foreach (var record in records)
            {
                var session = await _context.AttendanceSessions
                    .FirstOrDefaultAsync(x => x.Id == record.AttendanceSessionId, cancellationToken);
                if (session == null)
                    throw new NotFoundException($"Attendance session not found: {record.AttendanceSessionId}");
                if (session.Status == AttendanceSessionStatus.Locked)
                    throw new ConflictException($"Session {record.AttendanceSessionId} is locked and cannot be updated.");

                var allowedEnrollment = await _context.Enrollment.AsNoTracking()
                    .AnyAsync(x => x.Id == record.EnrollmentId
                                && x.SchoolId == session.SchoolId
                                && x.AcademicYearId == session.AcademicYearId
                                && x.Status == EnrollmentStatus.Active, cancellationToken);
                if (!allowedEnrollment)
                    throw new ValidationException($"Enrollment {record.EnrollmentId} does not belong to this session.");

                var entity = await _context.StudentAttendanceRecords
                    .FirstOrDefaultAsync(x => x.AttendanceSessionId == record.AttendanceSessionId
                                           && x.EnrollmentId == record.EnrollmentId, cancellationToken);

                if (entity == null)
                {
                    entity = new StudentAttendanceRecord
                    {
                        Id = Guid.NewGuid().ToString(),
                        AttendanceSessionId = record.AttendanceSessionId,
                        EnrollmentId = record.EnrollmentId,
                        Status = record.Status,
                        MarkedByUserId = actorUserId,
                        MarkedAt = DateAndTime.NP,
                        CreatedByUserId = actorUserId
                    };
                    _context.StudentAttendanceRecords.Add(entity);
                }
                else
                {
                    entity.Status = record.Status;
                    entity.MarkedByUserId = actorUserId;
                    entity.MarkedAt = DateAndTime.NP;
                    entity.UpdatedByUserId = actorUserId;
                    entity.UpdatedAt = DateAndTime.NP;
                }

                if (session.Status == AttendanceSessionStatus.NotTaken)
                {
                    session.Status = AttendanceSessionStatus.Open;
                    session.SubmittedByTeacherId = actorUserId;
                    session.SubmittedAt = DateAndTime.NP;
                }

                upsertedCount++;
            }

            await _context.SaveChangesAsync(cancellationToken);
            return upsertedCount;
        }

        //=======================
        private async Task<Modules.v1.Teachers.Models.Entities.Teacher> GetTeacherByUserIdAsync(string teacherUserId, CancellationToken cancellationToken)
        {
            var teacher = await _context.Teachers.AsNoTracking()
                .FirstOrDefaultAsync(x => x.ApplicationUserId == teacherUserId && x.IsActive && !x.IsDeleted, cancellationToken);

            if (teacher == null) throw new ForbiddenException("Teacher profile not found.");
            return teacher;
        }

        //=======================
        private async Task UpsertAttendanceRecordsAsync(string markedByUserId, AttendanceSession session, List<StudentAttendanceMarkDto> records, CancellationToken cancellationToken)
        {
            var allowedEnrollmentIds = await _context.Enrollment.AsNoTracking()
                .Where(x => x.SchoolId == session.SchoolId
                         && x.AcademicYearId == session.AcademicYearId
                         && x.SectionId == session.SectionId
                         && x.Status == EnrollmentStatus.Active)
                .Select(x => x.Id)
                .ToListAsync(cancellationToken);

            var allowedSet = allowedEnrollmentIds.ToHashSet();

            foreach (var record in records)
            {
                if (!allowedSet.Contains(record.EnrollmentId))
                    throw new ValidationException("One or more enrollment ids do not belong to this session.");

                var entity = await _context.StudentAttendanceRecords
                    .FirstOrDefaultAsync(x => x.AttendanceSessionId == session.Id && x.EnrollmentId == record.EnrollmentId, cancellationToken);

                if (entity == null)
                {
                    entity = new StudentAttendanceRecord
                    {
                        Id = Guid.NewGuid().ToString(),
                        AttendanceSessionId = session.Id,
                        EnrollmentId = record.EnrollmentId,
                        Status = record.Status,
                        MarkedByUserId = markedByUserId,
                        MarkedAt = DateAndTime.NP,
                        CreatedByUserId = markedByUserId
                    };

                    _context.StudentAttendanceRecords.Add(entity);
                }
                else
                {
                    entity.Status = record.Status;
                    entity.MarkedByUserId = markedByUserId;
                    entity.MarkedAt = DateAndTime.NP;
                    entity.UpdatedByUserId = markedByUserId;
                    entity.UpdatedAt = DateAndTime.NP;
                }
            }
        }

        //=======================
        private static Weekday ConvertToWeekday(DayOfWeek day)
        {
            return day switch
            {
                DayOfWeek.Sunday => Weekday.Sunday,
                DayOfWeek.Monday => Weekday.Monday,
                DayOfWeek.Tuesday => Weekday.Tuesday,
                DayOfWeek.Wednesday => Weekday.Wednesday,
                DayOfWeek.Thursday => Weekday.Thursday,
                DayOfWeek.Friday => Weekday.Friday,
                DayOfWeek.Saturday => Weekday.Saturday,
                _ => Weekday.Sunday
            };
        }

        //=======================
        private static AttendanceSessionDto MapSessionDto(AttendanceSession x)
        {
            return new AttendanceSessionDto
            {
                AttendanceSessionId = x.Id,
                SchoolId = x.SchoolId,
                AcademicYearId = x.AcademicYearId,
                AttendanceDate = x.AttendanceDate,
                SectionId = x.SectionId,
                SubjectId = x.SubjectId,
                TeacherId = x.TeacherId,
                WeeklyTimetableEntryId = x.WeeklyTimetableEntryId,
                BellScheduleSlotId = x.BellScheduleSlotId,
                TeachingPeriodNumber = x.TeachingPeriodNumber,
                StartTime = x.StartTime,
                EndTime = x.EndTime,
                Status = x.Status,
                SubmittedByTeacherId = x.SubmittedByTeacherId,
                SubmittedAt = x.SubmittedAt,
                LockedAt = x.LockedAt
            };
        }

        //=======================
        private static void ValidateMarkRequest(MarkAttendanceRequestDto request)
        {
            if (request.Records == null || request.Records.Count == 0)
                throw new ValidationException("At least one attendance record is required.");
        }
    }
}
