using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagement.Modules.v1.Files.Models.Entities;
using SchoolManagement.Modules.v1.Notices.Models.Entities;

namespace SchoolManagement.Infrastructure.Persistence.Configurations.Notices
{
    public class NoticeAttachmentConfiguration : IEntityTypeConfiguration<NoticeAttachment>
    {
        public void Configure(EntityTypeBuilder<NoticeAttachment> builder)
        {
            builder.ToTable("NoticesAttachment");

            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.Notice)
                .WithMany(x => x.NoticeAttachments)
                .HasForeignKey(x => x.NoticeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.File)
                .WithMany()
                .HasForeignKey(x => x.FileId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
