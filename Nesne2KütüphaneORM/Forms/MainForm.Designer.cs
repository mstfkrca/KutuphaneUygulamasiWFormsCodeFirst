namespace Nesne2KütüphaneORM.Forms
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabControl1 = new TabControl();
            tabEmanet = new TabPage();
            btnSureUzat = new Button();
            btnIadeAl = new Button();
            btnEmanetVer = new Button();
            dgvEmanetler = new DataGridView();
            dgvKitaplarSecim = new DataGridView();
            dgvUyelerSecim = new DataGridView();
            tabKitaplar = new TabPage();
            dgvKitapListesi = new DataGridView();
            groupBox1 = new GroupBox();
            txtKitapAra = new TextBox();
            cmbDolap = new ComboBox();
            cmbYayinevi = new ComboBox();
            cmbKategori = new ComboBox();
            btnKitapKaydet = new Button();
            cmbYazar = new ComboBox();
            txtISBN = new TextBox();
            txtKitapAd = new TextBox();
            tabUyeler = new TabPage();
            dgvUyeListesi = new DataGridView();
            btnUyeEkle = new Button();
            txtTel = new TextBox();
            txtTC = new TextBox();
            txtUyeAdSoyad = new TextBox();
            tabIstatistik = new TabPage();
            lblEnCokOkuyan = new Label();
            lblAktifEmanet = new Label();
            lblToplamKitap = new Label();
            tabControl1.SuspendLayout();
            tabEmanet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEmanetler).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvKitaplarSecim).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvUyelerSecim).BeginInit();
            tabKitaplar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKitapListesi).BeginInit();
            groupBox1.SuspendLayout();
            tabUyeler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUyeListesi).BeginInit();
            tabIstatistik.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabEmanet);
            tabControl1.Controls.Add(tabKitaplar);
            tabControl1.Controls.Add(tabUyeler);
            tabControl1.Controls.Add(tabIstatistik);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1313, 780);
            tabControl1.TabIndex = 0;
            tabControl1.SelectedIndexChanged += tabControl1_SelectedIndexChanged;
            // 
            // tabEmanet
            // 
            tabEmanet.Controls.Add(btnSureUzat);
            tabEmanet.Controls.Add(btnIadeAl);
            tabEmanet.Controls.Add(btnEmanetVer);
            tabEmanet.Controls.Add(dgvEmanetler);
            tabEmanet.Controls.Add(dgvKitaplarSecim);
            tabEmanet.Controls.Add(dgvUyelerSecim);
            tabEmanet.Location = new Point(4, 29);
            tabEmanet.Name = "tabEmanet";
            tabEmanet.Padding = new Padding(3);
            tabEmanet.Size = new Size(1305, 747);
            tabEmanet.TabIndex = 0;
            tabEmanet.Text = "Emanet İşlemleri";
            tabEmanet.UseVisualStyleBackColor = true;
            // 
            // btnSureUzat
            // 
            btnSureUzat.Location = new Point(529, 564);
            btnSureUzat.Name = "btnSureUzat";
            btnSureUzat.Size = new Size(94, 29);
            btnSureUzat.TabIndex = 5;
            btnSureUzat.Text = "button3";
            btnSureUzat.UseVisualStyleBackColor = true;
            btnSureUzat.Click += btnSureUzat_Click;
            // 
            // btnIadeAl
            // 
            btnIadeAl.Location = new Point(531, 366);
            btnIadeAl.Name = "btnIadeAl";
            btnIadeAl.Size = new Size(94, 29);
            btnIadeAl.TabIndex = 4;
            btnIadeAl.Text = "button2";
            btnIadeAl.UseVisualStyleBackColor = true;
            btnIadeAl.Click += btnIadeAl_Click;
            // 
            // btnEmanetVer
            // 
            btnEmanetVer.Location = new Point(497, 143);
            btnEmanetVer.Name = "btnEmanetVer";
            btnEmanetVer.Size = new Size(94, 29);
            btnEmanetVer.TabIndex = 3;
            btnEmanetVer.Text = "button1";
            btnEmanetVer.UseVisualStyleBackColor = true;
            btnEmanetVer.Click += btnEmanetVer_Click;
            // 
            // dgvEmanetler
            // 
            dgvEmanetler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEmanetler.Location = new Point(87, 497);
            dgvEmanetler.Name = "dgvEmanetler";
            dgvEmanetler.RowHeadersWidth = 51;
            dgvEmanetler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEmanetler.Size = new Size(300, 188);
            dgvEmanetler.TabIndex = 2;
            // 
            // dgvKitaplarSecim
            // 
            dgvKitaplarSecim.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKitaplarSecim.Location = new Point(87, 280);
            dgvKitaplarSecim.Name = "dgvKitaplarSecim";
            dgvKitaplarSecim.RowHeadersWidth = 51;
            dgvKitaplarSecim.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKitaplarSecim.Size = new Size(300, 188);
            dgvKitaplarSecim.TabIndex = 1;
            // 
            // dgvUyelerSecim
            // 
            dgvUyelerSecim.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUyelerSecim.Location = new Point(70, 54);
            dgvUyelerSecim.Name = "dgvUyelerSecim";
            dgvUyelerSecim.RowHeadersWidth = 51;
            dgvUyelerSecim.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUyelerSecim.Size = new Size(300, 188);
            dgvUyelerSecim.TabIndex = 0;
            // 
            // tabKitaplar
            // 
            tabKitaplar.Controls.Add(dgvKitapListesi);
            tabKitaplar.Controls.Add(groupBox1);
            tabKitaplar.Location = new Point(4, 29);
            tabKitaplar.Name = "tabKitaplar";
            tabKitaplar.Padding = new Padding(3);
            tabKitaplar.Size = new Size(1305, 747);
            tabKitaplar.TabIndex = 1;
            tabKitaplar.Text = "Kitap Yönetimi";
            tabKitaplar.UseVisualStyleBackColor = true;
            tabKitaplar.Click += tabKitaplar_Click;
            // 
            // dgvKitapListesi
            // 
            dgvKitapListesi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKitapListesi.Location = new Point(500, 37);
            dgvKitapListesi.Name = "dgvKitapListesi";
            dgvKitapListesi.RowHeadersWidth = 51;
            dgvKitapListesi.Size = new Size(300, 228);
            dgvKitapListesi.TabIndex = 1;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtKitapAra);
            groupBox1.Controls.Add(cmbDolap);
            groupBox1.Controls.Add(cmbYayinevi);
            groupBox1.Controls.Add(cmbKategori);
            groupBox1.Controls.Add(btnKitapKaydet);
            groupBox1.Controls.Add(cmbYazar);
            groupBox1.Controls.Add(txtISBN);
            groupBox1.Controls.Add(txtKitapAd);
            groupBox1.Location = new Point(26, 37);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(384, 452);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Kitap Bilgileri";
            // 
            // txtKitapAra
            // 
            txtKitapAra.Location = new Point(44, 342);
            txtKitapAra.Name = "txtKitapAra";
            txtKitapAra.Size = new Size(125, 27);
            txtKitapAra.TabIndex = 7;
            // 
            // cmbDolap
            // 
            cmbDolap.FormattingEnabled = true;
            cmbDolap.Location = new Point(44, 286);
            cmbDolap.Name = "cmbDolap";
            cmbDolap.Size = new Size(151, 28);
            cmbDolap.TabIndex = 6;
            // 
            // cmbYayinevi
            // 
            cmbYayinevi.FormattingEnabled = true;
            cmbYayinevi.Location = new Point(44, 236);
            cmbYayinevi.Name = "cmbYayinevi";
            cmbYayinevi.Size = new Size(151, 28);
            cmbYayinevi.TabIndex = 5;
            // 
            // cmbKategori
            // 
            cmbKategori.FormattingEnabled = true;
            cmbKategori.Location = new Point(44, 188);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Size = new Size(151, 28);
            cmbKategori.TabIndex = 4;
            // 
            // btnKitapKaydet
            // 
            btnKitapKaydet.Location = new Point(205, 141);
            btnKitapKaydet.Name = "btnKitapKaydet";
            btnKitapKaydet.Size = new Size(155, 29);
            btnKitapKaydet.TabIndex = 3;
            btnKitapKaydet.Text = "Kitabı Kaydet";
            btnKitapKaydet.UseVisualStyleBackColor = true;
            btnKitapKaydet.Click += btnKitapKaydet_Click;
            // 
            // cmbYazar
            // 
            cmbYazar.FormattingEnabled = true;
            cmbYazar.Location = new Point(44, 142);
            cmbYazar.Name = "cmbYazar";
            cmbYazar.Size = new Size(151, 28);
            cmbYazar.TabIndex = 2;
            // 
            // txtISBN
            // 
            txtISBN.Location = new Point(44, 95);
            txtISBN.Name = "txtISBN";
            txtISBN.Size = new Size(125, 27);
            txtISBN.TabIndex = 1;
            // 
            // txtKitapAd
            // 
            txtKitapAd.Location = new Point(44, 49);
            txtKitapAd.Name = "txtKitapAd";
            txtKitapAd.Size = new Size(125, 27);
            txtKitapAd.TabIndex = 0;
            // 
            // tabUyeler
            // 
            tabUyeler.Controls.Add(dgvUyeListesi);
            tabUyeler.Controls.Add(btnUyeEkle);
            tabUyeler.Controls.Add(txtTel);
            tabUyeler.Controls.Add(txtTC);
            tabUyeler.Controls.Add(txtUyeAdSoyad);
            tabUyeler.Location = new Point(4, 29);
            tabUyeler.Name = "tabUyeler";
            tabUyeler.Size = new Size(1305, 747);
            tabUyeler.TabIndex = 2;
            tabUyeler.Text = "Üye Yönetimi";
            tabUyeler.UseVisualStyleBackColor = true;
            tabUyeler.Click += tabUyeler_Click;
            // 
            // dgvUyeListesi
            // 
            dgvUyeListesi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUyeListesi.Location = new Point(232, 414);
            dgvUyeListesi.Name = "dgvUyeListesi";
            dgvUyeListesi.RowHeadersWidth = 51;
            dgvUyeListesi.Size = new Size(300, 188);
            dgvUyeListesi.TabIndex = 4;
            // 
            // btnUyeEkle
            // 
            btnUyeEkle.Location = new Point(465, 268);
            btnUyeEkle.Name = "btnUyeEkle";
            btnUyeEkle.Size = new Size(94, 29);
            btnUyeEkle.TabIndex = 3;
            btnUyeEkle.Text = "button1";
            btnUyeEkle.UseVisualStyleBackColor = true;
            btnUyeEkle.Click += btnUyeEkle_Click;
            // 
            // txtTel
            // 
            txtTel.Location = new Point(182, 240);
            txtTel.Name = "txtTel";
            txtTel.Size = new Size(125, 27);
            txtTel.TabIndex = 2;
            // 
            // txtTC
            // 
            txtTC.Location = new Point(168, 191);
            txtTC.Name = "txtTC";
            txtTC.Size = new Size(125, 27);
            txtTC.TabIndex = 1;
            // 
            // txtUyeAdSoyad
            // 
            txtUyeAdSoyad.Location = new Point(159, 135);
            txtUyeAdSoyad.Name = "txtUyeAdSoyad";
            txtUyeAdSoyad.Size = new Size(125, 27);
            txtUyeAdSoyad.TabIndex = 0;
            // 
            // tabIstatistik
            // 
            tabIstatistik.Controls.Add(lblEnCokOkuyan);
            tabIstatistik.Controls.Add(lblAktifEmanet);
            tabIstatistik.Controls.Add(lblToplamKitap);
            tabIstatistik.Location = new Point(4, 29);
            tabIstatistik.Name = "tabIstatistik";
            tabIstatistik.Size = new Size(1305, 747);
            tabIstatistik.TabIndex = 3;
            tabIstatistik.Text = "İstatistikler";
            tabIstatistik.UseVisualStyleBackColor = true;
            tabIstatistik.Click += tabIstatistik_Click;
            // 
            // lblEnCokOkuyan
            // 
            lblEnCokOkuyan.AutoSize = true;
            lblEnCokOkuyan.Location = new Point(133, 327);
            lblEnCokOkuyan.Name = "lblEnCokOkuyan";
            lblEnCokOkuyan.Size = new Size(50, 20);
            lblEnCokOkuyan.TabIndex = 2;
            lblEnCokOkuyan.Text = "label3";
            // 
            // lblAktifEmanet
            // 
            lblAktifEmanet.AutoSize = true;
            lblAktifEmanet.Location = new Point(97, 230);
            lblAktifEmanet.Name = "lblAktifEmanet";
            lblAktifEmanet.Size = new Size(50, 20);
            lblAktifEmanet.TabIndex = 1;
            lblAktifEmanet.Text = "label2";
            // 
            // lblToplamKitap
            // 
            lblToplamKitap.AutoSize = true;
            lblToplamKitap.Location = new Point(107, 137);
            lblToplamKitap.Name = "lblToplamKitap";
            lblToplamKitap.Size = new Size(50, 20);
            lblToplamKitap.TabIndex = 0;
            lblToplamKitap.Text = "label1";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1313, 780);
            Controls.Add(tabControl1);
            Name = "MainForm";
            Text = "MainForm";
            Load += MainForm_Load;
            tabControl1.ResumeLayout(false);
            tabEmanet.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvEmanetler).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvKitaplarSecim).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvUyelerSecim).EndInit();
            tabKitaplar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvKitapListesi).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            tabUyeler.ResumeLayout(false);
            tabUyeler.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUyeListesi).EndInit();
            tabIstatistik.ResumeLayout(false);
            tabIstatistik.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabEmanet;
        private TabPage tabKitaplar;
        private TabPage tabUyeler;
        private TabPage tabIstatistik;
        private GroupBox groupBox1;
        private Button btnKitapKaydet;
        private ComboBox cmbYazar;
        private TextBox txtISBN;
        private TextBox txtKitapAd;
        private DataGridView dgvKitapListesi;
        private TextBox txtKitapAra;
        private ComboBox cmbDolap;
        private ComboBox cmbYayinevi;
        private ComboBox cmbKategori;
        private DataGridView dgvEmanetler;
        private DataGridView dgvKitaplarSecim;
        private DataGridView dgvUyelerSecim;
        private DataGridView dgvUyeListesi;
        private Button btnUyeEkle;
        private TextBox txtTel;
        private TextBox txtTC;
        private TextBox txtUyeAdSoyad;
        private Button btnSureUzat;
        private Button btnIadeAl;
        private Button btnEmanetVer;
        private Label lblEnCokOkuyan;
        private Label lblAktifEmanet;
        private Label lblToplamKitap;
    }
}