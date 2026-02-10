using Nesne2KütüphaneORM.Data;
using Nesne2KütüphaneORM.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Nesne2KütüphaneORM.Forms
{
    public partial class SetupForm : Form
    {
        public SetupForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 1. Şifre Kontrolü
            if (txtSifre.Text != txtSifreTekrar.Text)
            {
                MessageBox.Show("Şifreler uyuşmuyor!");
                return;
            }

            // 2. Boş Alan Kontrolü (Ad ve Soyad da boş olmamalı artık)
            if (string.IsNullOrWhiteSpace(txtKullaniciAdi.Text) ||
                string.IsNullOrWhiteSpace(txtSifre.Text) ||
                string.IsNullOrWhiteSpace(txtAd.Text) ||
                string.IsNullOrWhiteSpace(txtSoyad.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.");
                return;
            }

            using (var db = new LibraryContext())
            {
                // 3. Verileri Kaydetme (Artık Ad ve Soyad'ı da alıyoruz)
                var admin = new AdminUser
                {
                    FirstName = txtAd.Text,    // Formdan gelen Ad
                    LastName = txtSoyad.Text,  // Formdan gelen Soyad
                    Username = txtKullaniciAdi.Text,
                    Password = txtSifre.Text
                };

                db.AdminUsers.Add(admin);
                db.SaveChanges();

                MessageBox.Show("Kurulum ve Yönetici kaydı başarıyla tamamlandı!");

                // Uygulamayı yeniden başlat (Login ekranı gelsin diye)
                Application.Restart();
            }
        }
    }
}
