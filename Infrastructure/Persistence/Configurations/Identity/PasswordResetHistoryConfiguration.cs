using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagement.Modules.v1.Identity.Models.Entities;

namespace SchoolManagement.Infrastructure.Persistence.Configurations.Identity
{
    public class PasswordResetHistoryConfiguration : IEntityTypeConfiguration<PasswordResetHistory>
    {
        public void Configure(EntityTypeBuilder<PasswordResetHistory> builder)
        {
            builder.ToTable("PasswordResetHistories");

            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.ApplicationUser)
                .WithMany(x => x.PasswordResetHistories)
                .HasForeignKey(x => x.ApplicationUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
