using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Academic.Models.Entities;
using SchoolManagement.Modules.v1.Exams.Models.Enums;
using SchoolManagement.Modules.v1.Identity.Models.Entities;

namespace SchoolManagement.Modules.v1.Exams.Models.Entities
{
    public class ExamPaper : SoftDeletableEntity
    {
        public string ExamSectionId { get; set; } = string.Empty;
        public string SubjectId { get; set; } = string.Empty;
        public decimal MaxMarks { get; set; }
        public decimal PassMarks { get; set; }
        public bool HasPractical { get; set; }
        public decimal? PracticalMaxMarks { get; set; }
        public decimal? AssignmentContributionPercent { get; set; }
        public ExamPaperWorkflowStatus WorkflowStatus { get; set; } = ExamPaperWorkflowStatus.Draft;
        public string? ReVerifiedByUserId { get; set; }
        public DateTime? ReVerifiedAt { get; set; }
        public string? FinalizedByUserId { get; set; }
        public DateTime? FinalizedAt { get; set; }

        public ExamSection? ExamSection { get; set; }
        public Subject? Subject { get; set; }
        public ApplicationUser? ReVerifiedByUser { get; set; }
        public ApplicationUser? FinalizedByUser { get; set; }

        public ICollection<StudentExamMark> StudentExamMarks { get; set; } = new List<StudentExamMark>();
    }
}
