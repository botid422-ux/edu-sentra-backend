using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagement.Modules.v1.Schools.Models.Entities;

namespace SchoolManagement.Infrastructure.Persistence.Configurations.Schools
{
    public class GuardianRelationshipTypeConfiguration : IEntityTypeConfiguration<GuardianRelationshipType>
    {
        public void Configure(EntityTypeBuilder<GuardianRelationshipType> builder)
        {
            builder.ToTable("GuardianRelationshipTypes");

            builder.HasKey(x => x.Id);

            builder.HasOne<School>()
                .WithMany()
                .HasForeignKey(x => x.SchoolId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
