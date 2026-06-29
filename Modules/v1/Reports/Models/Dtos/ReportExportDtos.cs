using SchoolManagement.Modules.v1.Reports.Models.Enums;

namespace SchoolManagement.Modules.v1.Reports.Models.Dtos
{
    public class ReportExportDtos
    {
    }

    public class StudentReportDto
    {
        public int TotalStudents { get; set; }
        public int ActiveStudents { get; set; }
        public int InactiveStudents { get; set; }
        public int GraduatedStudents { get; set; }
        public int TransferredStudents { get; set; }
        public List<EnrollmentSummaryDto> EnrollmentByClass { get; set; } = new();
    }

    public class EnrollmentSummaryDto
    {
        public string ClassName { get; set; } = string.Empty;
        public int TotalEnrolled { get; set; }
        public int MaleCount { get; set; }
        public int FemaleCount { get; set; }
    }

    public class AttendanceReportDto
    {
        public DateOnly FromDate { get; set; }
        public DateOnly ToDate { get; set; }
        public double OverallAttendancePercentage { get; set; }
        public List<ClassAttendanceSummaryDto> ClassSummaries { get; set; } = new();
    }

    public class ClassAttendanceSummaryDto
    {
        public string ClassName { get; set; } = string.Empty;
        public string SectionName { get; set; } = string.Empty;
        public int TotalSessions { get; set; }
        public int TotalPresent { get; set; }
        public double AttendancePercentage { get; set; }
    }

    public class FeeCollectionReportDto
    {
        public string AcademicYearId { get; set; } = string.Empty;
        public decimal TotalFeeAmount { get; set; }
        public decimal TotalCollected { get; set; }
        public decimal TotalOutstanding { get; set; }
        public double CollectionPercentage { get; set; }
        public List<FeeHeadCollectionDto> FeeHeadCollections { get; set; } = new();
    }

    public class FeeHeadCollectionDto
    {
        public string FeeHeadName { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public decimal CollectedAmount { get; set; }
        public decimal Outstanding { get; set; }
    }

    public class ExamResultReportDto
    {
        public string ExamName { get; set; } = string.Empty;
        public string ClassName { get; set; } = string.Empty;
        public int TotalStudents { get; set; }
        public int PassedStudents { get; set; }
        public int FailedStudents { get; set; }
        public double PassPercentage { get; set; }
        public List<SubjectResultSummaryDto> SubjectResults { get; set; } = new();
    }

    public class SubjectResultSummaryDto
    {
        public string SubjectName { get; set; } = string.Empty;
        public int TotalStudents { get; set; }
        public decimal AverageMarks { get; set; }
        public decimal HighestMarks { get; set; }
        public decimal LowestMarks { get; set; }
    }

    public class LibraryReportDto
    {
        public int TotalBooks { get; set; }
        public int AvailableBooks { get; set; }
        public int IssuedBooks { get; set; }
        public int OverdueBooks { get; set; }
        public List<MostBorrowedBookDto> MostBorrowedBooks { get; set; } = new();
    }

    public class MostBorrowedBookDto
    {
        public string BookTitle { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public int TimesBorrowed { get; set; }
    }

    public class TeacherWorkloadReportDto
    {
        public int TotalTeachers { get; set; }
        public List<TeacherSubjectLoadDto> TeacherLoads { get; set; } = new();
    }

    public class TeacherSubjectLoadDto
    {
        public string TeacherName { get; set; } = string.Empty;
        public int SubjectCount { get; set; }
        public int SectionCount { get; set; }
        public List<string> Subjects { get; set; } = new();
    }

    public class ReportQueryDto
    {
        public string SchoolId { get; set; } = string.Empty;
        public string? AcademicYearId { get; set; }
        public string? ClassId { get; set; }
        public string? SectionId { get; set; }
        public string? ExamId { get; set; }
        public string? ExamSectionId { get; set; }
        public ExportFormat ExportFormat { get; set; } = ExportFormat.Pdf;
    }
}
