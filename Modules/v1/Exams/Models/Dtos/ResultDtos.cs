namespace SchoolManagement.Modules.v1.Exams.Models.Dtos;

public class StudentSubjectResultDto
{
    public string ExamPaperId { get; set; } = string.Empty;
    public string SubjectId { get; set; } = string.Empty;
    public decimal? TotalObtainedMarks { get; set; }
    public decimal PassMarks { get; set; }
    public bool IsPassed { get; set; }
}

public class StudentExamResultDto
{
    public string StudentId { get; set; } = string.Empty;
    public string EnrollmentId { get; set; } = string.Empty;
    public string ExamSectionId { get; set; } = string.Empty;
    public decimal TotalObtainedMarks { get; set; }
    public decimal TotalMaxMarks { get; set; }
    public decimal Percentage { get; set; }
    public List<StudentSubjectResultDto> Subjects { get; set; } = [];
}
