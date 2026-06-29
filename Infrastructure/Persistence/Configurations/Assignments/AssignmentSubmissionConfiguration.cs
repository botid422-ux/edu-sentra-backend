using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagement.Modules.v1.Assignments.Models.Entities;

namespace SchoolManagement.Infrastructure.Persistence.Configurations.Assignments
{
    public class AssignmentSubmissionConfiguration : IEntityTypeConfiguration<AssignmentSubmission>
    {
        public void Configure(EntityTypeBuilder<AssignmentSubmission> builder)
        {
            builder.HasOne(x => x.Assignment)
                .WithMany(x => x.AssignmentSubmissions)
                .HasForeignKey(x => x.AssignmentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Enrollment)
                .WithMany()
                .HasForeignKey(x => x.EnrollmentId)
                .OnDelete(DeleteBehavior.Restrict);


            builder.HasOne(x =>x.CheckedByUser)
                .WithMany()
                .HasForeignKey(builder => builder.CheckedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(x => x.AssignmentSubmissionAttachments)
                .WithOne(x => x.AssignmentSubmission);


       }

    }
}
