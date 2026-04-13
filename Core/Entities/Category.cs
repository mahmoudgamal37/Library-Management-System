namespace LibraryManagementSystemLMS.Core.Entities
{
    public class Category
    {

        public int Id { get; set; }
        public string Title { get; set; } = null!;

        public string Description { get; set; } = null!;

        public ICollection<Book> Books { get; set; } = new HashSet<Book>();

    }
}
