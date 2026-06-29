using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagement.Modules.v1.Library.Models.Entities;

namespace SchoolManagement.Infrastructure.Persistence.Configurations.Library
{
    public class BookIssueConfiguration : IEntityTypeConfiguration<BookIssue>
    {
        public void Configure(EntityTypeBuilder<BookIssue> builder)
        {
            builder.ToTable("BookIssues");

            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.School)
                .WithMany()
                .HasForeignKey(x => x.SchoolId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Book)
                .WithMany(x => x.BookIssues)
                .HasForeignKey(x => x.BookId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.BorrowerUser)
                .WithMany()
                .HasForeignKey(x => x.BorrowerUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Student)
                .WithMany()
                .HasForeignKey(x => x.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Teacher)
                .WithMany()
                .HasForeignKey(x => x.TeacherId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.IssuedByUser)
                .WithMany()
                .HasForeignKey(x => x.IssuedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.ReturnedByUser)
                .WithMany()
                .HasForeignKey(x => x.ReturnedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
