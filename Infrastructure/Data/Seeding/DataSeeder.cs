using LibraryManagementSystemLMS.Core.Entities;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace LibraryManagementSystemLMS.Infrastructure.Data.Seeding
{
    public class DataSeeder
    {

        private readonly LibraryDbContext _context;
        public DataSeeder(LibraryDbContext context)
        {
            _context = context;
        }


        public void SeedAll()
        {
            try
            {
                var memberSeeded = SeedFromJson<Member>(_context, "members.json");
                var authorSeeded = SeedFromJson<Author>(_context, "authors.json");
                var categorySeeded = SeedFromJson<Category>(_context, "categories.json");
                if (!memberSeeded || !authorSeeded || !categorySeeded)
                {
                    Console.WriteLine("Seeding failed for one or more entities.");
                    return;
                }
                _context.SaveChanges();

                var bookSeeded = SeedFromJson<Book>(_context, "books.json");
                if (!bookSeeded)
                {
                    Console.WriteLine("Seeding failed for books.");
                    return;
                }
                _context.SaveChanges();
                Console.WriteLine("Seeding completed successfully.");
            }
            catch (Exception ex)
            {

                Console.WriteLine($"Error during seeding: {ex.Message}");

            }
        }

        public static bool SeedFromJson<T>(LibraryDbContext context, string fileName) where T : class
        {
            try
            {
                // 1- Check if there are already members in the database
                if (context.Set<T>().Any())
                {
                    Console.WriteLine($"{typeof(T).Name} already exist. Skipping seeding.");
                    return true; // Return true since seeding is not needed
                }

                var filePath = Path.Combine(AppContext.BaseDirectory, "Files", fileName);
                // 2- Check if the file exists
                if (!File.Exists(filePath))
                {
                    Console.WriteLine($"File not found: {filePath}");
                    return false; // Return false since seeding cannot proceed
                }

                var jsonData = File.ReadAllText(filePath);
                // 3- Check if the JSON data is not empty or whitespace
                if (string.IsNullOrWhiteSpace(jsonData))
                {
                    Console.WriteLine("JSON data is empty or whitespace.");
                    return false; // Return false since seeding cannot proceed
                }

                var entities = JsonSerializer.Deserialize<List<T>>(jsonData,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true,
                        Converters = { new JsonStringEnumConverter() }
                    }
                     );

                // 4- Check if deserialization was successful and we have entities to add
                if (entities == null || !entities.Any())
                {
                    Console.WriteLine("No entities found in the JSON data.");
                    return false; // Return false since seeding cannot proceed
                }

                context.Set<T>().AddRange(entities);
                return true; // Return true if at least one record was added

            }


            catch (Exception ex)
            {
                Console.WriteLine($"Error seeding {typeof(T).Name}: {ex.Message}");

                return false;
            }
        }
    }
}
