using System;
using System.Collections.Generic;
using System.Text;

namespace Nesne2KütüphaneORM.Entities
{
    public class Book
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public string ISBN { get; set; }
        public bool IsDeleted { get; set; } = false; // Silindi mi?
        public bool IsAvailable { get; set; } = true; // Rafta mı?

        // İlişkiler
        public int AuthorId { get; set; }
        public virtual Author Author { get; set; }
        public int PublisherId { get; set; }
        public virtual Publisher Publisher { get; set; }
        public int CategoryId { get; set; }
        public virtual Category Category { get; set; }
        public int LocationId { get; set; }
        public virtual Location Location { get; set; }
    }
}
