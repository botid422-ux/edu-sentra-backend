using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Files.Models.Entities;

namespace SchoolManagement.Modules.v1.StudyMaterials.Models.Entities
{
    public class StudyMaterialAttachment : AuditableEntity
    {
        public string StudyMaterialId { get; set; } = string.Empty;
        public string FileId { get; set; } = string.Empty;

        public StudyMaterial? StudyMaterial { get; set; }
        public StoredFile? File { get; set; }
    }
}
