using System;
using System.Collections.Generic;
using System.Text;

namespace Nesne2KütüphaneORM.Entities
{
    public class Author
    {
        public int AuthorId { get; set; }
        public string FullName { get; set; }
        public virtual ICollection<Book> Books { get; set; }
    }
}
