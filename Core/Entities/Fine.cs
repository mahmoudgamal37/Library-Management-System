using LibraryManagementSystemLMS.Core.Enums;
using System.ComponentModel.DataAnnotations.Schema;
namespace LibraryManagementSystemLMS.Core.Entities
{
    public class Fine
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public DateTime IssuedDate { get; set; }
        public DateTime? PaidDate { get; set; }
         public FineStatus Status  { get; set; }

        public int LoanId { get; set; }
        [ForeignKey(nameof(LoanId))]
        [InverseProperty(nameof(Loan.Fine))]
        public Loan Loan { get; set; } = null!;


    }
}
