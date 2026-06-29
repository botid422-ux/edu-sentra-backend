using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagement.Modules.v1.Events.Models.Entities;

namespace SchoolManagement.Infrastructure.Persistence.Configurations.Events
{
    public class EventAudienceConfiguration : IEntityTypeConfiguration<EventAudience>
    {
        public void Configure(EntityTypeBuilder<EventAudience> builder)
        {
            builder.ToTable("EventAudiences");

            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.Event)
                .WithMany(x => x.EventAudiences)
                .HasForeignKey(x => x.EventId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
