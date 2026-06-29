namespace SchoolManagement.Common.Entities
{
    public abstract class AuditableEntity: BaseEntitiy
    {
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string? CreatedByUserId { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedByUserId { get; set; }
    }
}
