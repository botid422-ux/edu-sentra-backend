using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagement.Modules.v1.Academic.Models.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Entities;
using SchoolManagement.Modules.v1.Timetable.Models.Entities;

namespace SchoolManagement.Infrastructure.Persistence.Configurations.Timetable
{
    public class BellScheduleDayConfiguration : IEntityTypeConfiguration<BellScheduleDay>
    {
        public void Configure(EntityTypeBuilder<BellScheduleDay> builder)
        {
            builder.ToTable("BellScheduleDays");

            builder.HasKey(x => x.Id);

            builder.HasOne<School>()
                .WithMany()
                .HasForeignKey(x => x.SchoolId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<AcademicYear>()
                .WithMany()
                .HasForeignKey(x => x.AcademicYearId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
