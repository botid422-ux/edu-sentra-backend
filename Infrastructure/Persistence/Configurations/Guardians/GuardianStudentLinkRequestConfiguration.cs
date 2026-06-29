using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagement.Modules.v1.Guardians.Models.Entities;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Students.Models.Entities;

namespace SchoolManagement.Infrastructure.Persistence.Configurations.Guardians
{
    public class GuardianStudentLinkRequestConfiguration : IEntityTypeConfiguration<GuardianStudentLinkRequest>
    {
        public void Configure(EntityTypeBuilder<GuardianStudentLinkRequest> builder)
        {
            builder.ToTable("GuardianStudentLinkRequests");

            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.Guardian)
                .WithMany()
                .HasForeignKey(x => x.GuardianId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<Student>()
                .WithMany()
                .HasForeignKey(x => x.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(x => x.ReviewedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
