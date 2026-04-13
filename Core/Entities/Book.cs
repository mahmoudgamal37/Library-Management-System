using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementSystemLMS.Core.Entities
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;

        public decimal Price { get; set; }

        public int PublicationYear { get; set; }

        public int AvailableCopies { get; set; }

        public int TotalCopies { get; set; }
        #region Author Relationship

        public int AuthorId { get; set; }
        [ForeignKey(nameof(AuthorId))]
        [InverseProperty(nameof(Author.Books))]
        public Author Author { get; set; } = null!;
        #endregion

        #region Category Relationship

        public int CategoryId { get; set; }

        [ForeignKey(nameof(CategoryId))]
        [InverseProperty(nameof(Category.Books))]
        public Category Category { get; set; } = null!; 
        #endregion


        public ICollection<LoanTransaction> LoanTransactions { get; set; } = new HashSet<LoanTransaction>();

    }
}
