using SchoolManagement.Modules.v1.Notices.Models.Enums;

namespace SchoolManagement.Modules.v1.Notices.Models.Dtos;

public class NoticeUpsertDto
{
    public string SchoolId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public VisibilityType VisibilityType { get; set; } = VisibilityType.Private;
    public DateTime? PublishAt { get; set; }
    public DateTime? ExpireAt { get; set; }
    public List<string> FileIds { get; set; } = [];
}

public class NoticePublishDto
{
    public string PublishedByUserId { get; set; } = string.Empty;
}

public class NoticeAttachmentDto
{
    public string NoticeAttachmentId { get; set; } = string.Empty;
    public string FileId { get; set; } = string.Empty;
}

public class NoticeDto
{
    public string NoticeId { get; set; } = string.Empty;
    public string SchoolId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public VisibilityType VisibilityType { get; set; }
    public DateTime? PublishAt { get; set; }
    public DateTime? ExpireAt { get; set; }
    public bool IsPublished { get; set; }
    public string? PublishedByUserId { get; set; }
    public DateTime? PublishedAt { get; set; }
    public List<NoticeAttachmentDto> Attachments { get; set; } = [];
}
