using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagement.Modules.v1.Fees.Models.Entities;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Students.Models.Entities;

namespace SchoolManagement.Infrastructure.Persistence.Configurations.Fees
{
    public class FeeReceiptConfiguration : IEntityTypeConfiguration<FeeReceipt>
    {
        public void Configure(EntityTypeBuilder<FeeReceipt> builder)
        {
            builder.ToTable("FeeReceipts");

            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.GeneratedByUser)
                .WithMany()
                .HasForeignKey(x => x.GeneratedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Student)
                .WithMany()
                .HasForeignKey(x => x.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.FeePaymentProof)
                .WithMany()
                .HasForeignKey(x => x.FeePaymentProofId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
