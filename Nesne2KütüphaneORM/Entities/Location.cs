using System;
using System.Collections.Generic;
using System.Text;

namespace Nesne2KütüphaneORM.Entities
{
    public class Location
    {
        public int LocationId { get; set; }
        public string CabinetCode { get; set; } // Dolap Kodu (A1)
        public string ShelfCode { get; set; }   // Raf Kodu (R3)

        public virtual ICollection<Book> Books { get; set; }
    }
}
