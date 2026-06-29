using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagement.Modules.v1.Timetable.Models.Entities;

namespace SchoolManagement.Infrastructure.Persistence.Configurations.Timetable
{
    public class BellScheduleSlotConfiguration : IEntityTypeConfiguration<BellScheduleSlot>
    {
        public void Configure(EntityTypeBuilder<BellScheduleSlot> builder)
        {
            builder.ToTable("BellScheduleSlots");

            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.BellScheduleDay)
                .WithMany(x => x.BellScheduleSlots)
                .HasForeignKey(x => x.BellScheduleDayId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
