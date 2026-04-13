using LibraryManagementSystemLMS.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagementSystemLMS.Infrastructure.Data.Configurations
{
    internal class FineConfigurations : IEntityTypeConfiguration<Fine>
    {
        public void Configure(EntityTypeBuilder<Fine> builder)
        {
            builder.Property(f => f.Amount)
                .HasPrecision(6,2);
            builder.Property(f => f.Status)
                .HasConversion<string>();
            builder.Property(f => f.IssuedDate)
                .HasDefaultValueSql("GETDATE()");

            builder.HasOne(f => f.Loan)
                .WithOne(l => l.Fine)
                .HasForeignKey<Fine>(f => f.LoanId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
