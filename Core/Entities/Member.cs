using LibraryManagementSystemLMS.Core.Enums;
namespace LibraryManagementSystemLMS.Core.Entities
{
    public class Member
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string PhoneNumber { get; set; } = null!;

        public string Address { get; set; } = null!;

        public DateTime MembershipDate { get; set; }

        public MemberStatus Status { get; set; }

        public ICollection<LoanTransaction> LoanTransactions { get; set; } = new HashSet<LoanTransaction>();
    }
}
