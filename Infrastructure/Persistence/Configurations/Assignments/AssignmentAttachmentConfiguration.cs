using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagement.Modules.v1.Assignments.Models.Entities;

namespace SchoolManagement.Infrastructure.Persistence.Configurations.Assignments
{
    public class AssignmentAttachmentConfiguration : IEntityTypeConfiguration<AssignmentAttachment>
    {
        public void Configure(EntityTypeBuilder<AssignmentAttachment> builder)
        {
            builder.HasOne(a => a.Assignment)
                .WithMany(s => s.AssignmentAttachments)
                .HasForeignKey(a => a.AssignmentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.File)
                .WithMany()
                .HasForeignKey(a => a.FileId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
