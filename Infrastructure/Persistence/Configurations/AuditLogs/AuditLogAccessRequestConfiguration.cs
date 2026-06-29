using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagement.Modules.v1.AuditLogs.Models.Entities;
using SchoolManagement.Modules.v1.Identity.Models.Entities;

namespace SchoolManagement.Infrastructure.Persistence.Configurations.AuditLogs
{
    public class AuditLogAccessRequestConfiguration : IEntityTypeConfiguration<AuditLogAccessRequest>
    {
        public void Configure(EntityTypeBuilder<AuditLogAccessRequest> builder)
        {
            builder.ToTable("AuditLogAccessRequests");

            builder.HasKey(x => x.Id);

            builder.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(x => x.RequestedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(x => x.FulfilledByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
