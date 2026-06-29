using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Exams.Models.Enums;
using SchoolManagement.Modules.v1.Students.Models.Entities;

namespace SchoolManagement.Modules.v1.Exams.Models.Entities
{
    public class StudentExamMark : AuditableEntity
    {
        public string ExamPaperId { get; set; } = string.Empty;
        public string EnrollmentId { get; set; } = string.Empty;
        public ExamMarkEntryStatus MarkEntryStatus { get; set; } = ExamMarkEntryStatus.Pending;
        public decimal? TheoryMarks { get; set; }
        public decimal? ManualPracticalMarks { get; set; }
        public decimal? AssignmentPracticalMarks { get; set; }
        public decimal? TotalObtainedMarks { get; set; }

        public ExamPaper? ExamPaper { get; set; }
        public Enrollment? Enrollment { get; set; }
    }
}
