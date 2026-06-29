using SchoolManagement.Modules.v1.Exams.Models.Enums;

namespace SchoolManagement.Modules.v1.Exams.Models.Dtos;

public class ExamSectionUpsertDto
{
    public string ExamId { get; set; } = string.Empty;
    public string SectionId { get; set; } = string.Empty;
    public string GradeScaleVersionId { get; set; } = string.Empty;
}

public class ExamSectionDto
{
    public string ExamSectionId { get; set; } = string.Empty;
    public string ExamId { get; set; } = string.Empty;
    public string SectionId { get; set; } = string.Empty;
    public string GradeScaleVersionId { get; set; } = string.Empty;
    public ExamSectionResultStatus ResultStatus { get; set; }
    public bool IsFinalized { get; set; }
}

public class ExamPaperUpsertDto
{
    public string ExamSectionId { get; set; } = string.Empty;
    public string SubjectId { get; set; } = string.Empty;
    public decimal MaxMarks { get; set; }
    public decimal PassMarks { get; set; }
    public bool HasPractical { get; set; }
    public decimal? PracticalMaxMarks { get; set; }
    public decimal? AssignmentContributionPercent { get; set; }
}

public class ExamPaperDto
{
    public string ExamPaperId { get; set; } = string.Empty;
    public string ExamSectionId { get; set; } = string.Empty;
    public string SubjectId { get; set; } = string.Empty;
    public decimal MaxMarks { get; set; }
    public decimal PassMarks { get; set; }
    public bool HasPractical { get; set; }
    public decimal? PracticalMaxMarks { get; set; }
    public decimal? AssignmentContributionPercent { get; set; }
    public ExamPaperWorkflowStatus WorkflowStatus { get; set; }
}
