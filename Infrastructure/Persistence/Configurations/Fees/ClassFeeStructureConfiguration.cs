using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagement.Modules.v1.Fees.Models.Entities;

namespace SchoolManagement.Infrastructure.Persistence.Configurations.Fees
{
    public class ClassFeeStructureConfiguration : IEntityTypeConfiguration<ClassFeeStructure>
    {
        public void Configure(EntityTypeBuilder<ClassFeeStructure> builder)
        {
            builder.ToTable("ClassFeeStructures");

            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.AcademicClass)
                .WithMany()
                .HasForeignKey(x => x.AcademicClassId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.AcademicYear)
                .WithMany()
                .HasForeignKey(x => x.AcademicYearId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
