using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Academic.Models.Entities;
using SchoolManagement.Modules.v1.Exams.Models.Enums;
using SchoolManagement.Modules.v1.Identity.Models.Entities;

namespace SchoolManagement.Modules.v1.Exams.Models.Entities
{
    public class ExamSection : SoftDeletableEntity
    {
        public string ExamId { get; set; } = string.Empty;
        public string SectionId { get; set; } = string.Empty;
        public string GradeScaleVersionId { get; set; } = string.Empty;
        public ExamSectionResultStatus ResultStatus { get; set; } = ExamSectionResultStatus.Draft;
        public bool IsFinalized { get; set; }
        public string? FinalizedByUserId { get; set; }
        public DateTime? FinalizedAt { get; set; }
        public string? PublishedByUserId { get; set; }
        public DateTime? PublishedAt { get; set; }
        public bool StudentDownloadOpen { get; set; }
        public bool GuardianDownloadOpen { get; set; }

        public Exam? Exam { get; set; }
        public Section? Section { get; set; }
        public GradeScaleVersion? GradeScaleVersion { get; set; }
        public ApplicationUser? FinalizedByUser { get; set; }
        public ApplicationUser? PublishedByUser { get; set; }

        public ICollection<ExamPaper> ExamPapers { get; set; } = new List<ExamPaper>();
    }

}
