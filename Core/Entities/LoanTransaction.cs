using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystemLMS.Core.Entities
{
    public class LoanTransaction
    {
        public DateTime DueDate { get; set; }

        public DateTime? ReturnDate { get; set; }

        public int LoanId { get; set; }
        public Loan Loan { get; set; } = null!;

        public int BookId { get; set; }
        public Book Book { get; set; } = null!;

        public int MemberId { get; set; }
        public Member Member { get; set; } = null!; 


    }
}
