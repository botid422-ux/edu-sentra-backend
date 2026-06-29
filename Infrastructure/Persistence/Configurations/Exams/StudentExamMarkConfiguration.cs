using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagement.Modules.v1.Exams.Models.Entities;

namespace SchoolManagement.Infrastructure.Persistence.Configurations.Exams
{
    public class StudentExamMarkConfiguration : IEntityTypeConfiguration<StudentExamMark>
    {
        public void Configure(EntityTypeBuilder<StudentExamMark> builder)
        {
            builder.ToTable("StudentExamMarks");

            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.ExamPaper)
                .WithMany(x => x.StudentExamMarks)
                .HasForeignKey(x => x.ExamPaperId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Enrollment)
                .WithMany()
                .HasForeignKey(x => x.EnrollmentId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
