using Microsoft.AspNetCore.Identity;
using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Files.Models.Entities;

namespace SchoolManagement.Modules.v1.Identity.Models.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public ApplicationUser()
        {
            Id = Guid.NewGuid().ToString();
            SecurityStamp = Guid.NewGuid().ToString();
        }

        public string FullName { get; set; } = string.Empty;
        public DateOnly? DateOfBirth { get; set; }
        public string? Address { get; set; }
        public string? ProfilePhotoFileId { get; set; }
        public bool IsSuperAdmin { get; set; }
        public DateTime CreatedAt { get; set; } = DateAndTime.NP;
        public DateTime? UpdatedAt { get; set; }
        public DateTime? LastLoginAt { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
        public string? DeletedByUserId { get; set; }

        public StoredFile? ProfilePhotoFile { get; set; }
        public UserPreference? UserPreference { get; set; }

        public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
        public ICollection<EmailOtp> EmailOtps { get; set; } = new List<EmailOtp>();
        public ICollection<PasswordResetHistory> PasswordResetHistories { get; set; } = new List<PasswordResetHistory>();
    }
}