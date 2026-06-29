using SchoolManagement.Modules.v1.Exams.Models.Enums;

namespace SchoolManagement.Modules.v1.Exams.Models.Dtos;

public class StudentMarkUpsertDto
{
    public string ExamPaperId { get; set; } = string.Empty;
    public string EnrollmentId { get; set; } = string.Empty;
    public decimal? TheoryMarks { get; set; }
    public decimal? ManualPracticalMarks { get; set; }
    public decimal? AssignmentPracticalMarks { get; set; }
}

public class StudentExamMarkDto
{
    public string StudentExamMarkId { get; set; } = string.Empty;
    public string ExamPaperId { get; set; } = string.Empty;
    public string EnrollmentId { get; set; } = string.Empty;
    public ExamMarkEntryStatus MarkEntryStatus { get; set; }
    public decimal? TheoryMarks { get; set; }
    public decimal? ManualPracticalMarks { get; set; }
    public decimal? AssignmentPracticalMarks { get; set; }
    public decimal? TotalObtainedMarks { get; set; }
}
