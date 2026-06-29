using SchoolManagement.Common.Entities;

namespace SchoolManagement.Modules.v1.ReferenceData.Models.Entities
{
    public class Country: AuditableEntity
    {
        public string Name { get; set; } = string.Empty;
        public string IsoCode { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;

        public ICollection<State> States { get; set; } = new List<State>();
    }
}
