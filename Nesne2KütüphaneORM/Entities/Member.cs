using System;
using System.Collections.Generic;
using System.Text;

namespace Nesne2KütüphaneORM.Entities
{
    public class Member
    {
        public int MemberId { get; set; }
        public string FullName { get; set; }
        public string IdentityNumber { get; set; } // TC Kimlik
        public string Phone { get; set; }
        public DateTime RegistrationDate { get; set; } = DateTime.Now;
        public virtual ICollection<Loan> Loans { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
