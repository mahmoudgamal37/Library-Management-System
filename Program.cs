using LibraryManagementSystemLMS.Infrastructure.Data;
using LibraryManagementSystemLMS.Infrastructure.Data.Seeding;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystemLMS
{
    internal class Program
    {
        static void Main(string[] args)
        {

            using var context = new LibraryDbContext();
            context.Database.Migrate();
            var seeder = new DataSeeder(context);
            seeder.SeedAll();


        }
    }
}
