using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagement.Modules.v1.Fees.Models.Entities;
using SchoolManagement.Modules.v1.Identity.Models.Entities;

namespace SchoolManagement.Infrastructure.Persistence.Configurations.Fees
{
    public class FeeReceiptReversalConfiguration : IEntityTypeConfiguration<FeeReceiptReversal>
    {
        public void Configure(EntityTypeBuilder<FeeReceiptReversal> builder)
        {
            builder.ToTable("FeeReceiptReversals");

            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.FeeReceipt)
                .WithMany()
                .HasForeignKey(x => x.FeeReceiptId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.ReversedByUser)
                .WithMany()
                .HasForeignKey(x => x.ReversedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
