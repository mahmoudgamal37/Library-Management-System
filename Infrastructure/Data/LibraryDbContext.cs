using LibraryManagementSystemLMS.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystemLMS.Infrastructure.Data
{
    public class LibraryDbContext : DbContext
    {

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        { 
            optionsBuilder.UseSqlServer("Server=.;Database=LibraryDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(LibraryDbContext).Assembly);
        }


        public DbSet<Book> Books { get; set; }  = null!;

        public DbSet<Author> Authors { get; set; } = null!;

        public DbSet<Category> Categories { get; set; } = null!;

      
        public DbSet<Member> Members { get; set; } = null!;

        public DbSet<Loan> Loans { get; set; } = null!; 

        public DbSet<Fine> Fines { get; set; } = null!;




    }
}
