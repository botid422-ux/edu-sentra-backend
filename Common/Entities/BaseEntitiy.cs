namespace SchoolManagement.Common.Entities
{
    public abstract class BaseEntitiy
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
    }
}
