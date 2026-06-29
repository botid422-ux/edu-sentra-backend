using SchoolManagement.Common.Entities;

namespace SchoolManagement.Modules.v1.Academic.Models.Entities
{
    public class SubjectGradeScaleItem:AuditableEntity
    {
        public string GradeScaleVersionId { get; set; } = string.Empty;
        public decimal MinPercentage { get; set; }
        public decimal MaxPercentage { get; set; }
        public string LetterGrade { get; set; } = string.Empty;
        public decimal GradePoint { get; set; }

        public GradeScaleVersion? GradeScaleVersion { get; set; }
    }
}
