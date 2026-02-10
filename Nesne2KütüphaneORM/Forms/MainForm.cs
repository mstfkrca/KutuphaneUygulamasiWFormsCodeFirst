using Microsoft.EntityFrameworkCore; // Include işlemleri için şart
using Nesne2KütüphaneORM.Data;
using Nesne2KütüphaneORM.Entities;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Nesne2KütüphaneORM.Forms
{
    public partial class MainForm : Form
    {
        // Global Veritabanı Bağlantısı
        LibraryContext db = new LibraryContext();

        public MainForm()
        {
            InitializeComponent();
        }

        // ---------------------------------------------------------
        // 1. FORM YÜKLENİRKEN ÇALIŞACAK KODLAR
        // ---------------------------------------------------------
        private void MainForm_Load(object sender, EventArgs e)
        {
            // Form açıldığında varsayılan olarak verileri doldur
            VerileriYukle();
            ComboBoxlariDoldur();
        }

        // Tüm listeleri yenileme metodu (Tek bir yerden yönetmek için)
        private void VerileriYukle()
        {
            KitaplariListele();
            UyeleriListele();
            EmanetleriListele();
            MusaitKitaplariGetir();
            IstatistikleriGuncelle();
        }

        // ---------------------------------------------------------
        // 2. YARDIMCI METOTLAR (Combo ve Grid Doldurma)
        // ---------------------------------------------------------
        private void ComboBoxlariDoldur()
        {
            // Eğer veritabanında hiç veri yoksa hata vermesin diye try-catch veya kontrol eklenebilir
            if (!db.Authors.Any()) return;

            // Yazarlar
            cmbYazar.DataSource = db.Authors.ToList();
            cmbYazar.DisplayMember = "FullName";
            cmbYazar.ValueMember = "AuthorId";

            // Kategoriler
            cmbKategori.DataSource = db.Categories.ToList();
            cmbKategori.DisplayMember = "Name";
            cmbKategori.ValueMember = "CategoryId";

            // Yayınevleri
            cmbYayinevi.DataSource = db.Publishers.ToList();
            cmbYayinevi.DisplayMember = "Name";
            cmbYayinevi.ValueMember = "PublisherId";

            // Dolaplar (Anonim tip ile birleştirilmiş isim)
            var dolaplar = db.Locations
                .Select(x => new { x.LocationId, Yer = x.CabinetCode + " - " + x.ShelfCode })
                .ToList();
            cmbDolap.DataSource = dolaplar;
            cmbDolap.DisplayMember = "Yer";
            cmbDolap.ValueMember = "LocationId";
        }

        // KİTAPLARI LİSTELE
        private void KitaplariListele()
        {
            var kitaplar = db.Books
                .Where(x => !x.IsDeleted)
                .Include(x => x.Author)
                .Include(x => x.Category)
                .Select(x => new
                {
                    ID = x.BookId,
                    KitapAdi = x.Title,
                    ISBN = x.ISBN,
                    Yazar = x.Author.FullName,
                    Kategori = x.Category.Name,
                    Durum = x.IsAvailable ? "Rafta" : "Emanette"
                }).ToList();

            // Eğer formda bu grid varsa doldur
            if (dgvKitapListesi != null) dgvKitapListesi.DataSource = kitaplar;
        }

        // ÜYELERİ LİSTELE
        private void UyeleriListele()
        {
            var uyeler = db.Members
                .Select(x => new
                {
                    ID = x.MemberId,
                    AdSoyad = x.FullName,
                    TC = x.IdentityNumber,
                    Telefon = x.Phone,
                    KayitTarihi = x.RegistrationDate
                }).ToList();

            // Üye Yönetimi sekmesindeki liste
            if (dgvUyeListesi != null) dgvUyeListesi.DataSource = uyeler;

            // Emanet sekmesindeki seçim listesi
            if (dgvUyelerSecim != null) dgvUyelerSecim.DataSource = uyeler;
        }

        // MÜSAİT KİTAPLARI GETİR (Emanet Sekmesi İçin)
        private void MusaitKitaplariGetir()
        {
            var musaitler = db.Books
                .Where(x => x.IsAvailable && !x.IsDeleted)
                .Select(x => new
                {
                    ID = x.BookId,
                    Kitap = x.Title,
                    Yazar = x.Author.FullName
                }).ToList();

            if (dgvKitaplarSecim != null) dgvKitaplarSecim.DataSource = musaitler;
        }

        // AKTİF EMANETLERİ LİSTELE
        private void EmanetleriListele()
        {
            var emanetler = db.Loans
                .Include(x => x.Book)
                .Include(x => x.Member)
                .Where(x => x.ReturnDate == null) // Henüz dönmeyenler
                .Select(x => new
                {
                    LoanId = x.LoanId,
                    Kitap = x.Book.Title,
                    Uye = x.Member.FullName,
                    VerilisTarihi = x.IssueDate,
                    SonTeslim = x.DueDate,
                    // Veritabanı tarafında DateDiff fonksiyonu
                    KalanGun = EF.Functions.DateDiffDay(DateTime.Now, x.DueDate)
                }).ToList();

            if (dgvEmanetler != null) dgvEmanetler.DataSource = emanetler;
        }

        // İSTATİSTİKLER
        private void IstatistikleriGuncelle()
        {
            try
            {
                // Label isimleriniz lblToplamKitap vb. olmalı
                if (lblToplamKitap != null)
                    lblToplamKitap.Text = "Toplam Kitap: " + db.Books.Count(x => !x.IsDeleted);

                if (lblAktifEmanet != null)
                    lblAktifEmanet.Text = "Emanetteki Kitaplar: " + db.Loans.Count(x => x.ReturnDate == null);

                var bestReader = db.Loans
                    .GroupBy(x => x.Member.FullName)
                    .OrderByDescending(g => g.Count())
                    .Select(g => g.Key)
                    .FirstOrDefault();

                if (lblEnCokOkuyan != null)
                    lblEnCokOkuyan.Text = "Ayın Okuyucusu: " + (bestReader ?? "-");
            }
            catch { }
        }

        // ---------------------------------------------------------
        // 3. TAB CONTROL GEÇİŞ MANTIĞI (En Önemli Kısım)
        // ---------------------------------------------------------
        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Kullanıcı sekme değiştirdiğinde veriler yenilensin
            if (tabControl1.SelectedTab.Name == "tabKitaplar")
            {
                KitaplariListele();
            }
            else if (tabControl1.SelectedTab.Name == "tabUyeler")
            {
                UyeleriListele();
            }
            else if (tabControl1.SelectedTab.Name == "tabEmanet")
            {
                EmanetleriListele();
                MusaitKitaplariGetir();
                UyeleriListele(); // Üye listesini de tazeleyelim
            }
            else if (tabControl1.SelectedTab.Name == "tabIstatistik")
            {
                IstatistikleriGuncelle();
            }
        }

        // ---------------------------------------------------------
        // 4. BUTON OLAYLARI (KAYDET, SİL, EMANET VER vb.)
        // ---------------------------------------------------------

        // Kitap Kaydet Butonu
        private void btnKitapKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKitapAd.Text))
            {
                MessageBox.Show("Kitap adı giriniz.");
                return;
            }

            try
            {
                var kitap = new Book
                {
                    Title = txtKitapAd.Text,
                    ISBN = txtISBN.Text,
                    IsAvailable = true,
                    IsDeleted = false,
                    AuthorId = (int)cmbYazar.SelectedValue,
                    CategoryId = (int)cmbKategori.SelectedValue,
                    PublisherId = (int)cmbYayinevi.SelectedValue,
                    LocationId = (int)cmbDolap.SelectedValue
                };

                db.Books.Add(kitap);
                db.SaveChanges();
                MessageBox.Show("Kitap Eklendi!");

                // Temizlik
                txtKitapAd.Clear(); txtISBN.Clear();
                KitaplariListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        // Üye Ekle Butonu
        private void btnUyeEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUyeAdSoyad.Text)) return;

            var uye = new Member
            {
                FullName = txtUyeAdSoyad.Text,
                IdentityNumber = txtTC.Text,
                Phone = txtTel.Text,
                RegistrationDate = DateTime.Now,
                IsActive = true
            };

            db.Members.Add(uye);
            db.SaveChanges();
            MessageBox.Show("Üye Eklendi.");

            txtUyeAdSoyad.Clear(); txtTC.Clear(); txtTel.Clear();
            UyeleriListele();
        }

        // Emanet Ver Butonu
        private void btnEmanetVer_Click(object sender, EventArgs e)
        {
            // Seçim kontrolü
            if (dgvUyelerSecim.SelectedRows.Count == 0 || dgvKitaplarSecim.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen listeden bir üye ve bir kitap seçiniz.");
                return;
            }

            // Seçilen ID'leri al
            int uyeId = Convert.ToInt32(dgvUyelerSecim.SelectedRows[0].Cells["ID"].Value);
            int kitapId = Convert.ToInt32(dgvKitaplarSecim.SelectedRows[0].Cells["ID"].Value);

            // Kural: Üyenin iade etmediği kitap var mı?
            bool borcuVar = db.Loans.Any(x => x.MemberId == uyeId && x.ReturnDate == null);
            if (borcuVar)
            {
                MessageBox.Show("Bu üyenin üzerinde zaten kitap var!");
                return;
            }

            var emanet = new Loan
            {
                MemberId = uyeId,
                BookId = kitapId,
                IssueDate = DateTime.Now,
                DueDate = DateTime.Now.AddMonths(1),
                IsExtended = false
            };

            // Kitabı 'Müsait Değil' yap
            var kitap = db.Books.Find(kitapId);
            kitap.IsAvailable = false;

            db.Loans.Add(emanet);
            db.SaveChanges();
            MessageBox.Show("Kitap emanet edildi.");

            // Listeleri güncelle
            VerileriYukle();
        }

        // İade Al Butonu
        private void btnIadeAl_Click(object sender, EventArgs e)
        {
            if (dgvEmanetler.SelectedRows.Count == 0) return;

            int loanId = Convert.ToInt32(dgvEmanetler.SelectedRows[0].Cells["LoanId"].Value);
            var loan = db.Loans.Include(x => x.Book).FirstOrDefault(x => x.LoanId == loanId);

            DateTime bugun = DateTime.Now;
            decimal ceza = 0;

            if (bugun > loan.DueDate)
            {
                int gecikme = (int)(bugun - loan.DueDate).TotalDays;
                if (gecikme > 0)
                {
                    ceza = gecikme * 1.0m; // Günlük 1 TL
                    MessageBox.Show($"Geç İade! {gecikme} gün gecikme.\nCeza Tutarı: {ceza} TL");
                }
            }

            loan.ReturnDate = bugun;
            loan.FineAmount = ceza;
            loan.Book.IsAvailable = true; // Kitap tekrar rafa döndü

            db.SaveChanges();
            MessageBox.Show("İade işlemi tamamlandı.");
            VerileriYukle();
        }

        // Süre Uzat Butonu
        private void btnSureUzat_Click(object sender, EventArgs e)
        {
            if (dgvEmanetler.SelectedRows.Count == 0) return;

            int loanId = Convert.ToInt32(dgvEmanetler.SelectedRows[0].Cells["LoanId"].Value);
            var loan = db.Loans.Find(loanId);

            if (loan.IsExtended)
            {
                MessageBox.Show("Bu kitap daha önce uzatılmış. Tekrar uzatılamaz.");
                return;
            }

            loan.DueDate = loan.DueDate.AddMonths(1);
            loan.IsExtended = true;
            db.SaveChanges();
            MessageBox.Show("Süre 1 ay uzatıldı.");
            EmanetleriListele();
        }

        // Arama Kutuları (Opsiyonel)
        private void txtKitapAra_TextChanged(object sender, EventArgs e)
        {
            // Bu metodu tasarımda txtKitapAra'nın TextChanged olayına bağlamalısınız
            if (!string.IsNullOrEmpty(txtKitapAra.Text))
            {
                var sonuc = db.Books
                    .Where(x => x.IsAvailable && x.Title.Contains(txtKitapAra.Text))
                    .Select(x => new { ID = x.BookId, Kitap = x.Title, Yazar = x.Author.FullName })
                    .ToList();
                dgvKitaplarSecim.DataSource = sonuc;
            }
            else
            {
                MusaitKitaplariGetir();
            }
        }

        // Gereksiz Click olayları (Sizin kodunuzda boş duruyordu, silebilirsiniz)
        private void tabKitaplar_Click(object sender, EventArgs e) { }
        private void tabUyeler_Click(object sender, EventArgs e) { }
        private void tabIstatistik_Click(object sender, EventArgs e) { }
    }
}