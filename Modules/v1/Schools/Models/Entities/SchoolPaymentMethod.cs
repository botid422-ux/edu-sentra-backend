using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Files.Models.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Enums;

namespace SchoolManagement.Modules.v1.Schools.Models.Entities
{
    public class SchoolPaymentMethod:SoftDeletableEntity
    {
        public string SchoolId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public SchoolPaymentMethodType MethodType { get; set; }
        public string? AccountName { get; set; }
        public string? AccountNumber { get; set; }
        public string? Instructions { get; set; }
        public string? QrFileId { get; set; }
        public bool IsActive { get; set; } = true;

        public School? School { get; set; }
        public StoredFile? QrFile { get; set; }
    }
}
