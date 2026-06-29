using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Entities;
using SchoolManagement.Modules.v1.StudyMaterials.Models.Entities;

namespace SchoolManagement.Infrastructure.Persistence.Configurations.StudyMaterials
{
    public class StudyMaterialConfiguration : IEntityTypeConfiguration<StudyMaterial>
    {
        public void Configure(EntityTypeBuilder<StudyMaterial> builder)
        {
            builder.ToTable("StudentMaterials");

            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.School)
                .WithMany()
                .HasForeignKey(x => x.SchoolId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.PublishedByUser)
                .WithMany()
                .HasForeignKey(x => x.PublishedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
