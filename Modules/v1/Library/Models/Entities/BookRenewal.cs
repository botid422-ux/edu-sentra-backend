using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Identity.Models.Entities;

namespace SchoolManagement.Modules.v1.Library.Models.Entities
{
    public class BookRenewal : AuditableEntity
    {
        public string BookIssueId { get; set; } = string.Empty;
        public string RenewedByUserId { get; set; } = string.Empty;
        public DateTime RenewedAt { get; set; } = DateAndTime.NP;
        public DateOnly PreviousDueDate { get; set; }
        public DateOnly NewDueDate { get; set; }

        public BookIssue? BookIssue { get; set; }
        public ApplicationUser? RenewedByUser { get; set; }
    }

}
