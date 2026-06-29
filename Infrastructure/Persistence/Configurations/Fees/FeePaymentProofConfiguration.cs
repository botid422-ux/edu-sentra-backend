using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagement.Modules.v1.Fees.Models.Entities;

namespace SchoolManagement.Infrastructure.Persistence.Configurations.Fees
{
    public class FeePaymentProofConfiguration : IEntityTypeConfiguration<FeePaymentProof>
    {
        public void Configure(EntityTypeBuilder<FeePaymentProof> builder)
        {
            builder.ToTable("FeePaymentProofs");

            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.School)
                .WithMany()
                .HasForeignKey(x => x.SchoolId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Student)
                .WithMany()
                .HasForeignKey(x => x.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.PayerUser)
                .WithMany()
                .HasForeignKey(x => x.PayerUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.SchoolPaymentMethod)
                .WithMany()
                .HasForeignKey(x => x.SchoolPaymentMethodId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.ScreenshotFile)
                .WithMany()
                .HasForeignKey(x => x.ScreenshotFileId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.ReviewedByUser)
                .WithMany()
                .HasForeignKey(x => x.ReviewedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
