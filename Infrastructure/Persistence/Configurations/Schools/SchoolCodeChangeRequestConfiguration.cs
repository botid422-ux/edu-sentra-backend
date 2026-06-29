using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Entities;

namespace SchoolManagement.Infrastructure.Persistence.Configurations.Schools
{
    public class SchoolCodeChangeRequestConfiguration : IEntityTypeConfiguration<SchoolCodeChangeRequest>
    {
        public void Configure(EntityTypeBuilder<SchoolCodeChangeRequest> builder)
        {
            builder.ToTable("SchoolCodeChangeRequests");

            builder.HasKey(x => x.Id);

            builder.HasOne<School>()
                .WithMany()
                .HasForeignKey(x => x.SchoolId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(x => x.RequestedByUserId)
                .OnDelete(DeleteBehavior.Restrict   );

            builder.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(x => x.ReviewedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
