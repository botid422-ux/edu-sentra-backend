using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagement.Modules.v1.Academic.Models.Entities;

namespace SchoolManagement.Infrastructure.Persistence.Configurations.Academic
{
    public class SubjectGradeScaleItemConfiguration: IEntityTypeConfiguration<SubjectGradeScaleItem>
    {
        public void Configure(EntityTypeBuilder<SubjectGradeScaleItem> builder)
        {
            builder.HasOne(s => s.GradeScaleVersion)
                .WithMany(g => g.SubjectGradeScaleItems)
                .HasForeignKey(s => s.GradeScaleVersionId)
                .OnDelete(DeleteBehavior.Restrict);



        }
    }
}
