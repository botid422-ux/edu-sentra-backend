using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Library.Models.Enums;
using SchoolManagement.Modules.v1.Schools.Models.Entities;
using SchoolManagement.Modules.v1.Students.Models.Entities;
using SchoolManagement.Modules.v1.Teachers.Models.Entities;

namespace SchoolManagement.Modules.v1.Library.Models.Entities
{
    public class BookIssue : AuditableEntity
    {
        public string SchoolId { get; set; } = string.Empty;
        public string BookId { get; set; } = string.Empty;
        public string BorrowerUserId { get; set; } = string.Empty;
        public BorrowerRoleType BorrowerRoleType { get; set; }
        public string? StudentId { get; set; }
        public string? TeacherId { get; set; }
        public string IssuedByUserId { get; set; } = string.Empty;
        public DateTime IssuedAt { get; set; } = DateAndTime.NP;
        public DateOnly DueDate { get; set; }
        public DateTime? ReturnedAt { get; set; }
        public string? ReturnedByUserId { get; set; }
        public BookIssueStatus Status { get; set; } = BookIssueStatus.Issued;

        public School? School { get; set; }
        public Book? Book { get; set; }
        public ApplicationUser? BorrowerUser { get; set; }
        public Student? Student { get; set; }
        public Teacher? Teacher { get; set; }
        public ApplicationUser? IssuedByUser { get; set; }
        public ApplicationUser? ReturnedByUser { get; set; }

        public ICollection<BookRenewal> BookRenewals { get; set; } = new List<BookRenewal>();
        public ICollection<LibraryReminderLog> LibraryReminderLogs { get; set; } = new List<LibraryReminderLog>();
    }

}
