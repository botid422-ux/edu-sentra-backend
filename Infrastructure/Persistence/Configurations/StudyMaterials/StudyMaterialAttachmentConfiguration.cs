using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagement.Modules.v1.Files.Models.Entities;
using SchoolManagement.Modules.v1.StudyMaterials.Models.Entities;

namespace SchoolManagement.Infrastructure.Persistence.Configurations.StudyMaterials
{
    public class StudyMaterialAttachmentConfiguration : IEntityTypeConfiguration<StudyMaterialAttachment>
    {
        public void Configure(EntityTypeBuilder<StudyMaterialAttachment> builder)
        {
            builder.ToTable("StudentMaterialAttachments");

            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.StudyMaterial)
                .WithMany(x => x.StudyMaterialAttachments)
                .HasForeignKey(x => x.StudyMaterialId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.File)
                .WithMany()
                .HasForeignKey(x => x.FileId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
