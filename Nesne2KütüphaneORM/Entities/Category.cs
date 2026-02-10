using System;
using System.Collections.Generic;
using System.Text;

namespace Nesne2KütüphaneORM.Entities
{
    public class Category
    {
        public int CategoryId { get; set; }
        public string Name { get; set; }
        public virtual ICollection<Book> Books { get; set; }
    }
}
