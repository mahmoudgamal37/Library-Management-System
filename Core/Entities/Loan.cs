using LibraryManagementSystemLMS.Core.Enums;
namespace LibraryManagementSystemLMS.Core.Entities
{
    public class Loan
    {
        public int Id { get; set; }
        public DateTime LoanDate { get; set; }

        public LoanStatus Status  { get; set; }

        public Fine Fine { get; set; } = null!;
        public ICollection<LoanTransaction> LoanTransactions { get; set; } = new HashSet<LoanTransaction>();
    }
}
