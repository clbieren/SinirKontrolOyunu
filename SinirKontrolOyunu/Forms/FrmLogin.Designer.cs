using System.Drawing;
using System.Windows.Forms;
using SinirKontrolOyunu.Services;

namespace SinirKontrolOyunu.Forms
{
    partial class FrmLogin
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlSol;
        private Label lblAmblem;
        private Label lblMarkaUst;
        private Label lblOyunAdi;
        private Label lblAltSlogan;
        private Label lblYetkiBilgi;
        private Label lblDbDurum;

        private BelgeKarti kartForm;
        private MuhurButonu btnSekmeGiris;
        private MuhurButonu btnSekmeKayit;

        private Panel pnlGiris;
        private Label lblGirisBaslik;
        private Label lblGirisKullanici;
        private TextBox txtGirisKullanici;
        private Label lblGirisSifre;
        private TextBox txtGirisSifre;
        private MuhurButonu btnGiris;
        private Label lblGirisNotu;

        private Panel pnlKayit;
        private Label lblKayitBaslik;
        private Label lblKayitKullanici;
        private TextBox txtKayitKullanici;
        private Label lblKayitSifre;
        private TextBox txtKayitSifre;
        private Label lblKayitSifreTekrar;
        private TextBox txtKayitSifreTekrar;
        private MuhurButonu btnKayit;
        private Label lblKayitNotu;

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
            this.pnlSol = new Panel();
            this.lblAmblem = new Label();
            this.lblMarkaUst = new Label();
            this.lblOyunAdi = new Label();
            this.lblAltSlogan = new Label();
            this.lblYetkiBilgi = new Label();
            this.lblDbDurum = new Label();

            this.kartForm = new BelgeKarti();
            this.btnSekmeGiris = new MuhurButonu();
            this.btnSekmeKayit = new MuhurButonu();

            this.pnlGiris = new Panel();
            this.lblGirisBaslik = new Label();
            this.lblGirisKullanici = new Label();
            this.txtGirisKullanici = new TextBox();
            this.lblGirisSifre = new Label();
            this.txtGirisSifre = new TextBox();
            this.btnGiris = new MuhurButonu();
            this.lblGirisNotu = new Label();

            this.pnlKayit = new Panel();
            this.lblKayitBaslik = new Label();
            this.lblKayitKullanici = new Label();
            this.txtKayitKullanici = new TextBox();
            this.lblKayitSifre = new Label();
            this.txtKayitSifre = new TextBox();
            this.lblKayitSifreTekrar = new Label();
            this.txtKayitSifreTekrar = new TextBox();
            this.btnKayit = new MuhurButonu();
            this.lblKayitNotu = new Label();

            this.SuspendLayout();

            // Left Concrete & Brass Emblem Column
            this.pnlSol.BackColor = SinirTemasi.BetonKoyu;
            this.pnlSol.Location = new Point(0, 0);
            this.pnlSol.Size = new Size(300, 480);

            this.lblAmblem.ForeColor = SinirTemasi.Pirinc;
            this.lblAmblem.Font = new Font("Georgia", 13F, FontStyle.Bold);
            this.lblAmblem.Location = new Point(36, 62);
            this.lblAmblem.Size = new Size(228, 66);
            this.lblAmblem.Text = "GÜMRÜK\r\nGİŞE 04";
            this.lblAmblem.TextAlign = ContentAlignment.MiddleCenter;

            this.lblMarkaUst.ForeColor = SinirTemasi.PirincSoluk;
            this.lblMarkaUst.Font = new Font("Consolas", 8F, FontStyle.Bold);
            this.lblMarkaUst.Location = new Point(24, 162);
            this.lblMarkaUst.Size = new Size(252, 18);
            this.lblMarkaUst.Text = "GÜMRÜK KONTROL MERKEZİ";
            this.lblMarkaUst.TextAlign = ContentAlignment.MiddleCenter;

            this.lblOyunAdi.ForeColor = SinirTemasi.AcikYazi;
            this.lblOyunAdi.Font = new Font("Georgia", 20F, FontStyle.Bold);
            this.lblOyunAdi.Location = new Point(20, 184);
            this.lblOyunAdi.Size = new Size(260, 40);
            this.lblOyunAdi.Text = "SINIR KONTROL";
            this.lblOyunAdi.TextAlign = ContentAlignment.MiddleCenter;

            this.lblAltSlogan.ForeColor = SinirTemasi.SolukYazi;
            this.lblAltSlogan.Font = new Font("Consolas", 9F, FontStyle.Regular);
            this.lblAltSlogan.Location = new Point(30, 232);
            this.lblAltSlogan.Size = new Size(240, 62);
            this.lblAltSlogan.Text = "Belgeleri incele.\r\nİhlalleri tespit et.\r\nMührünü bas.";
            this.lblAltSlogan.TextAlign = ContentAlignment.MiddleCenter;

            this.lblYetkiBilgi.ForeColor = SinirTemasi.PirincSoluk;
            this.lblYetkiBilgi.Font = new Font("Consolas", 8F, FontStyle.Bold);
            this.lblYetkiBilgi.Location = new Point(24, 398);
            this.lblYetkiBilgi.Size = new Size(252, 18);
            this.lblYetkiBilgi.Text = "YETKİLİ PERSONEL GİRİŞİ";
            this.lblYetkiBilgi.TextAlign = ContentAlignment.MiddleCenter;

            this.lblDbDurum.BackColor = Color.FromArgb(34, 48, 36);
            this.lblDbDurum.ForeColor = Color.FromArgb(148, 198, 152);
            this.lblDbDurum.Font = new Font("Consolas", 8F, FontStyle.Bold);
            this.lblDbDurum.Location = new Point(62, 424);
            this.lblDbDurum.Size = new Size(176, 26);
            this.lblDbDurum.Text = "●  SQLITE AKTİF";
            this.lblDbDurum.TextAlign = ContentAlignment.MiddleCenter;

            this.pnlSol.Controls.AddRange(new Control[]
            {
                this.lblAmblem, this.lblMarkaUst, this.lblOyunAdi,
                this.lblAltSlogan, this.lblYetkiBilgi, this.lblDbDurum
            });

            // Right Manila Paper Card
            this.kartForm.Location = new Point(328, 28);
            this.kartForm.Size = new Size(408, 424);
            this.kartForm.KagitRengi = SinirTemasi.PasaportKagit;
            this.kartForm.KenarRengi = SinirTemasi.PasaportCizgi;

            // Segmented toggle buttons (no TabControl chrome!)
            this.btnSekmeGiris.Location = new Point(1, 1);
            this.btnSekmeGiris.Size = new Size(201, 44);
            this.btnSekmeGiris.CiftCerceveRengi = null;
            this.btnSekmeGiris.Font = new Font("Consolas", 10F, FontStyle.Bold);
            this.btnSekmeGiris.Text = "GİRİŞ YAP";
            this.btnSekmeGiris.Click += new System.EventHandler(this.btnSekmeGiris_Click);

            this.btnSekmeKayit.Location = new Point(202, 1);
            this.btnSekmeKayit.Size = new Size(201, 44);
            this.btnSekmeKayit.CiftCerceveRengi = null;
            this.btnSekmeKayit.Font = new Font("Consolas", 10F, FontStyle.Bold);
            this.btnSekmeKayit.Text = "KAYIT OL";
            this.btnSekmeKayit.Click += new System.EventHandler(this.btnSekmeKayit_Click);

            // Login Panel
            this.pnlGiris.BackColor = SinirTemasi.PasaportKagit;
            this.pnlGiris.Location = new Point(28, 62);
            this.pnlGiris.Size = new Size(348, 340);

            this.lblGirisBaslik.ForeColor = SinirTemasi.MurekkepKoyu;
            this.lblGirisBaslik.Font = new Font("Georgia", 15F, FontStyle.Bold);
            this.lblGirisBaslik.Location = new Point(0, 6);
            this.lblGirisBaslik.Size = new Size(348, 30);
            this.lblGirisBaslik.Text = "Memur Oturumu";

            this.lblGirisKullanici.ForeColor = SinirTemasi.MurekkepSoluk;
            this.lblGirisKullanici.Font = new Font("Consolas", 8.5F, FontStyle.Bold);
            this.lblGirisKullanici.Location = new Point(0, 60);
            this.lblGirisKullanici.Size = new Size(348, 18);
            this.lblGirisKullanici.Text = "KULLANICI ADI";

            this.txtGirisKullanici.BackColor = Color.FromArgb(247, 242, 229);
            this.txtGirisKullanici.ForeColor = SinirTemasi.MurekkepKoyu;
            this.txtGirisKullanici.BorderStyle = BorderStyle.FixedSingle;
            this.txtGirisKullanici.Font = new Font("Consolas", 12F, FontStyle.Regular);
            this.txtGirisKullanici.Location = new Point(0, 80);
            this.txtGirisKullanici.Size = new Size(348, 29);

            this.lblGirisSifre.ForeColor = SinirTemasi.MurekkepSoluk;
            this.lblGirisSifre.Font = new Font("Consolas", 8.5F, FontStyle.Bold);
            this.lblGirisSifre.Location = new Point(0, 128);
            this.lblGirisSifre.Size = new Size(348, 18);
            this.lblGirisSifre.Text = "ŞİFRE";

            this.txtGirisSifre.BackColor = Color.FromArgb(247, 242, 229);
            this.txtGirisSifre.ForeColor = SinirTemasi.MurekkepKoyu;
            this.txtGirisSifre.BorderStyle = BorderStyle.FixedSingle;
            this.txtGirisSifre.Font = new Font("Consolas", 12F, FontStyle.Regular);
            this.txtGirisSifre.PasswordChar = '●';
            this.txtGirisSifre.Location = new Point(0, 148);
            this.txtGirisSifre.Size = new Size(348, 29);

            this.btnGiris.Location = new Point(0, 210);
            this.btnGiris.Size = new Size(348, 52);
            this.btnGiris.AnaRenk = SinirTemasi.OnayYesil;
            this.btnGiris.HoverRenk = SinirTemasi.OnayYesilHover;
            this.btnGiris.Font = new Font("Consolas", 11.5F, FontStyle.Bold);
            this.btnGiris.Text = "VARDİYAYA GİR  ›";
            this.btnGiris.Click += new System.EventHandler(this.btnGiris_Click);

            this.lblGirisNotu.ForeColor = SinirTemasi.MurekkepSoluk;
            this.lblGirisNotu.Font = new Font("Consolas", 8.5F, FontStyle.Regular);
            this.lblGirisNotu.Location = new Point(0, 282);
            this.lblGirisNotu.Size = new Size(348, 42);
            this.lblGirisNotu.Text = "Hesabınız yoksa üstteki KAYIT OL sekmesinden yeni memur kaydı oluşturun.";

            this.pnlGiris.Controls.AddRange(new Control[]
            {
                this.lblGirisBaslik, this.lblGirisKullanici, this.txtGirisKullanici,
                this.lblGirisSifre, this.txtGirisSifre, this.btnGiris, this.lblGirisNotu
            });

            // Register Panel
            this.pnlKayit.BackColor = SinirTemasi.PasaportKagit;
            this.pnlKayit.Location = new Point(28, 62);
            this.pnlKayit.Size = new Size(348, 340);
            this.pnlKayit.Visible = false;

            this.lblKayitBaslik.ForeColor = SinirTemasi.MurekkepKoyu;
            this.lblKayitBaslik.Font = new Font("Georgia", 15F, FontStyle.Bold);
            this.lblKayitBaslik.Location = new Point(0, 4);
            this.lblKayitBaslik.Size = new Size(348, 28);
            this.lblKayitBaslik.Text = "Yeni Memur Kaydı";

            this.lblKayitKullanici.ForeColor = SinirTemasi.MurekkepSoluk;
            this.lblKayitKullanici.Font = new Font("Consolas", 8.5F, FontStyle.Bold);
            this.lblKayitKullanici.Location = new Point(0, 46);
            this.lblKayitKullanici.Size = new Size(348, 16);
            this.lblKayitKullanici.Text = "KULLANICI ADI";

            this.txtKayitKullanici.BackColor = Color.FromArgb(247, 242, 229);
            this.txtKayitKullanici.ForeColor = SinirTemasi.MurekkepKoyu;
            this.txtKayitKullanici.BorderStyle = BorderStyle.FixedSingle;
            this.txtKayitKullanici.Font = new Font("Consolas", 11.5F, FontStyle.Regular);
            this.txtKayitKullanici.Location = new Point(0, 64);
            this.txtKayitKullanici.Size = new Size(348, 28);

            this.lblKayitSifre.ForeColor = SinirTemasi.MurekkepSoluk;
            this.lblKayitSifre.Font = new Font("Consolas", 8.5F, FontStyle.Bold);
            this.lblKayitSifre.Location = new Point(0, 104);
            this.lblKayitSifre.Size = new Size(348, 16);
            this.lblKayitSifre.Text = "ŞİFRE";

            this.txtKayitSifre.BackColor = Color.FromArgb(247, 242, 229);
            this.txtKayitSifre.ForeColor = SinirTemasi.MurekkepKoyu;
            this.txtKayitSifre.BorderStyle = BorderStyle.FixedSingle;
            this.txtKayitSifre.Font = new Font("Consolas", 11.5F, FontStyle.Regular);
            this.txtKayitSifre.PasswordChar = '●';
            this.txtKayitSifre.Location = new Point(0, 122);
            this.txtKayitSifre.Size = new Size(348, 28);

            this.lblKayitSifreTekrar.ForeColor = SinirTemasi.MurekkepSoluk;
            this.lblKayitSifreTekrar.Font = new Font("Consolas", 8.5F, FontStyle.Bold);
            this.lblKayitSifreTekrar.Location = new Point(0, 162);
            this.lblKayitSifreTekrar.Size = new Size(348, 16);
            this.lblKayitSifreTekrar.Text = "ŞİFRE TEKRAR";

            this.txtKayitSifreTekrar.BackColor = Color.FromArgb(247, 242, 229);
            this.txtKayitSifreTekrar.ForeColor = SinirTemasi.MurekkepKoyu;
            this.txtKayitSifreTekrar.BorderStyle = BorderStyle.FixedSingle;
            this.txtKayitSifreTekrar.Font = new Font("Consolas", 11.5F, FontStyle.Regular);
            this.txtKayitSifreTekrar.PasswordChar = '●';
            this.txtKayitSifreTekrar.Location = new Point(0, 180);
            this.txtKayitSifreTekrar.Size = new Size(348, 28);

            this.btnKayit.Location = new Point(0, 228);
            this.btnKayit.Size = new Size(348, 50);
            this.btnKayit.AnaRenk = SinirTemasi.PasaportBordo;
            this.btnKayit.HoverRenk = Color.FromArgb(124, 48, 48);
            this.btnKayit.YaziRengi = SinirTemasi.Pirinc;
            this.btnKayit.Font = new Font("Consolas", 11.5F, FontStyle.Bold);
            this.btnKayit.Text = "KAYIT OLUŞTUR  ›";
            this.btnKayit.Click += new System.EventHandler(this.btnKayit_Click);

            this.lblKayitNotu.ForeColor = SinirTemasi.MurekkepSoluk;
            this.lblKayitNotu.Font = new Font("Consolas", 8.25F, FontStyle.Regular);
            this.lblKayitNotu.Location = new Point(0, 294);
            this.lblKayitNotu.Size = new Size(348, 36);
            this.lblKayitNotu.Text = "Kayıt sonrası doğrudan giriş sekmesine yönlendirilirsiniz.";

            this.pnlKayit.Controls.AddRange(new Control[]
            {
                this.lblKayitBaslik, this.lblKayitKullanici, this.txtKayitKullanici,
                this.lblKayitSifre, this.txtKayitSifre,
                this.lblKayitSifreTekrar, this.txtKayitSifreTekrar,
                this.btnKayit, this.lblKayitNotu
            });

            this.kartForm.Controls.AddRange(new Control[]
            {
                this.btnSekmeGiris, this.btnSekmeKayit,
                this.pnlGiris, this.pnlKayit
            });

            // Form
            this.AcceptButton = this.btnGiris;
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = SinirTemasi.MasaZemin;
            this.ClientSize = new Size(764, 480);
            this.Controls.Add(this.kartForm);
            this.Controls.Add(this.pnlSol);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmLogin";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Sınır Kontrol — Memur Girişi";
            this.ResumeLayout(false);
        }
    }
}
