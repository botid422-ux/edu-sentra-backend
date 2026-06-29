namespace SchoolManagement.Modules.v1.Schools.Models.Dtos;

public class SchoolDirectoryQueryDto
{
    public string? Name { get; set; }
    public string? CountryId { get; set; }
    public string? StateQuery { get; set; }
    public string? CityQuery { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public class SchoolDirectoryItemDto
{
    public string SchoolPublicId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string? LogoFileId { get; set; }
}

public class PublicSchoolDetailDto
{
    public string SchoolPublicId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string? LogoFileId { get; set; }
    public List<PublicSchoolNoticeDto> PublicNotices { get; set; } = [];
}

public class PublicSchoolNoticeDto
{
    public string NoticeId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public DateTime? PublishedAtUtc { get; set; }
}
