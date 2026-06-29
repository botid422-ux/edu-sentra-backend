using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagement.Modules.v1.Identity.Models.Entities;

namespace SchoolManagement.Infrastructure.Persistence.Configurations.Identity
{
    public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {            

            builder.HasOne(x => x.ProfilePhotoFile)
                .WithMany()
                .HasForeignKey(x => x.ProfilePhotoFileId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
