using LibraryManagementSystemLMS.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagementSystemLMS.Infrastructure.Data.Configurations
{
    internal class LoanConfigurations : IEntityTypeConfiguration<Loan>
    {
        public void Configure(EntityTypeBuilder<Loan> builder)
        {
            builder.Property(l => l.LoanDate)
                .HasDefaultValueSql("GETDATE()");
            builder.Property(l => l.Status)
                .HasConversion<string>();
        }
    }
}
