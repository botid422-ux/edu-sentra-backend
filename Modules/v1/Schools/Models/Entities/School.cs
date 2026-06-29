using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Files.Models.Entities;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.ReferenceData.Models.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Enums;

namespace SchoolManagement.Modules.v1.Schools.Models.Entities
{
    public class School : SoftDeletableEntity
    {
        public string PublicId { get; set; } = Guid.NewGuid().ToString();
        public string? SchoolCode { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public bool EmailConfirmed { get; set; } = false;
        public DateOnly? EstablishedDate { get; set; }
        public string? CountryId { get; set; }
        public string? StateId { get; set; }
        public string? CityId { get; set; }
        public string? AcademicDetails { get; set; }
        public string? GradeRangeFrom { get; set; }
        public string? GradeRangeTo { get; set; }
        public string? LogoFileId { get; set; } = null;
        public List<string>? DocumentFileIds { get; set; } = new List<string>();
        public SchoolStatus Status { get; set; } = SchoolStatus.PendingVerification;
        public string? ReviewRemarks { get; set; }
        public string? VerifiedByUserId { get; set; }
        public DateTime? VerifiedAt { get; set; }
        public int StudentBorrowLimit { get; set; } = 1;
        public int TeacherBorrowLimit { get; set; } = 1;

        public Country? Country { get; set; }
        public State? State { get; set; }
        public City? City { get; set; }
        public StoredFile? LogoFile { get; set; } = null;
        public ApplicationUser? VerifiedByUser { get; set; }

        public ICollection<SchoolDocument> Documents { get; set; } = new List<SchoolDocument>();
        public ICollection<SchoolPaymentMethod> PaymentMethods { get; set; } = new List<SchoolPaymentMethod>();
        public ICollection<SchoolAdmin> SchoolAdmins { get; set; } = new List<SchoolAdmin>();
        public ICollection<GuardianRelationshipType> GuardianRelationshipTypes { get; set; } = new List<GuardianRelationshipType>();
    }
}