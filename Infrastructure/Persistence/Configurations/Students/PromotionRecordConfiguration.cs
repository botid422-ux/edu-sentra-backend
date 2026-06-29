using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagement.Modules.v1.Academic.Models.Entities;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Entities;
using SchoolManagement.Modules.v1.Students.Models.Entities;

namespace SchoolManagement.Infrastructure.Persistence.Configurations.Students
{
    public class PromotionRecordConfiguration : IEntityTypeConfiguration<PromotionRecord>
    {
        public void Configure(EntityTypeBuilder<PromotionRecord> builder)
        {
            builder.ToTable("PromotionRecords");

            builder.HasKey(x => x.Id);

            builder.HasOne<School>()
                .WithMany()
                .HasForeignKey(x => x.SchoolId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<Student>()
                .WithMany()
                .HasForeignKey(x => x.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<Enrollment>()
                .WithMany()
                .HasForeignKey(x => x.FromEnrollmentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<AcademicYear>()
                .WithMany()
                .HasForeignKey(x => x.ToAcademicYearId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<AcademicClass>()
                .WithMany()
                .HasForeignKey(x => x.ToAcademicClassId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<Section>()
                .WithMany()
                .HasForeignKey(x => x.ToSectionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(x => x.PromotedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
