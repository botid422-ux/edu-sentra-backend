using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Entities;

namespace SchoolManagement.Modules.v1.StudyMaterials.Models.Entities
{
    public class StudyMaterial : SoftDeletableEntity
    {
        public string SchoolId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsPublished { get; set; }
        public string? PublishedByUserId { get; set; }
        public DateTime? PublishedAt { get; set; }

        public School? School { get; set; }
        public ApplicationUser? PublishedByUser { get; set; }

        public ICollection<StudyMaterialAttachment> StudyMaterialAttachments { get; set; } = new List<StudyMaterialAttachment>();
    }
}
