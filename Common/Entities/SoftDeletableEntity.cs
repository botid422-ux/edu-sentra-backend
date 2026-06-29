namespace SchoolManagement.Common.Entities
{
    public class SoftDeletableEntity:AuditableEntity
    {
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
        public string? DeletedByUserId { get; set; }
    }
}
