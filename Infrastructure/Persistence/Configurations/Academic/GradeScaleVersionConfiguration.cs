using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagement.Modules.v1.Academic.Models.Entities;

namespace SchoolManagement.Infrastructure.Persistence.Configurations.Academic
{
    public class GradeScaleVersionConfiguration: IEntityTypeConfiguration<GradeScaleVersion>
    {

        public void Configure(EntityTypeBuilder<GradeScaleVersion> builder)
        {
            builder.HasOne(x => x.AcademicYear)
                .WithMany(x => x.GradeScaleVersions)
                .HasForeignKey(x => x.AcademicYearId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.School)
                .WithMany()
                .HasForeignKey(x => x.SchoolId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.LockedByUser)
                .WithMany()
                .HasForeignKey(x => x.LockedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(x => x.SubjectGradeScaleItems)
                .WithOne(x => x.GradeScaleVersion)
                .HasForeignKey(x => x.GradeScaleVersionId)
                .OnDelete(DeleteBehavior.Restrict);

             builder.HasMany(x => x.FinalGpaGradeScaleItems)
                .WithOne(x => x.GradeScaleVersion)
                .HasForeignKey(x => x.GradeScaleVersionId)
                .OnDelete(DeleteBehavior.Restrict);

        }

    }
}
