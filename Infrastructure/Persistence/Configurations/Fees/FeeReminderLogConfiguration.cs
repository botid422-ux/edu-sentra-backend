using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagement.Modules.v1.Fees.Models.Entities;
using SchoolManagement.Modules.v1.Identity.Models.Entities;

namespace SchoolManagement.Infrastructure.Persistence.Configurations.Fees
{
    public class FeeReminderLogConfiguration : IEntityTypeConfiguration<FeeReminderLog>
    {
        public void Configure(EntityTypeBuilder<FeeReminderLog> builder)
        {
            builder.ToTable("FeeReminderLogs");

            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.StudentFeeDue)
                .WithMany()
                .HasForeignKey(x => x.StudentFeeDueId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(x => x.SentToUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
