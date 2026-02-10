using Nesne2KütüphaneORM.Data;
using Nesne2KütüphaneORM.Forms;

namespace Nesne2KütüphaneORM
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            using (var db = new LibraryContext())
            {
                // Veritabanında kayıtlı Admin var mı?
                bool isSetupDone = db.AdminUsers.Any();

                if (!isSetupDone)
                {
                    // Hiç kullanıcı yok, Kurulum Ekranını aç
                    Application.Run(new SetupForm());
                }
                else
                {
                    // Kullanıcı var, Login Ekranını aç
                    Application.Run(new LoginForm());
                }
            }
        }
        }
}