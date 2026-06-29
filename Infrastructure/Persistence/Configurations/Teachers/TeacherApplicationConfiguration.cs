using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Entities;
using SchoolManagement.Modules.v1.Teachers.Models.Entities;

namespace SchoolManagement.Infrastructure.Persistence.Configurations.Teachers
{
    public class TeacherApplicationConfiguration : IEntityTypeConfiguration<TeacherApplication>
    {
        public void Configure(EntityTypeBuilder<TeacherApplication> builder)
        {
            builder.ToTable("TeacherApplications");

            builder.HasKey(x => x.Id);

            builder.HasOne<School>()
                .WithMany()
                .HasForeignKey(x => x.SchoolId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(x => x.ApplicationUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(x => x.ReviewedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
