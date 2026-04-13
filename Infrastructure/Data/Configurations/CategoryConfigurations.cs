using LibraryManagementSystemLMS.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagementSystemLMS.Infrastructure.Data.Configurations
{
    public class CategoryConfigurations : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
           builder.Property(c => c.Title)
                .HasColumnType("varchar")
                .HasMaxLength(50);
            builder.Property(c => c.Description)
                .HasColumnType("varchar")
                .HasMaxLength(100);
        }
    }
}
