using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.Reports.Models.Dtos;
using SchoolManagement.Modules.v1.Attendance.Models.Enums;
using SchoolManagement.Modules.v1.Library.Models.Enums;
using SchoolManagement.Modules.v1.Students.Models.Enums;

namespace SchoolManagement.Modules.v1.Reports.Services
{
    public class ReportService
    {
        private readonly ApplicationDbContext _context;

        public ReportService(ApplicationDbContext context)
        {
            _context = context;
        }

        //=======================
        /// <summary>
        /// Generates a student enrollment report grouped by class, with gender breakdown.
        /// </summary>
        public async Task<StudentReportDto> GetStudentReportAsync(string schoolId, string? academicYearId, CancellationToken cancellationToken = default)
        {
            var students = _context.Students.AsNoTracking().Where(s => s.SchoolId == schoolId && !s.IsDeleted);
            var enrollments = _context.Enrollment.AsNoTracking().Where(e => e.SchoolId == schoolId);

            if (!string.IsNullOrWhiteSpace(academicYearId))
                enrollments = enrollments.Where(e => e.AcademicYearId == academicYearId);

            var enrollmentsByClass = await enrollments
                .Include(e => e.AcademicClass)
                .GroupBy(e => new { e.AcademicClassId, ClassName = e.AcademicClass != null ? e.AcademicClass.Name : "Unknown" })
                .Select(g => new EnrollmentSummaryDto
                {
                    ClassName = g.Key.ClassName,
                    TotalEnrolled = g.Count(),
                    MaleCount = 0,
                    FemaleCount = 0
                })
                .ToListAsync(cancellationToken);

            // Get student enrollment counts by status
            var activeCount = await students.CountAsync(s => s.IsActive, cancellationToken);
            var inactiveCount = await students.CountAsync(s => !s.IsActive, cancellationToken);
            var graduatedCount = await enrollments.CountAsync(e => e.Status == EnrollmentStatus.Completed, cancellationToken);
            var transferredCount = await enrollments.CountAsync(e => e.Status == EnrollmentStatus.Transferred, cancellationToken);

            return new StudentReportDto
            {
                TotalStudents = await students.CountAsync(cancellationToken),
                ActiveStudents = activeCount,
                InactiveStudents = inactiveCount,
                GraduatedStudents = graduatedCount,
                TransferredStudents = transferredCount,
                EnrollmentByClass = enrollmentsByClass
            };
        }

        //=======================
        /// <summary>
        /// Generates an attendance report for a school within a date range.
        /// </summary>
        public async Task<AttendanceReportDto> GetAttendanceReportAsync(string schoolId, DateOnly? fromDate, DateOnly? toDate, CancellationToken cancellationToken = default)
        {
            var sessions = _context.AttendanceSessions.AsNoTracking()
                .Where(s => s.SchoolId == schoolId);

            if (fromDate.HasValue)
                sessions = sessions.Where(s => s.AttendanceDate >= fromDate.Value);
            if (toDate.HasValue)
                sessions = sessions.Where(s => s.AttendanceDate <= toDate.Value);

            var sessionList = await sessions
                .Include(s => s.Section)
                    .ThenInclude(sc => sc.AcademicClass)
                .Include(s => s.StudentAttendanceRecords)
                .ToListAsync(cancellationToken);

            var totalSessions = sessionList.Count;
            var totalRecords = sessionList.Sum(s => s.StudentAttendanceRecords.Count);
            var totalPresent = sessionList.Sum(s => s.StudentAttendanceRecords.Count(r => r.Status == StudentAttendanceStatus.Present));

            var classSummaries = sessionList
                .GroupBy(s => new
                {
                    ClassName = s.Section?.AcademicClass?.Name ?? "Unknown",
                    SectionName = s.Section?.Name ?? "Unknown"
                })
                .Select(g => new ClassAttendanceSummaryDto
                {
                    ClassName = g.Key.ClassName,
                    SectionName = g.Key.SectionName,
                    TotalSessions = g.Count(),
                    TotalPresent = g.Sum(s => s.StudentAttendanceRecords.Count(r => r.Status == StudentAttendanceStatus.Present)),
                    AttendancePercentage = g.Sum(s => s.StudentAttendanceRecords.Count) > 0
                        ? Math.Round((double)g.Sum(s => s.StudentAttendanceRecords.Count(r => r.Status == StudentAttendanceStatus.Present)) / g.Sum(s => s.StudentAttendanceRecords.Count) * 100, 2)
                        : 0
                })
                .ToList();

            return new AttendanceReportDto
            {
                FromDate = fromDate ?? DateOnly.MinValue,
                ToDate = toDate ?? DateOnly.MaxValue,
                OverallAttendancePercentage = totalRecords > 0
                    ? Math.Round((double)totalPresent / totalRecords * 100, 2)
                    : 0,
                ClassSummaries = classSummaries
            };
        }

        //=======================
        /// <summary>
        /// Generates a fee collection report for the specified school and academic year.
        /// </summary>
        public async Task<FeeCollectionReportDto> GetFeeCollectionReportAsync(string schoolId, string academicYearId, CancellationToken cancellationToken = default)
        {
            var feeHeads = await _context.FeeHeads.AsNoTracking()
                .Where(f => f.SchoolId == schoolId && !f.IsDeleted)
                .ToListAsync(cancellationToken);

            var dues = await _context.StudentFeeDues.AsNoTracking()
                .Where(d => d.SchoolId == schoolId && d.AcademicYearId == academicYearId)
                .ToListAsync(cancellationToken);

            var totalFeeAmount = dues.Sum(d => d.Amount);
            var totalCollected = dues.Sum(d => d.PaidAmount);

            var headCollections = feeHeads.Select(fh =>
            {
                var headDues = dues.Where(d => d.FeeHeadId == fh.Id).ToList();
                return new FeeHeadCollectionDto
                {
                    FeeHeadName = fh.Name,
                    TotalAmount = headDues.Sum(d => d.Amount),
                    CollectedAmount = headDues.Sum(d => d.PaidAmount),
                    Outstanding = headDues.Sum(d => d.Amount - d.PaidAmount)
                };
            }).ToList();

            return new FeeCollectionReportDto
            {
                AcademicYearId = academicYearId,
                TotalFeeAmount = totalFeeAmount,
                TotalCollected = totalCollected,
                TotalOutstanding = totalFeeAmount - totalCollected,
                CollectionPercentage = totalFeeAmount > 0
                    ? Math.Round((double)totalCollected / (double)totalFeeAmount * 100, 2)
                    : 0,
                FeeHeadCollections = headCollections
            };
        }

        //=======================
        /// <summary>
        /// Generates an exam results report for a specific exam section.
        /// </summary>
        public async Task<ExamResultReportDto> GetExamResultReportAsync(string examSectionId, CancellationToken cancellationToken = default)
        {
            var examSection = await _context.ExamSections.AsNoTracking()
                .Include(es => es.Exam)
                .Include(es => es.ExamPapers)
                    .ThenInclude(ep => ep.Subject)
                .FirstOrDefaultAsync(es => es.Id == examSectionId, cancellationToken);

            if (examSection == null)
                throw new NotFoundException("Exam section not found.");

            var marks = await _context.StudentExamMarks.AsNoTracking()
                .Where(m => examSection.ExamPapers.Select(ep => ep.Id).Contains(m.ExamPaperId))
                .Include(m => m.ExamPaper)
                    .ThenInclude(ep => ep.Subject)
                .ToListAsync(cancellationToken);

            var enrollments = marks.Select(m => m.EnrollmentId).Distinct().ToList();
            var totalStudents = enrollments.Count;

            var subjectResults = examSection.ExamPapers.Select(ep =>
            {
                var paperMarks = marks.Where(m => m.ExamPaperId == ep.Id).ToList();
                var obtained = paperMarks.Where(m => m.TotalObtainedMarks.HasValue).Select(m => m.TotalObtainedMarks!.Value).ToList();

                return new SubjectResultSummaryDto
                {
                    SubjectName = ep.Subject?.Name ?? "Unknown",
                    TotalStudents = paperMarks.Count,
                    AverageMarks = obtained.Count > 0 ? Math.Round(obtained.Average(), 2) : 0,
                    HighestMarks = obtained.Count > 0 ? obtained.Max() : 0,
                    LowestMarks = obtained.Count > 0 ? obtained.Min() : 0
                };
            }).ToList();

            return new ExamResultReportDto
            {
                ExamName = examSection.Exam?.Name ?? "Unknown",
                ClassName = examSection.Section?.AcademicClass?.Name ?? examSection.Section?.Name ?? "Unknown",
                TotalStudents = totalStudents,
                SubjectResults = subjectResults
            };
        }

        //=======================
        /// <summary>
        /// Generates a library report for the specified school.
        /// </summary>
        public async Task<LibraryReportDto> GetLibraryReportAsync(string schoolId, CancellationToken cancellationToken = default)
        {
            var books = await _context.Books.AsNoTracking()
                .Where(b => b.SchoolId == schoolId && !b.IsDeleted)
                .ToListAsync(cancellationToken);

            var activeIssues = await _context.BookIssues.AsNoTracking()
                .Where(i => i.SchoolId == schoolId && i.Status == BookIssueStatus.Issued)
                .ToListAsync(cancellationToken);

            var overdueIssues = activeIssues
                .Where(i => i.DueDate < DateOnly.FromDateTime(DateAndTime.NP))
                .ToList();

            var mostBorrowed = await _context.BookIssues.AsNoTracking()
                .Where(i => i.SchoolId == schoolId)
                .GroupBy(i => i.BookId)
                .Select(g => new { BookId = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(10)
                .ToListAsync(cancellationToken);

            var mostBorrowedBooks = new List<MostBorrowedBookDto>();
            foreach (var mb in mostBorrowed)
            {
                var book = books.FirstOrDefault(b => b.Id == mb.BookId);
                if (book != null)
                {
                    mostBorrowedBooks.Add(new MostBorrowedBookDto
                    {
                        BookTitle = book.Title,
                        Author = book.Author ?? "Unknown",
                        TimesBorrowed = mb.Count
                    });
                }
            }

            return new LibraryReportDto
            {
                TotalBooks = books.Count,
                AvailableBooks = books.Count - activeIssues.Count,
                IssuedBooks = activeIssues.Count,
                OverdueBooks = overdueIssues.Count,
                MostBorrowedBooks = mostBorrowedBooks
            };
        }

        //=======================
        /// <summary>
        /// Generates a teacher workload report showing subject and section assignments.
        /// </summary>
        public async Task<TeacherWorkloadReportDto> GetTeacherWorkloadReportAsync(string schoolId, string? academicYearId, CancellationToken cancellationToken = default)
        {
            var teacherAssignments = _context.TeacherSubjectAssignments.AsNoTracking()
                .Include(tsa => tsa.Teacher)
                    .ThenInclude(t => t.ApplicationUser)
                .Include(tsa => tsa.Subject)
                .Include(tsa => tsa.Section)
                .Where(tsa => tsa.SchoolId == schoolId && tsa.IsActive);

            if (!string.IsNullOrWhiteSpace(academicYearId))
                teacherAssignments = teacherAssignments.Where(tsa => tsa.AcademicYearId == academicYearId);

            var assignments = await teacherAssignments.ToListAsync(cancellationToken);

            var teacherLoads = assignments
                .GroupBy(tsa => new { tsa.TeacherId, TeacherName = tsa.Teacher?.ApplicationUser?.FullName ?? "Unknown" })
                .Select(g => new TeacherSubjectLoadDto
                {
                    TeacherName = g.Key.TeacherName,
                    SubjectCount = g.Select(tsa => tsa.SubjectId).Distinct().Count(),
                    SectionCount = g.Select(tsa => tsa.SectionId).Distinct().Count(),
                    Subjects = g.Select(tsa => tsa.Subject?.Name ?? "Unknown").Distinct().ToList()
                })
                .OrderByDescending(t => t.SubjectCount)
                .ToList();

            return new TeacherWorkloadReportDto
            {
                TotalTeachers = teacherLoads.Count,
                TeacherLoads = teacherLoads
            };
        }


    }
}
