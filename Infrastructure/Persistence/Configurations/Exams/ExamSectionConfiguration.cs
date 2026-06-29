using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagement.Modules.v1.Exams.Models.Entities;
using SchoolManagement.Modules.v1.Identity.Models.Entities;

namespace SchoolManagement.Infrastructure.Persistence.Configurations.Exams
{
    public class ExamSectionConfiguration : IEntityTypeConfiguration<ExamSection>
    {
        public void Configure(EntityTypeBuilder<ExamSection> builder)
        {
            builder.ToTable("ExamSections");

            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.Exam)
                .WithMany(x => x.ExamSections)
                .HasForeignKey(x => x.ExamId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(x => x.FinalizedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(x => x.PublishedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
