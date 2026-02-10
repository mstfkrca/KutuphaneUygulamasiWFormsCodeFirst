using System;
using System.Collections.Generic;
using System.Text;

namespace Nesne2KütüphaneORM.Entities
{
    public class Loan
    {
        public int LoanId { get; set; }
        public int BookId { get; set; }
        public virtual Book Book { get; set; }
        public int MemberId { get; set; }
        public virtual Member Member { get; set; }

        public DateTime IssueDate { get; set; }   // Veriliş
        public DateTime DueDate { get; set; }     // Son Teslim
        public DateTime? ReturnDate { get; set; } // İade (Boşsa gelmedi)

        public bool IsExtended { get; set; } = false; // Süre uzatıldı mı?
        public decimal FineAmount { get; set; } = 0;  // Ceza
    }
}
