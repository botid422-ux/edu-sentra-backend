using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagement.Modules.v1.Files.Models.Entities;

namespace SchoolManagement.Infrastructure.Persistence.Configurations.Files
{
    public class StoredFileConfiguration : IEntityTypeConfiguration<StoredFile>
    {
        public void Configure(EntityTypeBuilder<StoredFile> builder)
        {


           
            // Configure relationship: each StoredFile belongs to one School
            builder.HasOne(x => x.School)
                // A School can have many StoredFiles (navigation not explicitly specified on School side)
                .WithMany()
                // Use SchoolId as the foreign key in StoredFile table
                .HasForeignKey(x => x.SchoolId)
                // Prevent cascade delete; deleting School will not automatically delete StoredFile
                .OnDelete(DeleteBehavior.Restrict);

            // Configure relationship: each StoredFile is uploaded by one User
            builder.HasOne(x => x.UploadedByUser)
                // A User can upload many StoredFiles (navigation not explicitly specified on User side)
                .WithMany()
                // Use UploadedByUserId as the foreign key in StoredFile table
                .HasForeignKey(x => x.UploadedByUserId)
                // Prevent cascade delete; deleting User will not automatically delete StoredFile
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
