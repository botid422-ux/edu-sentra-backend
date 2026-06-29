using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagement.Modules.v1.Academic.Models.Entities;

namespace SchoolManagement.Infrastructure.Persistence.Configurations.Academic
{
    public class SubjectConfiguration: IEntityTypeConfiguration<Subject>
    {
        public void Configure(EntityTypeBuilder<Subject> builder)
        { 
            builder.HasOne(s => s.School)
                .WithMany()
                .HasForeignKey(s => s.SchoolId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(s => s.AcademicYear)
                .WithMany()
                .HasForeignKey(s => s.AcademicYearId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(s => s.AcademicClass)
                .WithMany()
                .HasForeignKey(s => s.AcademicClassId)
                .OnDelete(DeleteBehavior.Restrict);

                                    

        }


    }
}
