using LibraryManagementSystemLMS.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystemLMS.Infrastructure.Data.Configurations
{
    public class AuthorConfigurations : IEntityTypeConfiguration<Author>
    {
        public void Configure(EntityTypeBuilder<Author> builder)
        {
            builder.Property(a => a.FirstName)
                .HasColumnType("varchar")
                .HasMaxLength(20);
            builder.Property(a => a.LastName)
                .HasColumnType("varchar")
                .HasMaxLength(20);
        }
    }
}
