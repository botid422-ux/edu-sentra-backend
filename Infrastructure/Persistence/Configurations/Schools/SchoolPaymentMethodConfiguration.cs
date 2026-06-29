using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagement.Modules.v1.Files.Models.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Entities;

namespace SchoolManagement.Infrastructure.Persistence.Configurations.Schools
{
    public class SchoolPaymentMethodConfiguration : IEntityTypeConfiguration<SchoolPaymentMethod>
    {
        public void Configure(EntityTypeBuilder<SchoolPaymentMethod> builder)
        {
            builder.ToTable("SchoolPaymentMethods");

            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.School)
                .WithMany()
                .HasForeignKey(x => x.SchoolId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.QrFile)
                .WithMany()
                .HasForeignKey(x => x.QrFileId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
