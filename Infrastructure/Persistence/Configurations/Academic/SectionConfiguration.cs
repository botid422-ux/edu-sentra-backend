using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagement.Modules.v1.Academic.Models.Entities;



namespace SchoolManagement.Infrastructure.Persistence.Configurations.Academic
{
    public class SectionConfiguration: IEntityTypeConfiguration<Section>
    {

        public void Configure(EntityTypeBuilder<Section> builder)
        {
            builder.HasOne(x => x.School)
                .WithMany()
                .HasForeignKey(x => x.SchoolId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.  AcademicYear)
                .WithMany()
                .HasForeignKey(x => x.AcademicYearId)
                .OnDelete(DeleteBehavior.Restrict);


            builder.HasOne(x => x.AcademicClass)
                .WithMany(x => x.Sections)
                .HasForeignKey(x => x.AcademicClassId)
                .OnDelete(DeleteBehavior.Restrict);
        }


    }
}
