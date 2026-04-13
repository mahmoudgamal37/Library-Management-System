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
    internal class LoanTransactionConfiguration : IEntityTypeConfiguration<LoanTransaction>
    {
        public void Configure(EntityTypeBuilder<LoanTransaction> builder)
        {
            builder.HasKey(lt => new { lt.LoanId, lt.BookId, lt.MemberId });

            builder.HasOne(lt => lt.Member)
                .WithMany(m => m.LoanTransactions)
                .HasForeignKey(lt => lt.MemberId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(lt => lt.Book)
                .WithMany(b => b.LoanTransactions)
                .HasForeignKey(lt => lt.BookId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(lt => lt.Loan)
                .WithMany(l => l.LoanTransactions)
                .HasForeignKey(lt => lt.LoanId)
                .OnDelete(DeleteBehavior.Cascade);


        }
    }
}
