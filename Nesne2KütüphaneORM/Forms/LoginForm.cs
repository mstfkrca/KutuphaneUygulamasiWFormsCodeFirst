using Nesne2KütüphaneORM.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Nesne2KütüphaneORM.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            using (var db = new LibraryContext())
            {
                // Veritabanında bu kullanıcı adı ve şifre var mı?
                var user = db.AdminUsers.FirstOrDefault(x => x.Username == txtUser.Text && x.Password == txtPass.Text);

                if (user != null)
                {
                    // Giriş Başarılı -> Ana Formu (MainForm) aç
                    Forms.MainForm anaForm = new Forms.MainForm();
                    this.Hide(); // Login formunu gizle
                    anaForm.ShowDialog(); // Ana formu göster
                    this.Close(); // Ana form kapanınca uygulamayı tamamen kapat
                }
                else
                {
                    MessageBox.Show("Hatalı Kullanıcı Adı veya Şifre!");
                }
            }
        }
    }
}
