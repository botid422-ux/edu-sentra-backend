using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Entities;

namespace SchoolManagement.Modules.v1.Library.Models.Entities
{
    public class Book : SoftDeletableEntity
    {
        public string SchoolId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Author { get; set; }
        public string? Publisher { get; set; }
        public string? Isbn { get; set; }
        public int Quantity { get; set; }
        public string? ShelfCode { get; set; }
        public bool IsActive { get; set; } = true;

        public School? School { get; set; }

        public ICollection<BookIssue> BookIssues { get; set; } = new List<BookIssue>();
    }
}
