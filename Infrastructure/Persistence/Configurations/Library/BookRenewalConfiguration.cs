using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagement.Modules.v1.Library.Models.Entities;

namespace SchoolManagement.Infrastructure.Persistence.Configurations.Library
{
    public class BookRenewalConfiguration : IEntityTypeConfiguration<BookRenewal>
    {
        public void Configure(EntityTypeBuilder<BookRenewal> builder)
        {
            builder.ToTable("BookRenewals");

            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.BookIssue)
                .WithMany(x => x.BookRenewals)
                .HasForeignKey(x => x.BookIssueId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.RenewedByUser)
                .WithMany()
                .HasForeignKey(x => x.RenewedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
