using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.Attendance.Models.Dtos;
using SchoolManagement.Modules.v1.Attendance.Models.Entities;
using SchoolManagement.Modules.v1.Attendance.Models.Enums;
using SchoolManagement.Modules.v1.Leave.Models.Enums;
using SchoolManagement.Modules.v1.Students.Models.Enums;

namespace SchoolManagement.Modules.v1.Attendance.Services
{
    public class AttendanceReportService
    {
        private readonly ApplicationDbContext _context;

        public AttendanceReportService(ApplicationDbContext context)
        {
            _context = context;
        }

        //=======================
        public async Task<StudentAttendanceReportDto> GetStudentAttendanceReportAsync(string studentUserId, DateOnly fromDate, DateOnly toDate, CancellationToken cancellationToken = default)
        {
            var student = await GetStudentByUserIdAsync(studentUserId, cancellationToken);

            var records = await _context.StudentAttendanceRecords.AsNoTracking()
                .Where(x => x.Enrollment != null
                         && x.Enrollment.StudentId == student.Id
                         && x.AttendanceSession != null
                         && x.AttendanceSession.AttendanceDate >= fromDate
                         && x.AttendanceSession.AttendanceDate <= toDate)
                .Select(x => new StudentAttendanceReportItemDto
                {
                    AttendanceSessionId = x.AttendanceSessionId,
                    AttendanceDate = x.AttendanceSession!.AttendanceDate,
                    SubjectId = x.AttendanceSession.SubjectId,
                    Status = x.Status,
                    IsLeaveAdjusted = false
                })
                .ToListAsync(cancellationToken);

            var present = records.Count(x => x.Status == StudentAttendanceStatus.Present);
            var absent = records.Count(x => x.Status == StudentAttendanceStatus.Absent);
            var total = records.Count;
            var percent = total == 0 ? 0m : Math.Round((decimal)present * 100m / total, 2);

            return new StudentAttendanceReportDto
            {
                StudentId = student.Id,
                StudentName = student.ApplicationUser?.FullName ?? string.Empty,
                TotalSessions = total,
                PresentCount = present,
                AbsentCount = absent,
                AttendancePercentage = percent,
                Items = records
            };
        }

        //=======================
        public async Task<SectionAttendanceReportDto> GetSectionAttendanceReportAsync(string schoolId, string academicYearId, string sectionId, DateOnly fromDate, DateOnly toDate, CancellationToken cancellationToken = default)
        {
            var enrollments = await _context.Enrollment.AsNoTracking()
                .Where(x => x.SchoolId == schoolId && x.AcademicYearId == academicYearId && x.SectionId == sectionId && x.Status == EnrollmentStatus.Active)
                .Include(x => x.Student)
                .ThenInclude(s => s!.ApplicationUser)
                .ToListAsync(cancellationToken);

            var attendanceSessionsCount = await _context.AttendanceSessions.AsNoTracking()
                .CountAsync(x => x.SchoolId == schoolId && x.AcademicYearId == academicYearId && x.SectionId == sectionId && x.AttendanceDate >= fromDate && x.AttendanceDate <= toDate, cancellationToken);

            var studentSummaries = new List<SectionAttendanceStudentSummaryDto>();

            foreach (var enrollment in enrollments)
            {
                var records = await _context.StudentAttendanceRecords.AsNoTracking()
                    .Where(x => x.EnrollmentId == enrollment.Id
                             && x.AttendanceSession != null
                             && x.AttendanceSession.AttendanceDate >= fromDate
                             && x.AttendanceSession.AttendanceDate <= toDate)
                    .ToListAsync(cancellationToken);

                var present = records.Count(x => x.Status == StudentAttendanceStatus.Present);
                var absent = records.Count(x => x.Status == StudentAttendanceStatus.Absent);
                var total = records.Count;
                var percent = total == 0 ? 0m : Math.Round((decimal)present * 100m / total, 2);

                studentSummaries.Add(new SectionAttendanceStudentSummaryDto
                {
                    EnrollmentId = enrollment.Id,
                    StudentId = enrollment.StudentId,
                    StudentName = enrollment.Student?.ApplicationUser?.FullName ?? string.Empty,
                    TotalSessions = total,
                    PresentCount = present,
                    AbsentCount = absent,
                    AttendancePercentage = percent
                });
            }

            var sectionPercent = studentSummaries.Count == 0 ? 0m : Math.Round(studentSummaries.Average(x => x.AttendancePercentage), 2);

            return new SectionAttendanceReportDto
            {
                SchoolId = schoolId,
                AcademicYearId = academicYearId,
                SectionId = sectionId,
                TotalSessions = attendanceSessionsCount,
                SectionAttendancePercentage = sectionPercent,
                Students = studentSummaries
            };
        }

        //=======================
        public async Task<StudentSessionAttendanceDto> GetStudentAttendanceDetailAsync(string studentUserId, string attendanceSessionId, CancellationToken cancellationToken = default)
        {
            var student = await GetStudentByUserIdAsync(studentUserId, cancellationToken);

            var detail = await _context.StudentAttendanceRecords.AsNoTracking()
                .Where(x => x.AttendanceSessionId == attendanceSessionId && x.Enrollment != null && x.Enrollment.StudentId == student.Id)
                .Select(x => new StudentSessionAttendanceDto
                {
                    AttendanceSessionId = x.AttendanceSessionId,
                    EnrollmentId = x.EnrollmentId,
                    Status = x.Status,
                    MarkedAt = x.MarkedAt
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (detail == null) throw new NotFoundException("Attendance detail not found.");
            return detail;
        }

        //=======================
        public async Task<List<AttendanceSessionDto>> GetMissingAttendanceSessionsAsync(string schoolId, string academicYearId, DateOnly fromDate, DateOnly toDate, CancellationToken cancellationToken = default)
        {
            return await _context.AttendanceSessions.AsNoTracking()
                .Where(x => x.SchoolId == schoolId
                         && x.AcademicYearId == academicYearId
                         && x.AttendanceDate >= fromDate
                         && x.AttendanceDate <= toDate
                         && (x.Status == AttendanceSessionStatus.NotTaken || (x.Status == AttendanceSessionStatus.Open && x.StudentAttendanceRecords.Count == 0)))
                .OrderBy(x => x.AttendanceDate)
                .ThenBy(x => x.StartTime)
                .Select(x => new AttendanceSessionDto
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
                })
                .ToListAsync(cancellationToken);
        }

        //=======================
        public async Task<AttendanceSummaryDto> GetAttendanceSummaryByDateRangeAsync(string schoolId, DateOnly fromDate, DateOnly toDate, CancellationToken cancellationToken = default)
        {
            var sessions = await _context.AttendanceSessions.AsNoTracking()
                .Where(x => x.SchoolId == schoolId && x.AttendanceDate >= fromDate && x.AttendanceDate <= toDate)
                .ToListAsync(cancellationToken);

            var sessionIds = sessions.Select(x => x.Id).ToList();

            var records = await _context.StudentAttendanceRecords.AsNoTracking()
                .Where(x => sessionIds.Contains(x.AttendanceSessionId))
                .ToListAsync(cancellationToken);

            return new AttendanceSummaryDto
            {
                TotalSessions = sessions.Count,
                OpenSessions = sessions.Count(x => x.Status == AttendanceSessionStatus.Open),
                LockedSessions = sessions.Count(x => x.Status == AttendanceSessionStatus.Locked),
                NotTakenSessions = sessions.Count(x => x.Status == AttendanceSessionStatus.NotTaken),
                TotalStudentRecords = records.Count,
                PresentCount = records.Count(x => x.Status == StudentAttendanceStatus.Present),
                AbsentCount = records.Count(x => x.Status == StudentAttendanceStatus.Absent)
            };
        }

        //=======================
        public async Task<decimal> GetStudentAttendancePercentageAsync(string studentUserId, DateOnly fromDate, DateOnly toDate, CancellationToken cancellationToken = default)
        {
            var report = await GetStudentAttendanceReportAsync(studentUserId, fromDate, toDate, cancellationToken);
            return report.AttendancePercentage;
        }

        //=======================
        public async Task<decimal> GetSectionAttendancePercentageAsync(string schoolId, string academicYearId, string sectionId, DateOnly fromDate, DateOnly toDate, CancellationToken cancellationToken = default)
        {
            var report = await GetSectionAttendanceReportAsync(schoolId, academicYearId, sectionId, fromDate, toDate, cancellationToken);
            return report.SectionAttendancePercentage;
        }

        //=======================
        public async Task<StudentAttendanceReportDto> GetApprovedLeaveAdjustedAttendanceReportAsync(string studentUserId, DateOnly fromDate, DateOnly toDate, CancellationToken cancellationToken = default)
        {
            var report = await GetStudentAttendanceReportAsync(studentUserId, fromDate, toDate, cancellationToken);

            var student = await GetStudentByUserIdAsync(studentUserId, cancellationToken);

            var approvedLeaves = await _context.LeaveRequests.AsNoTracking()
                .Where(x => x.StudentId == student.Id
                         && x.ApplicantRoleType == LeaveApplicantRoleType.Student
                         && x.Status == LeaveRequestStatus.Approved
                         && x.FromDate <= toDate)
                .ToListAsync(cancellationToken);

            var leaveDates = new HashSet<DateOnly>();
            foreach (var leave in approvedLeaves)
            {
                for (int i = 0; i < leave.NumberOfDays; i++)
                {
                    var d = leave.FromDate.AddDays(i);
                    if (d >= fromDate && d <= toDate) leaveDates.Add(d);
                }
            }

            foreach (var item in report.Items)
            {
                if (item.Status == StudentAttendanceStatus.Absent && leaveDates.Contains(item.AttendanceDate))
                {
                    item.IsLeaveAdjusted = true;
                    item.Status = StudentAttendanceStatus.Present;
                }
            }

            report.PresentCount = report.Items.Count(x => x.Status == StudentAttendanceStatus.Present);
            report.AbsentCount = report.Items.Count(x => x.Status == StudentAttendanceStatus.Absent);
            report.TotalSessions = report.Items.Count;
            report.AttendancePercentage = report.TotalSessions == 0 ? 0m : Math.Round((decimal)report.PresentCount * 100m / report.TotalSessions, 2);

            return report;
        }

        //=======================
        public async Task<string> ExportStudentAttendanceReportAsync(string studentUserId, DateOnly fromDate, DateOnly toDate, CancellationToken cancellationToken = default)
        {
            var report = await GetStudentAttendanceReportAsync(studentUserId, fromDate, toDate, cancellationToken);

            var lines = new List<string>
            {
                "AttendanceSessionId,AttendanceDate,SubjectId,Status,IsLeaveAdjusted"
            };

            lines.AddRange(report.Items.Select(x =>
                $"{x.AttendanceSessionId},{x.AttendanceDate:yyyy-MM-dd},{x.SubjectId},{x.Status?.ToString() ?? "N/A"},{x.IsLeaveAdjusted}"));

            return string.Join(Environment.NewLine, lines);
        }

        //=======================
        public async Task<string> ExportSectionAttendanceReportAsync(string schoolId, string academicYearId, string sectionId, DateOnly fromDate, DateOnly toDate, CancellationToken cancellationToken = default)
        {
            var report = await GetSectionAttendanceReportAsync(schoolId, academicYearId, sectionId, fromDate, toDate, cancellationToken);

            var lines = new List<string>
            {
                "EnrollmentId,StudentId,StudentName,TotalSessions,PresentCount,AbsentCount,AttendancePercentage"
            };

            lines.AddRange(report.Students.Select(x =>
                $"{x.EnrollmentId},{x.StudentId},{EscapeCsv(x.StudentName)},{x.TotalSessions},{x.PresentCount},{x.AbsentCount},{x.AttendancePercentage}"));

            return string.Join(Environment.NewLine, lines);
        }

        //=======================
        private async Task<Modules.v1.Students.Models.Entities.Student> GetStudentByUserIdAsync(string studentUserId, CancellationToken cancellationToken)
        {
            var student = await _context.Students.AsNoTracking()
                .Include(x => x.ApplicationUser)
                .FirstOrDefaultAsync(x => x.ApplicationUserId == studentUserId && x.IsActive && !x.IsDeleted, cancellationToken);

            if (student == null) throw new ForbiddenException("Student profile not found.");
            return student;
        }

        //=======================
        private static string EscapeCsv(string input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;
            if (input.Contains(',') || input.Contains('"'))
            {
                return $"\"{input.Replace("\"", "\"\"")}\"";
            }
            return input;
        }
    }
}
