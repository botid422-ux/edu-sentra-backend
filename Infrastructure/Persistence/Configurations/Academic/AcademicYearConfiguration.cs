using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagement.Modules.v1.Academic.Models.Entities;

namespace SchoolManagement.Infrastructure.Persistence.Configurations.Academic
{
    public class AcademicYearConfiguration : IEntityTypeConfiguration<AcademicYear>
    {

        public void Configure(EntityTypeBuilder<AcademicYear> builder)
        {
            builder.HasOne(x => x.School)
                .WithMany()
                .HasForeignKey(x => x.SchoolId)
                .OnDelete(DeleteBehavior.Restrict);


            builder.HasOne(x => x.PublishedByUser)
                .WithMany()
                .HasForeignKey(x => x.PublishedByUserId)
                .OnDelete(DeleteBehavior.Restrict);


            builder.HasOne(x => x.ClosedByUser)
                .WithMany()
                .HasForeignKey(x => x.ClosedByUserId)
                .OnDelete(DeleteBehavior.Restrict);


            builder.HasMany(x => x.Classes)
                .WithOne(x => x.AcademicYear)
                .HasForeignKey(x => x.AcademicYearId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(x => x.Holidays)
                .WithOne(x => x.AcademicYear)
                .HasForeignKey(x => x.AcademicYearId)
                .OnDelete(DeleteBehavior.Restrict);


            builder.HasMany(x => x.GradeScaleVersions)
                .WithOne(x => x.AcademicYear)
                .HasForeignKey(x => x.AcademicYearId)
                .OnDelete(DeleteBehavior.Restrict);
        }


    }
}
