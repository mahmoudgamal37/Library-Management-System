using LibraryManagementSystemLMS.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagementSystemLMS.Infrastructure.Data.Configurations
{
    public class BookConfigurations : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.Property(b => b.Title)
                .HasColumnType("varchar")
                .HasMaxLength(50);

            builder.Property(b => b.Price)
                .HasPrecision(6,2);

            builder.ToTable(
                t => t.HasCheckConstraint("CK_Book_PublicationYear", "PublicationYear >= 1950 AND PublicationYear <= Year(GETDATE())")
                );

            builder.HasOne(b=> b.Author)
                .WithMany(a => a.Books)
                .HasForeignKey(b => b.AuthorId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(b => b.Category)
            .WithMany(c => c.Books)
            .HasForeignKey(b => b.CategoryId)
            .OnDelete(DeleteBehavior.Cascade);


        }
    }
}
