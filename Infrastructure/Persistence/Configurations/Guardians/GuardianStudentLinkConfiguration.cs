using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagement.Modules.v1.Guardians.Models.Entities;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Students.Models.Entities;

namespace SchoolManagement.Infrastructure.Persistence.Configurations.Guardians
{
    public class GuardianStudentLinkConfiguration : IEntityTypeConfiguration<GuardianStudentLink>
    {
        public void Configure(EntityTypeBuilder<GuardianStudentLink> builder)
        {
            builder.ToTable("GuardianStudentLinks");

            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.Guardian)
                .WithMany(x => x.GuardianStudentLinks)
                .HasForeignKey(x => x.GuardianId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Student)
                .WithMany()
                .HasForeignKey(x => x.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(x => x.ApprovedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
