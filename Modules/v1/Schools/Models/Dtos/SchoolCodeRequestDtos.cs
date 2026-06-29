using SchoolManagement.Modules.v1.Schools.Models.Enums;

namespace SchoolManagement.Modules.v1.Schools.Models.Dtos;

public class CreateSchoolCodeChangeRequestDto
{
    public string RequestedCode { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
}

public class ReviewSchoolCodeChangeRequestDto
{
    public ReviewStatus Action { get; set; }
    public string? Remarks { get; set; }
}

public class SchoolCodeChangeRequestDto
{
    public string RequestId { get; set; } = string.Empty;
    public string SchoolId { get; set; } = string.Empty;
    public string CurrentCode { get; set; } = string.Empty;
    public string RequestedCode { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public ReviewStatus Status { get; set; }
    public string RequestedByUserId { get; set; } = string.Empty;
    public string? ReviewedByUserId { get; set; }
    public DateTime? ReviewedAtUtc { get; set; }
}
