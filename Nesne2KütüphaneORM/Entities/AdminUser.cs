using System;
using System.Collections.Generic;
using System.Text;

namespace Nesne2KütüphaneORM.Entities
{
    public class AdminUser
    {
        public int AdminUserId { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string FirstName { get; set; } // Ad için
        public string LastName { get; set; }  // Soyad için
    }
}
