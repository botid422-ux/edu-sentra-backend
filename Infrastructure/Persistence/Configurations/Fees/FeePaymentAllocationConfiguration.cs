using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagement.Modules.v1.Fees.Models.Entities;

namespace SchoolManagement.Infrastructure.Persistence.Configurations.Fees
{
    public class FeePaymentAllocationConfiguration : IEntityTypeConfiguration<FeePaymentAllocation>
    {
        public void Configure(EntityTypeBuilder<FeePaymentAllocation> builder)
        {
            builder.ToTable("FeePaymentAllocations");

            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.FeePaymentProof)
                .WithMany()
                .HasForeignKey(x => x.FeePaymentProofId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.StudentFeeDue)
                .WithMany()
                .HasForeignKey(x => x.StudentFeeDueId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
