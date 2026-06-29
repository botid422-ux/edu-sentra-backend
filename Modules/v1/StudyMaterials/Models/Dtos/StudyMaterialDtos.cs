namespace SchoolManagement.Modules.v1.StudyMaterials.Models.Dtos;

public class StudyMaterialUpsertDto
{
    public string SchoolId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public List<string> FileIds { get; set; } = [];
}

public class StudyMaterialPublishDto
{
    public string PublishedByUserId { get; set; } = string.Empty;
}

public class StudyMaterialAttachmentDto
{
    public string StudyMaterialAttachmentId { get; set; } = string.Empty;
    public string FileId { get; set; } = string.Empty;
}

public class StudyMaterialDto
{
    public string StudyMaterialId { get; set; } = string.Empty;
    public string SchoolId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsPublished { get; set; }
    public string? PublishedByUserId { get; set; }
    public DateTime? PublishedAt { get; set; }
    public List<StudyMaterialAttachmentDto> Attachments { get; set; } = [];
}
