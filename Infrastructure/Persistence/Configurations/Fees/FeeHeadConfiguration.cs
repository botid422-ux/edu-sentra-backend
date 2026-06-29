using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagement.Modules.v1.Fees.Models.Entities;

namespace SchoolManagement.Infrastructure.Persistence.Configurations.Fees
{
    public class FeeHeadConfiguration : IEntityTypeConfiguration<FeeHead>
    {
        public void Configure(EntityTypeBuilder<FeeHead> builder)
        {
            builder.ToTable("FeeHeads");

            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.School)
                .WithMany()
                .HasForeignKey(x => x.SchoolId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
