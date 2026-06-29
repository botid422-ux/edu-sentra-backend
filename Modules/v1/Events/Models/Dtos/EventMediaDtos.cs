using SchoolManagement.Modules.v1.Events.Models.Enums;
using SchoolManagement.Modules.v1.Notices.Models.Enums;

namespace SchoolManagement.Modules.v1.Events.Models.Dtos;

public class EventMediaUpsertDto
{
    public string EventId { get; set; } = string.Empty;
    public EventMediaType MediaType { get; set; }
    public VisibilityType VisibilityType { get; set; } = VisibilityType.Private;
    public string? TargetClassId { get; set; }
    public string? TargetAcademicYearId { get; set; }
    public List<string> FileIds { get; set; } = [];
}

public class EventMediaDto
{
    public string EventMediaId { get; set; } = string.Empty;
    public string EventId { get; set; } = string.Empty;
    public string FileId { get; set; } = string.Empty;
    public EventMediaType MediaType { get; set; }
    public string UploadedByUserId { get; set; } = string.Empty;
    public string UploadedByUserName { get; set; } = string.Empty;
    public string? UploadedByUserProfilePictureId { get; set; }
    public DateTime UploadedAt { get; set; }
    public VisibilityType VisibilityType { get; set; }
    public string? TargetClassId { get; set; }
    public string? TargetAcademicYearId { get; set; }
    public ContentPublicationStatus PublicationStatus { get; set; }
    public string? PublishedByUserId { get; set; }
    public DateTime? PublishedAt { get; set; }
}
