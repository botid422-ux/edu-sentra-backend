using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagement.Modules.v1.Academic.Models.Entities;
using SchoolManagement.Modules.v1.Attendance.Models.Entities;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Timetable.Models.Entities;

namespace SchoolManagement.Infrastructure.Persistence.Configurations.Attendance
{
    public class AttendanceSessionConfiguration : IEntityTypeConfiguration<AttendanceSession>
    {
        public void Configure(EntityTypeBuilder<AttendanceSession> builder)
        {
            builder.ToTable("AttendanceSessions");

            builder.HasKey(x => x.Id);

            builder.HasOne<AcademicClass>()
                .WithMany()
                .HasForeignKey(x => x.AcademicClassId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(x => x.SubmittedByTeacherId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<BellScheduleSlot>()
                .WithMany()
                .HasForeignKey(x => x.BellScheduleSlotId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
