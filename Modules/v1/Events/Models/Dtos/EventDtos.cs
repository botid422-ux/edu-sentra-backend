using SchoolManagement.Modules.v1.Events.Models.Enums;
using SchoolManagement.Modules.v1.Notices.Models.Enums;

namespace SchoolManagement.Modules.v1.Events.Models.Dtos;

public class EventUpsertDto
{
    public string SchoolId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateOnly EventDate { get; set; }
    public VisibilityType VisibilityType { get; set; }
    public bool AllowStudentUploads { get; set; }
    public DateTime? StudentUploadsCloseAt { get; set; }
}

public class EventDto
{
    public string EventId { get; set; } = string.Empty;
    public string SchoolId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateOnly EventDate { get; set; }
    public VisibilityType VisibilityType { get; set; }
    public bool AllowStudentUploads { get; set; }
    public DateTime? StudentUploadsCloseAt { get; set; }
    public ContentPublicationStatus PublicationStatus { get; set; }
    public string CreatedByUserId { get; set; } = string.Empty;
    public string? PublishedByUserId { get; set; }
    public DateTime? PublishedAt { get; set; }
}
