using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagement.Modules.v1.Assignments.Models.Entities;

namespace SchoolManagement.Infrastructure.Persistence.Configurations.Assignments
{
    public class AssignmentSubmissionAttachmentConfiguration: IEntityTypeConfiguration<AssignmentSubmissionAttachment>
    {

        public void Configure(EntityTypeBuilder<AssignmentSubmissionAttachment> builder)
        {

            builder.HasOne(a => a.AssignmentSubmission)
                .WithMany(s => s.AssignmentSubmissionAttachments)
                .HasForeignKey(a => a.AssignmentSubmissionId)
                .OnDelete(DeleteBehavior.Restrict);


            builder.HasOne(a => a.File)
                .WithMany()
                .HasForeignKey(a => a.FileId)
                .OnDelete(DeleteBehavior.Restrict);




        }


    }
}
