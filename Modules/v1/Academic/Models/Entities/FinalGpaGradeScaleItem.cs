using SchoolManagement.Common.Entities;

namespace SchoolManagement.Modules.v1.Academic.Models.Entities
{
    public class FinalGpaGradeScaleItem:AuditableEntity
    {
        public string GradeScaleVersionId { get; set; } = string.Empty;
        public decimal MinGpa { get; set; }
        public decimal MaxGpa { get; set; }
        public string LetterGrade { get; set; } = string.Empty;

        public GradeScaleVersion? GradeScaleVersion { get; set; }
    }
}
