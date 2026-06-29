using SchoolManagement.Modules.v1.Library.Models.Enums;
using SchoolManagement.Modules.v1.Notifications.Models.Enums;

namespace SchoolManagement.Modules.v1.Library.Models.Dtos;

public class IssueBookDto
{
    public string SchoolId { get; set; } = string.Empty;
    public string BookId { get; set; } = string.Empty;
    public string BorrowerUserId { get; set; } = string.Empty;
    public BorrowerRoleType BorrowerRoleType { get; set; }
    public string? StudentId { get; set; }
    public string? TeacherId { get; set; }
    public string IssuedByUserId { get; set; } = string.Empty;
    public DateOnly DueDate { get; set; }
}

public class ReturnBookDto
{
    public string ReturnedByUserId { get; set; } = string.Empty;
}

public class RenewBookDto
{
    public string RenewedByUserId { get; set; } = string.Empty;
    public DateOnly NewDueDate { get; set; }
}

public class SendLibraryReminderDto
{
    public string SentByUserId { get; set; } = string.Empty;
    public NotificationChannelType ChannelType { get; set; }
}

public class BookIssueDto
{
    public string BookIssueId { get; set; } = string.Empty;
    public string SchoolId { get; set; } = string.Empty;
    public string BookId { get; set; } = string.Empty;
    public string BookTitle { get; set; } = string.Empty;
    public string BorrowerUserId { get; set; } = string.Empty;
    public string BorrowerName { get; set; } = string.Empty;
    public BorrowerRoleType BorrowerRoleType { get; set; }
    public string? StudentId { get; set; }
    public string? TeacherId { get; set; }
    public string IssuedByUserId { get; set; } = string.Empty;
    public DateTime IssuedAt { get; set; }
    public DateOnly DueDate { get; set; }
    public DateTime? ReturnedAt { get; set; }
    public string? ReturnedByUserId { get; set; }
    public BookIssueStatus Status { get; set; }
}

public class BookRenewalDto
{
    public string BookRenewalId { get; set; } = string.Empty;
    public string BookIssueId { get; set; } = string.Empty;
    public string RenewedByUserId { get; set; } = string.Empty;
    public DateTime RenewedAt { get; set; }
    public DateOnly PreviousDueDate { get; set; }
    public DateOnly NewDueDate { get; set; }
}
