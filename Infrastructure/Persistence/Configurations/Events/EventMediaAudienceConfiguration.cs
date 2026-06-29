using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagement.Modules.v1.Events.Models.Entities;

namespace SchoolManagement.Infrastructure.Persistence.Configurations.Events
{
    public class EventMediaAudienceConfiguration : IEntityTypeConfiguration<EventMediaAudience>
    {
        public void Configure(EntityTypeBuilder<EventMediaAudience> builder)
        {
            builder.ToTable("EventMediaAudiences");

            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.EventMedia)
                .WithMany(x => x.EventMediaAudiences)
                .HasForeignKey(x => x.EventMediaId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
