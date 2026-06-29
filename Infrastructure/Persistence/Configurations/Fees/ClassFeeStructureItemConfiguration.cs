using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagement.Modules.v1.Fees.Models.Entities;

namespace SchoolManagement.Infrastructure.Persistence.Configurations.Fees
{
    public class ClassFeeStructureItemConfiguration : IEntityTypeConfiguration<ClassFeeStructureItem>
    {
        public void Configure(EntityTypeBuilder<ClassFeeStructureItem> builder)
        {
            builder.ToTable("ClassFeeStructureItems");

            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.ClassFeeStructure)
                .WithMany(x => x.Items)
                .HasForeignKey(x => x.ClassFeeStructureId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.FeeHead)
                .WithMany()
                .HasForeignKey(x => x.FeeHeadId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
