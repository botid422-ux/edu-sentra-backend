using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagement.Modules.v1.Exams.Models.Entities;
using SchoolManagement.Modules.v1.Identity.Models.Entities;

namespace SchoolManagement.Infrastructure.Persistence.Configurations.Exams
{
    public class ExamPaperConfiguration : IEntityTypeConfiguration<ExamPaper>
    {
        public void Configure(EntityTypeBuilder<ExamPaper> builder)
        {
            builder.ToTable("ExamsPapers");

            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.ExamSection)
                .WithMany(x => x.ExamPapers)
                .HasForeignKey(x => x.ExamSectionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(x => x.ReVerifiedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(x => x.FinalizedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
