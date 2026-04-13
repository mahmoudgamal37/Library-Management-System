using LibraryManagementSystemLMS.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace LibraryManagementSystemLMS.Infrastructure.Data.Configurations
{
    public class MemberConfigurations : IEntityTypeConfiguration<Member>
    {
        public void Configure(EntityTypeBuilder<Member> builder)
        {
            builder.Property(m => m.Name)
                    .HasColumnType("varchar")
                    .HasMaxLength(50);
    
                builder.Property(m => m.Email)
                    .HasColumnType("varchar")
                    .HasMaxLength(100);

            builder.ToTable(m =>
            m.HasCheckConstraint("CK_Member_PhoneNumber", "PhoneNumber Like '01[0125][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'"));

            builder.Property(m => m.Address)
                .HasColumnType("varchar")
                .HasMaxLength(100);

            builder.Property(m=> m.MembershipDate)
            .HasDefaultValueSql("GETDATE()");

            builder.Property(m => m.Status)
                .HasConversion<string>();



        }
    }
}
