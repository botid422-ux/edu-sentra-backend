using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagement.Modules.v1.Academic.Models.Entities;

namespace SchoolManagement.Infrastructure.Persistence.Configurations.Academic
{
    public class FinalGpaGradeScaleItemConfiguration : IEntityTypeConfiguration<FinalGpaGradeScaleItem>
    {

        public void Configure(EntityTypeBuilder<FinalGpaGradeScaleItem> builder)
        {
            builder.HasOne(x => x.GradeScaleVersion)
                .WithMany(x => x.FinalGpaGradeScaleItems)
                .HasForeignKey(x => x.GradeScaleVersionId)
                .OnDelete(DeleteBehavior.Restrict);

           
        }


    }
}
