using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagement.Modules.v1.Files.Models.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Entities;

namespace SchoolManagement.Infrastructure.Persistence.Configurations.Schools
{
    public class SchoolDocumentConfiguration : IEntityTypeConfiguration<SchoolDocument>
    {
        public void Configure(EntityTypeBuilder<SchoolDocument> builder)
        {
            builder.ToTable("SchoolDocuments");

            builder.HasKey(x => x.Id);

            builder.HasOne<School>()
                .WithMany()
                .HasForeignKey(x => x.SchoolId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<StoredFile>()
                .WithMany()
                .HasForeignKey(x => x.FileId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
