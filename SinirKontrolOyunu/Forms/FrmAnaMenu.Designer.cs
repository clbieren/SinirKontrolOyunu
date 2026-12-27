using System.Drawing;
using System.Windows.Forms;

namespace SinirKontrolOyunu.Forms
{
    partial class FrmAnaMenu
    {
        private System.ComponentModel.IContainer components = null;
        private MenuStrip menuAna;
        private ToolStripMenuItem menuOyun;
        private ToolStripMenuItem menuYeniSeviye1;
        private ToolStripMenuItem menuYeniSeviye2;
        private ToolStripMenuItem menuCikis;
        private ToolStripMenuItem menuRaporlar;
        private ToolStripMenuItem menuSkorTablosu;
        private ToolStripMenuItem menuIstatistikler;
        private ToolStripMenuItem menuYardim;
        private ToolStripMenuItem menuKurallar;
        private Panel pnlBaslik;
        private Label lblMarka;
        private Label lblHosgeldin;
        private Label lblAciklama;
        private Label lblVardiyaDurum;
        private Label lblModBaslik;
        private Panel pnlSeviye1;
        private Panel pnlSeviye1Vurgu;
        private Label lblSeviye1Numara;
        private Label lblSeviye1Baslik;
        private Label lblSeviye1Aciklama;
        private Label lblSeviye1Sure;
        private Panel pnlSeviye2;
        private Panel pnlSeviye2Vurgu;
        private Label lblSeviye2Numara;
        private Label lblSeviye2Baslik;
        private Label lblSeviye2Aciklama;
        private Label lblSeviye2Sure;
        private Button btnSeviye1;
        private Button btnSeviye2;
        private Button btnSkorlar;
        private Button btnIstatistikler;
        private Button btnCikis;
        private Label lblRaporlarBaslik;
        private Label lblAltBilgi;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.menuAna = new MenuStrip();
            this.menuOyun = new ToolStripMenuItem();
            this.menuYeniSeviye1 = new ToolStripMenuItem();
            this.menuYeniSeviye2 = new ToolStripMenuItem();
            this.menuCikis = new ToolStripMenuItem();
            this.menuRaporlar = new ToolStripMenuItem();
            this.menuSkorTablosu = new ToolStripMenuItem();
            this.menuIstatistikler = new ToolStripMenuItem();
            this.menuYardim = new ToolStripMenuItem();
            this.menuKurallar = new ToolStripMenuItem();
            this.pnlBaslik = new Panel();
            this.lblMarka = new Label();
            this.lblHosgeldin = new Label();
            this.lblAciklama = new Label();
            this.lblVardiyaDurum = new Label();
            this.lblModBaslik = new Label();
            this.pnlSeviye1 = new Panel();
            this.pnlSeviye1Vurgu = new Panel();
            this.lblSeviye1Numara = new Label();
            this.lblSeviye1Baslik = new Label();
            this.lblSeviye1Aciklama = new Label();
            this.lblSeviye1Sure = new Label();
            this.pnlSeviye2 = new Panel();
            this.pnlSeviye2Vurgu = new Panel();
            this.lblSeviye2Numara = new Label();
            this.lblSeviye2Baslik = new Label();
            this.lblSeviye2Aciklama = new Label();
            this.lblSeviye2Sure = new Label();
            this.btnSeviye1 = new Button();
            this.btnSeviye2 = new Button();
            this.btnSkorlar = new Button();
            this.btnIstatistikler = new Button();
            this.btnCikis = new Button();
            this.lblRaporlarBaslik = new Label();
            this.lblAltBilgi = new Label();
            this.menuAna.SuspendLayout();
            this.pnlBaslik.SuspendLayout();
            this.pnlSeviye1.SuspendLayout();
            this.pnlSeviye2.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuAna
            // 
            this.menuAna.Items.AddRange(new ToolStripItem[] {
                this.menuOyun,
                this.menuRaporlar,
                this.menuYardim});
            this.menuAna.Location = new Point(0, 0);
            this.menuAna.Name = "menuAna";
            this.menuAna.Size = new Size(920, 24);
            this.menuAna.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.menuAna.TabIndex = 0;
            this.menuAna.Text = "menuStrip1";
            this.menuAna.BackColor = Color.White;
            this.menuAna.ForeColor = Color.FromArgb(36, 57, 78);
            // 
            // menuOyun
            // 
            this.menuOyun.DropDownItems.AddRange(new ToolStripItem[] {
                this.menuYeniSeviye1,
                this.menuYeniSeviye2,
                new ToolStripSeparator(),
                this.menuCikis});
            this.menuOyun.Name = "menuOyun";
            this.menuOyun.Size = new Size(48, 20);
            this.menuOyun.Text = "Oyun";
            // 
            // menuYeniSeviye1
            // 
            this.menuYeniSeviye1.Name = "menuYeniSeviye1";
            this.menuYeniSeviye1.Size = new Size(190, 22);
            this.menuYeniSeviye1.Text = "Yeni Oyun (Seviye 1)";
            this.menuYeniSeviye1.Click += new System.EventHandler(this.MenuSeviye1_Click);
            // 
            // menuYeniSeviye2
            // 
            this.menuYeniSeviye2.Name = "menuYeniSeviye2";
            this.menuYeniSeviye2.Size = new Size(190, 22);
            this.menuYeniSeviye2.Text = "Yeni Oyun (Seviye 2)";
            this.menuYeniSeviye2.Click += new System.EventHandler(this.MenuSeviye2_Click);
            // 
            // menuCikis
            // 
            this.menuCikis.Name = "menuCikis";
            this.menuCikis.Size = new Size(190, 22);
            this.menuCikis.Text = "Çıkış";
            this.menuCikis.Click += new System.EventHandler(this.MenuCikis_Click);
            // 
            // menuRaporlar
            // 
            this.menuRaporlar.DropDownItems.AddRange(new ToolStripItem[] {
                this.menuSkorTablosu,
                this.menuIstatistikler});
            this.menuRaporlar.Name = "menuRaporlar";
            this.menuRaporlar.Size = new Size(63, 20);
            this.menuRaporlar.Text = "Raporlar";
            // 
            // menuSkorTablosu
            // 
            this.menuSkorTablosu.Name = "menuSkorTablosu";
            this.menuSkorTablosu.Size = new Size(213, 22);
            this.menuSkorTablosu.Text = "Skor Tablosu";
            this.menuSkorTablosu.Click += new System.EventHandler(this.MenuSkorlar_Click);
            // 
            // menuIstatistikler
            // 
            this.menuIstatistikler.Name = "menuIstatistikler";
            this.menuIstatistikler.Size = new Size(213, 22);
            this.menuIstatistikler.Text = "İstatistikler ve Grafikler";
            this.menuIstatistikler.Click += new System.EventHandler(this.MenuGrafikler_Click);
            // 
            // menuYardim
            // 
            this.menuYardim.DropDownItems.AddRange(new ToolStripItem[] {
                this.menuKurallar});
            this.menuYardim.Name = "menuYardim";
            this.menuYardim.Size = new Size(56, 20);
            this.menuYardim.Text = "Yardım";
            // 
            // menuKurallar
            // 
            this.menuKurallar.Name = "menuKurallar";
            this.menuKurallar.Size = new Size(154, 22);
            this.menuKurallar.Text = "Oyun Kuralları";
            this.menuKurallar.Click += new System.EventHandler(this.MenuKurallar_Click);
            // 
            // pnlBaslik
            // 
            this.pnlBaslik.BackColor = Color.FromArgb(36, 57, 78);
            this.pnlBaslik.Controls.Add(this.lblMarka);
            this.pnlBaslik.Controls.Add(this.lblHosgeldin);
            this.pnlBaslik.Controls.Add(this.lblAciklama);
            this.pnlBaslik.Controls.Add(this.lblVardiyaDurum);
            this.pnlBaslik.Location = new Point(0, 24);
            this.pnlBaslik.Name = "pnlBaslik";
            this.pnlBaslik.Size = new Size(920, 120);
            this.pnlBaslik.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.pnlBaslik.TabIndex = 1;
            // 
            // lblMarka
            // 
            this.lblMarka.AutoSize = true;
            this.lblMarka.Font = new Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point);
            this.lblMarka.ForeColor = Color.FromArgb(172, 199, 218);
            this.lblMarka.Location = new Point(26, 10);
            this.lblMarka.Name = "lblMarka";
            this.lblMarka.Size = new Size(161, 13);
            this.lblMarka.TabIndex = 0;
            this.lblMarka.Text = "GÜMRÜK KONTROL MERKEZİ";
            // 
            // lblHosgeldin
            // 
            this.lblHosgeldin.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point);
            this.lblHosgeldin.ForeColor = Color.White;
            this.lblHosgeldin.Location = new Point(22, 26);
            this.lblHosgeldin.Name = "lblHosgeldin";
            this.lblHosgeldin.Size = new Size(870, 40);
            this.lblHosgeldin.TabIndex = 1;
            this.lblHosgeldin.Text = "Hoş geldiniz";
            this.lblHosgeldin.TextAlign = ContentAlignment.MiddleLeft;
            this.lblHosgeldin.AutoEllipsis = true;
            this.lblHosgeldin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            // 
            // lblAciklama
            // 
            this.lblAciklama.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            this.lblAciklama.ForeColor = Color.FromArgb(220, 229, 236);
            this.lblAciklama.Location = new Point(26, 76);
            this.lblAciklama.Name = "lblAciklama";
            this.lblAciklama.Size = new Size(600, 24);
            this.lblAciklama.TabIndex = 2;
            this.lblAciklama.Text = "Yolcuların belgelerini inceleyin, doğru kararı verin ve vardiyanızı tamamlayın.";
            this.lblAciklama.TextAlign = ContentAlignment.MiddleLeft;
            this.lblAciklama.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            // 
            // lblVardiyaDurum
            // 
            this.lblVardiyaDurum.BackColor = Color.FromArgb(48, 76, 97);
            this.lblVardiyaDurum.Font = new Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point);
            this.lblVardiyaDurum.ForeColor = Color.FromArgb(191, 232, 211);
            this.lblVardiyaDurum.Location = new Point(740, 75);
            this.lblVardiyaDurum.Name = "lblVardiyaDurum";
            this.lblVardiyaDurum.Size = new Size(154, 25);
            this.lblVardiyaDurum.TabIndex = 3;
            this.lblVardiyaDurum.Text = "●  GÖREVE HAZIR";
            this.lblVardiyaDurum.TextAlign = ContentAlignment.MiddleCenter;
            this.lblVardiyaDurum.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            // 
            // lblModBaslik
            // 
            this.lblModBaslik.AutoSize = true;
            this.lblModBaslik.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
            this.lblModBaslik.ForeColor = Color.FromArgb(36, 57, 78);
            this.lblModBaslik.Location = new Point(24, 154);
            this.lblModBaslik.Name = "lblModBaslik";
            this.lblModBaslik.Size = new Size(131, 20);
            this.lblModBaslik.TabIndex = 2;
            this.lblModBaslik.Text = "VARDİYANI SEÇİN";
            // 
            // pnlSeviye1
            // 
            this.pnlSeviye1.Controls.Add(this.pnlSeviye1Vurgu);
            this.pnlSeviye1.Controls.Add(this.lblSeviye1Numara);
            this.pnlSeviye1.BackColor = Color.White;
            this.pnlSeviye1.BorderStyle = BorderStyle.FixedSingle;
            this.pnlSeviye1.Controls.Add(this.lblSeviye1Baslik);
            this.pnlSeviye1.Controls.Add(this.lblSeviye1Aciklama);
            this.pnlSeviye1.Controls.Add(this.lblSeviye1Sure);
            this.pnlSeviye1.Controls.Add(this.btnSeviye1);
            this.pnlSeviye1.Location = new Point(24, 184);
            this.pnlSeviye1.Name = "pnlSeviye1";
            this.pnlSeviye1.Size = new Size(424, 205);
            this.pnlSeviye1.TabIndex = 3;
            this.pnlSeviye1.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            // 
            // pnlSeviye1Vurgu
            // 
            this.pnlSeviye1Vurgu.BackColor = Color.FromArgb(42, 112, 157);
            this.pnlSeviye1Vurgu.Location = new Point(0, 0);
            this.pnlSeviye1Vurgu.Name = "pnlSeviye1Vurgu";
            this.pnlSeviye1Vurgu.Size = new Size(422, 5);
            this.pnlSeviye1Vurgu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.pnlSeviye1Vurgu.TabIndex = 4;
            // 
            // lblSeviye1Numara
            // 
            this.lblSeviye1Numara.BackColor = Color.FromArgb(224, 239, 248);
            this.lblSeviye1Numara.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
            this.lblSeviye1Numara.ForeColor = Color.FromArgb(42, 112, 157);
            this.lblSeviye1Numara.Location = new Point(14, 17);
            this.lblSeviye1Numara.Name = "lblSeviye1Numara";
            this.lblSeviye1Numara.Size = new Size(38, 38);
            this.lblSeviye1Numara.TabIndex = 5;
            this.lblSeviye1Numara.Text = "01";
            this.lblSeviye1Numara.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSeviye1Baslik
            // 
            this.lblSeviye1Baslik.AutoSize = true;
            this.lblSeviye1Baslik.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            this.lblSeviye1Baslik.ForeColor = Color.FromArgb(36, 57, 78);
            this.lblSeviye1Baslik.Location = new Point(68, 23);
            this.lblSeviye1Baslik.Name = "lblSeviye1Baslik";
            this.lblSeviye1Baslik.Size = new Size(86, 21);
            this.lblSeviye1Baslik.TabIndex = 0;
            this.lblSeviye1Baslik.Text = "SEVİYE 1";
            // 
            // lblSeviye1Aciklama
            // 
            this.lblSeviye1Aciklama.ForeColor = Color.FromArgb(75, 86, 97);
            this.lblSeviye1Aciklama.Location = new Point(16, 75);
            this.lblSeviye1Aciklama.Name = "lblSeviye1Aciklama";
            this.lblSeviye1Aciklama.Size = new Size(390, 42);
            this.lblSeviye1Aciklama.TabIndex = 1;
            this.lblSeviye1Aciklama.Text = "Pasaport kimliği, ülke ve geçerlilik bilgilerini doğrulayın.";
            this.lblSeviye1Aciklama.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            // 
            // lblSeviye1Sure
            // 
            this.lblSeviye1Sure.AutoSize = true;
            this.lblSeviye1Sure.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point);
            this.lblSeviye1Sure.ForeColor = Color.FromArgb(90, 101, 112);
            this.lblSeviye1Sure.Location = new Point(16, 157);
            this.lblSeviye1Sure.Name = "lblSeviye1Sure";
            this.lblSeviye1Sure.Size = new Size(245, 20);
            this.lblSeviye1Sure.TabIndex = 2;
            this.lblSeviye1Sure.Text = "SÜRE  90 sn     |     HATA HAKKI  3";
            // 
            // btnSeviye1
            // 
            this.btnSeviye1.BackColor = Color.FromArgb(42, 112, 157);
            this.btnSeviye1.Cursor = Cursors.Hand;
            this.btnSeviye1.FlatAppearance.BorderSize = 0;
            this.btnSeviye1.FlatAppearance.MouseDownBackColor = Color.FromArgb(29, 82, 118);
            this.btnSeviye1.FlatAppearance.MouseOverBackColor = Color.FromArgb(51, 128, 175);
            this.btnSeviye1.FlatStyle = FlatStyle.Flat;
            this.btnSeviye1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            this.btnSeviye1.ForeColor = Color.White;
            this.btnSeviye1.Location = new Point(300, 149);
            this.btnSeviye1.Name = "btnSeviye1";
            this.btnSeviye1.Size = new Size(108, 38);
            this.btnSeviye1.TabIndex = 3;
            this.btnSeviye1.Text = "BAŞLAT  ›";
            this.btnSeviye1.UseVisualStyleBackColor = false;
            this.btnSeviye1.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            this.btnSeviye1.Click += new System.EventHandler(this.MenuSeviye1_Click);
            // 
            // pnlSeviye2
            // 
            this.pnlSeviye2.BackColor = Color.White;
            this.pnlSeviye2.BorderStyle = BorderStyle.FixedSingle;
            this.pnlSeviye2.Controls.Add(this.lblSeviye2Baslik);
            this.pnlSeviye2.Controls.Add(this.lblSeviye2Aciklama);
            this.pnlSeviye2.Controls.Add(this.lblSeviye2Sure);
            this.pnlSeviye2.Controls.Add(this.btnSeviye2);
            this.pnlSeviye2.Controls.Add(this.pnlSeviye2Vurgu);
            this.pnlSeviye2.Controls.Add(this.lblSeviye2Numara);
            this.pnlSeviye2.Location = new Point(472, 184);
            this.pnlSeviye2.Name = "pnlSeviye2";
            this.pnlSeviye2.Size = new Size(424, 205);
            this.pnlSeviye2.TabIndex = 4;
            this.pnlSeviye2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            // 
            // pnlSeviye2Vurgu
            // 
            this.pnlSeviye2Vurgu.BackColor = Color.FromArgb(91, 83, 145);
            this.pnlSeviye2Vurgu.Location = new Point(0, 0);
            this.pnlSeviye2Vurgu.Name = "pnlSeviye2Vurgu";
            this.pnlSeviye2Vurgu.Size = new Size(422, 5);
            this.pnlSeviye2Vurgu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.pnlSeviye2Vurgu.TabIndex = 4;
            // 
            // lblSeviye2Numara
            // 
            this.lblSeviye2Numara.BackColor = Color.FromArgb(235, 231, 247);
            this.lblSeviye2Numara.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
            this.lblSeviye2Numara.ForeColor = Color.FromArgb(91, 83, 145);
            this.lblSeviye2Numara.Location = new Point(14, 17);
            this.lblSeviye2Numara.Name = "lblSeviye2Numara";
            this.lblSeviye2Numara.Size = new Size(38, 38);
            this.lblSeviye2Numara.TabIndex = 5;
            this.lblSeviye2Numara.Text = "02";
            this.lblSeviye2Numara.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSeviye2Baslik
            // 
            this.lblSeviye2Baslik.AutoSize = true;
            this.lblSeviye2Baslik.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            this.lblSeviye2Baslik.ForeColor = Color.FromArgb(36, 57, 78);
            this.lblSeviye2Baslik.Location = new Point(68, 23);
            this.lblSeviye2Baslik.Name = "lblSeviye2Baslik";
            this.lblSeviye2Baslik.Size = new Size(86, 21);
            this.lblSeviye2Baslik.TabIndex = 0;
            this.lblSeviye2Baslik.Text = "SEVİYE 2";
            // 
            // lblSeviye2Aciklama
            // 
            this.lblSeviye2Aciklama.ForeColor = Color.FromArgb(75, 86, 97);
            this.lblSeviye2Aciklama.Location = new Point(16, 75);
            this.lblSeviye2Aciklama.Name = "lblSeviye2Aciklama";
            this.lblSeviye2Aciklama.Size = new Size(390, 42);
            this.lblSeviye2Aciklama.TabIndex = 1;
            this.lblSeviye2Aciklama.Text = "Temel kontrollere ek olarak vizeyi ve bavulun gizli bölmesini inceleyin.";
            this.lblSeviye2Aciklama.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            // 
            // lblSeviye2Sure
            // 
            this.lblSeviye2Sure.AutoSize = true;
            this.lblSeviye2Sure.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point);
            this.lblSeviye2Sure.ForeColor = Color.FromArgb(90, 101, 112);
            this.lblSeviye2Sure.Location = new Point(16, 157);
            this.lblSeviye2Sure.Name = "lblSeviye2Sure";
            this.lblSeviye2Sure.Size = new Size(245, 20);
            this.lblSeviye2Sure.TabIndex = 2;
            this.lblSeviye2Sure.Text = "SÜRE  60 sn     |     HATA HAKKI  3";
            // 
            // btnSeviye2
            // 
            this.btnSeviye2.BackColor = Color.FromArgb(91, 83, 145);
            this.btnSeviye2.Cursor = Cursors.Hand;
            this.btnSeviye2.FlatAppearance.BorderSize = 0;
            this.btnSeviye2.FlatAppearance.MouseDownBackColor = Color.FromArgb(65, 58, 110);
            this.btnSeviye2.FlatAppearance.MouseOverBackColor = Color.FromArgb(108, 99, 164);
            this.btnSeviye2.FlatStyle = FlatStyle.Flat;
            this.btnSeviye2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            this.btnSeviye2.ForeColor = Color.White;
            this.btnSeviye2.Location = new Point(300, 149);
            this.btnSeviye2.Name = "btnSeviye2";
            this.btnSeviye2.Size = new Size(108, 38);
            this.btnSeviye2.TabIndex = 3;
            this.btnSeviye2.Text = "BAŞLAT  ›";
            this.btnSeviye2.UseVisualStyleBackColor = false;
            this.btnSeviye2.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            this.btnSeviye2.Click += new System.EventHandler(this.MenuSeviye2_Click);
            // 
            // btnSkorlar
            // 
            this.btnSkorlar.BackColor = Color.White;
            this.btnSkorlar.Cursor = Cursors.Hand;
            this.btnSkorlar.FlatAppearance.BorderColor = Color.FromArgb(207, 216, 224);
            this.btnSkorlar.FlatStyle = FlatStyle.Flat;
            this.btnSkorlar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            this.btnSkorlar.ForeColor = Color.FromArgb(36, 57, 78);
            this.btnSkorlar.Location = new Point(24, 454);
            this.btnSkorlar.Name = "btnSkorlar";
            this.btnSkorlar.Size = new Size(280, 44);
            this.btnSkorlar.TabIndex = 5;
            this.btnSkorlar.Text = "Skor Tablosu";
            this.btnSkorlar.UseVisualStyleBackColor = false;
            this.btnSkorlar.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            this.btnSkorlar.Click += new System.EventHandler(this.MenuSkorlar_Click);
            // 
            // btnIstatistikler
            // 
            this.btnIstatistikler.BackColor = Color.White;
            this.btnIstatistikler.Cursor = Cursors.Hand;
            this.btnIstatistikler.FlatAppearance.BorderColor = Color.FromArgb(207, 216, 224);
            this.btnIstatistikler.FlatStyle = FlatStyle.Flat;
            this.btnIstatistikler.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            this.btnIstatistikler.ForeColor = Color.FromArgb(36, 57, 78);
            this.btnIstatistikler.Location = new Point(320, 454);
            this.btnIstatistikler.Name = "btnIstatistikler";
            this.btnIstatistikler.Size = new Size(280, 44);
            this.btnIstatistikler.TabIndex = 6;
            this.btnIstatistikler.Text = "İstatistikler ve Grafikler";
            this.btnIstatistikler.UseVisualStyleBackColor = false;
            this.btnIstatistikler.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            this.btnIstatistikler.Click += new System.EventHandler(this.MenuGrafikler_Click);
            // 
            // btnCikis
            // 
            this.btnCikis.BackColor = Color.FromArgb(244, 246, 249);
            this.btnCikis.Cursor = Cursors.Hand;
            this.btnCikis.FlatAppearance.BorderColor = Color.FromArgb(207, 216, 224);
            this.btnCikis.FlatStyle = FlatStyle.Flat;
            this.btnCikis.ForeColor = Color.FromArgb(130, 55, 55);
            this.btnCikis.Location = new Point(616, 454);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new Size(280, 44);
            this.btnCikis.TabIndex = 7;
            this.btnCikis.Text = "Çıkış";
            this.btnCikis.UseVisualStyleBackColor = false;
            this.btnCikis.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            this.btnCikis.Click += new System.EventHandler(this.MenuCikis_Click);
            // 
            // lblRaporlarBaslik
            // 
            this.lblRaporlarBaslik.AutoSize = true;
            this.lblRaporlarBaslik.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point);
            this.lblRaporlarBaslik.ForeColor = Color.FromArgb(105, 116, 127);
            this.lblRaporlarBaslik.Location = new Point(25, 429);
            this.lblRaporlarBaslik.Name = "lblRaporlarBaslik";
            this.lblRaporlarBaslik.Size = new Size(186, 15);
            this.lblRaporlarBaslik.TabIndex = 8;
            this.lblRaporlarBaslik.Text = "KAYITLAR VE PERFORMANSINIZ";
            // 
            // lblAltBilgi
            // 
            this.lblAltBilgi.AutoSize = true;
            this.lblAltBilgi.ForeColor = Color.FromArgb(105, 116, 127);
            this.lblAltBilgi.Location = new Point(25, 520);
            this.lblAltBilgi.Name = "lblAltBilgi";
            this.lblAltBilgi.Size = new Size(392, 15);
            this.lblAltBilgi.TabIndex = 9;
            this.lblAltBilgi.Text = "İpucu: Seviye 2'de vizeyi ve bavuldaki gizli bölmeyi de kontrol edin.";
            this.lblAltBilgi.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            // 
            // FrmAnaMenu
            // 
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(244, 246, 249);
            this.ClientSize = new Size(920, 600);
            this.MinimumSize = new Size(940, 640);
            this.Controls.Add(this.lblAltBilgi);
            this.Controls.Add(this.lblRaporlarBaslik);
            this.Controls.Add(this.btnCikis);
            this.Controls.Add(this.btnIstatistikler);
            this.Controls.Add(this.btnSkorlar);
            this.Controls.Add(this.pnlSeviye2);
            this.Controls.Add(this.pnlSeviye1);
            this.Controls.Add(this.lblModBaslik);
            this.Controls.Add(this.pnlBaslik);
            this.Controls.Add(this.menuAna);
            this.MainMenuStrip = this.menuAna;
            this.Name = "FrmAnaMenu";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Sınır Kontrol - Ana Menü";
            this.menuAna.ResumeLayout(false);
            this.menuAna.PerformLayout();
            this.pnlBaslik.ResumeLayout(false);
            this.pnlSeviye1.ResumeLayout(false);
            this.pnlSeviye2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
