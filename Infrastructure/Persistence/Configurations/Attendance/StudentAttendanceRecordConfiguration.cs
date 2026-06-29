using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagement.Modules.v1.Attendance.Models.Entities;

namespace SchoolManagement.Infrastructure.Persistence.Configurations.Attendance
{
    public class StudentAttendanceRecordConfiguration : IEntityTypeConfiguration<StudentAttendanceRecord>
    {
        public void Configure(EntityTypeBuilder<StudentAttendanceRecord> builder)
        {
            builder.ToTable("StudentAttendanceRecords");

            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.AttendanceSession)
                .WithMany(x => x.StudentAttendanceRecords)
                .HasForeignKey(x => x.AttendanceSessionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Enrollment)
                .WithMany()
                .HasForeignKey(x => x.EnrollmentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.MarkedByUser)
                .WithMany()
                .HasForeignKey(x => x.MarkedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
