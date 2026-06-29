using SchoolManagement.Common.Entities;

namespace SchoolManagement.Modules.v1.ReferenceData.Models.Entities
{
    public class State:AuditableEntity
    {
        public string CountryId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Code { get; set; }
        public bool IsActive { get; set; } = true;

        public Country? Country { get; set; }
        public ICollection<City> Cities { get; set; } = new List<City>();
    }
}
