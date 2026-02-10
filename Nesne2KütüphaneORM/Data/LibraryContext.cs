using Microsoft.EntityFrameworkCore;
using Nesne2KütüphaneORM.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nesne2KütüphaneORM.Data
{
    internal class LibraryContext : DbContext
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Publisher> Publishers { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Loan> Loans { get; set; }
        public DbSet<AdminUser> AdminUsers { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // BURAYI KENDİ BİLGİSAYARINA GÖRE GÜNCELLE
            // Server=. demek yerel SQL server demektir.
            optionsBuilder.UseSqlServer("Server=.\\SQLEXPRESS;Database=LibraryAutoDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}
