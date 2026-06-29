using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagement.Modules.v1.Library.Models.Entities;

namespace SchoolManagement.Infrastructure.Persistence.Configurations.Library
{
    public class LibraryReminderLogConfiguration : IEntityTypeConfiguration<LibraryReminderLog>
    {
        public void Configure(EntityTypeBuilder<LibraryReminderLog> builder)
        {
            builder.ToTable("LibraryReminders");

            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.BookIssue)
                .WithMany(x => x.LibraryReminderLogs)
                .HasForeignKey(x => x.BookIssueId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.SentToUser)
                .WithMany()
                .HasForeignKey(x => x.SentToUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
