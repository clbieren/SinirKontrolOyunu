using System.Drawing;
using System.Windows.Forms;
using SinirKontrolOyunu.Services;

namespace SinirKontrolOyunu.Forms
{
    partial class FrmOyun
    {
        private System.ComponentModel.IContainer components = null;
        private MenuStrip menuOyun;
        private ToolStripMenuItem menuOyunAnaMenu;
        private ToolStripMenuItem menuAnaMenu;
        private ToolStripMenuItem menuOyunYenidenBaslat;
        private ToolStripMenuItem menuSeviye;
        private ToolStripMenuItem menuSeviye1;
        private ToolStripMenuItem menuSeviye2;
        private ToolStripMenuItem menuYardim;
        private ToolStripMenuItem menuKurallar;

        private Panel pnlUstBilgi;
        private Label lblGiseBaslik;
        private Label lblSeviye;
        private Label lblPuanBaslik;
        private Label lblPuan;
        private Label lblSure;
        private MekanikSureCubugu pbSure;
        private Label lblCanBaslik;
        private Label lblCan;
        private Label lblIncelenenBaslik;
        private Label lblIncelenen;

        private Panel pnlGisePenceresi;
        private Label lblPencereBaslik;
        private PictureBox pbYolcu;
        private BelgeKarti kartBeyan;
        private Label lblBeyanBaslik;
        private Label lblAdSoyadBaslik;
        private Label lblAdSoyadDeger;
        private Label lblUlkeBaslik;
        private Label lblUlkeDeger;
        private Label lblDogumBaslik;
        private Label lblDogumDeger;
        private Label lblAmacBaslik;
        private Label lblAmacDeger;

        private Panel pnlMasa;
        private Label lblGunlukKural;
        private MuhurButonu btnTabPasaport;
        private MuhurButonu btnTabVize;
        private MuhurButonu btnTabKurallar;

        private BelgeKarti pnlPasaportKagit;
        private Panel pnlPasaportHeader;
        private Label lblPasaportHeaderText;
        private Label lblPasaportAdBaslik;
        private Label lblPasaportAdDeger;
        private Label lblPasaportDogumBaslik;
        private Label lblPasaportDogumDeger;
        private Label lblPasaportNoBaslik;
        private Label lblPasaportNoDeger;
        private Label lblVerilisBaslik;
        private Label lblVerilisDeger;
        private Label lblGecerlilikBaslik;
        private Label lblGecerlilikDeger;
        private Label lblMeslekBaslik;
        private Label lblMeslekDeger;
        private DamgaRozeti damgaRozeti;

        private BelgeKarti pnlVizeKagit;
        private Panel pnlVizeHeader;
        private Label lblVizeHeaderText;
        private Label lblVizeDurumBaslik;
        private Label lblVizeDurumDeger;
        private Label lblVizeUlkeBaslik;
        private Label lblVizeUlkeDeger;
        private Label lblSaglikBaslik;
        private Label lblSaglikDeger;
        private Label lblVizeBilgi;

        private BelgeKarti pnlKurallarKagit;
        private Label lblKurallarHeader;
        private ListBox lstKurallar;

        private Panel pnlBavulKasa;
        private Label lblBavulBaslik;
        private TreeView tvBavul;
        private Label lblBavulIpucu;
        private ContextMenuStrip cmsBavul;
        private ToolStripMenuItem menuSupheliIsaretle;

        private MuhurButonu btnOnayla;
        private MuhurButonu btnReddet;
        private StatusStrip statusOyun;
        private ToolStripStatusLabel lblDurum;
        private ToolStripStatusLabel lblMemur;
        private System.Windows.Forms.Timer tmrOyun;
        private NotifyIcon notifyUyari;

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
            this.components = new System.ComponentModel.Container();
            this.menuOyun = new MenuStrip();
            this.menuOyunAnaMenu = new ToolStripMenuItem();
            this.menuAnaMenu = new ToolStripMenuItem();
            this.menuOyunYenidenBaslat = new ToolStripMenuItem();
            this.menuSeviye = new ToolStripMenuItem();
            this.menuSeviye1 = new ToolStripMenuItem();
            this.menuSeviye2 = new ToolStripMenuItem();
            this.menuYardim = new ToolStripMenuItem();
            this.menuKurallar = new ToolStripMenuItem();

            this.pnlUstBilgi = new Panel();
            this.lblGiseBaslik = new Label();
            this.lblSeviye = new Label();
            this.lblPuanBaslik = new Label();
            this.lblPuan = new Label();
            this.lblSure = new Label();
            this.pbSure = new MekanikSureCubugu();
            this.lblCanBaslik = new Label();
            this.lblCan = new Label();
            this.lblIncelenenBaslik = new Label();
            this.lblIncelenen = new Label();

            this.pnlGisePenceresi = new Panel();
            this.lblPencereBaslik = new Label();
            this.pbYolcu = new PictureBox();
            this.kartBeyan = new BelgeKarti();
            this.lblBeyanBaslik = new Label();
            this.lblAdSoyadBaslik = new Label();
            this.lblAdSoyadDeger = new Label();
            this.lblUlkeBaslik = new Label();
            this.lblUlkeDeger = new Label();
            this.lblDogumBaslik = new Label();
            this.lblDogumDeger = new Label();
            this.lblAmacBaslik = new Label();
            this.lblAmacDeger = new Label();

            this.pnlMasa = new Panel();
            this.lblGunlukKural = new Label();
            this.btnTabPasaport = new MuhurButonu();
            this.btnTabVize = new MuhurButonu();
            this.btnTabKurallar = new MuhurButonu();

            this.pnlPasaportKagit = new BelgeKarti();
            this.pnlPasaportHeader = new Panel();
            this.lblPasaportHeaderText = new Label();
            this.lblPasaportAdBaslik = new Label();
            this.lblPasaportAdDeger = new Label();
            this.lblPasaportDogumBaslik = new Label();
            this.lblPasaportDogumDeger = new Label();
            this.lblPasaportNoBaslik = new Label();
            this.lblPasaportNoDeger = new Label();
            this.lblVerilisBaslik = new Label();
            this.lblVerilisDeger = new Label();
            this.lblGecerlilikBaslik = new Label();
            this.lblGecerlilikDeger = new Label();
            this.lblMeslekBaslik = new Label();
            this.lblMeslekDeger = new Label();
            this.damgaRozeti = new DamgaRozeti();

            this.pnlVizeKagit = new BelgeKarti();
            this.pnlVizeHeader = new Panel();
            this.lblVizeHeaderText = new Label();
            this.lblVizeDurumBaslik = new Label();
            this.lblVizeDurumDeger = new Label();
            this.lblVizeUlkeBaslik = new Label();
            this.lblVizeUlkeDeger = new Label();
            this.lblSaglikBaslik = new Label();
            this.lblSaglikDeger = new Label();
            this.lblVizeBilgi = new Label();

            this.pnlKurallarKagit = new BelgeKarti();
            this.lblKurallarHeader = new Label();
            this.lstKurallar = new ListBox();

            this.pnlBavulKasa = new Panel();
            this.lblBavulBaslik = new Label();
            this.tvBavul = new TreeView();
            this.lblBavulIpucu = new Label();
            this.cmsBavul = new ContextMenuStrip(this.components);
            this.menuSupheliIsaretle = new ToolStripMenuItem();

            this.btnOnayla = new MuhurButonu();
            this.btnReddet = new MuhurButonu();
            this.statusOyun = new StatusStrip();
            this.lblDurum = new ToolStripStatusLabel();
            this.lblMemur = new ToolStripStatusLabel();
            this.tmrOyun = new System.Windows.Forms.Timer(this.components);
            this.notifyUyari = new NotifyIcon(this.components);

            ((System.ComponentModel.ISupportInitialize)(this.pbYolcu)).BeginInit();
            this.SuspendLayout();

            // MenuStrip
            this.menuOyun.Items.AddRange(new ToolStripItem[] { this.menuOyunAnaMenu, this.menuSeviye, this.menuYardim });
            this.menuOyun.Size = new Size(1160, 25);
            this.menuOyunAnaMenu.DropDownItems.AddRange(new ToolStripItem[] { this.menuAnaMenu, this.menuOyunYenidenBaslat });
            this.menuOyunAnaMenu.Text = "Oyun";
            this.menuAnaMenu.Text = "Ana Menüye Dön";
            this.menuAnaMenu.Click += new System.EventHandler(this.menuAnaMenu_Click);
            this.menuOyunYenidenBaslat.Text = "Yeniden Başlat";
            this.menuOyunYenidenBaslat.Click += new System.EventHandler(this.menuYenidenBaslat_Click);
            this.menuSeviye.DropDownItems.AddRange(new ToolStripItem[] { this.menuSeviye1, this.menuSeviye2 });
            this.menuSeviye.Text = "Seviye";
            this.menuSeviye1.Text = "Seviye 1";
            this.menuSeviye1.Click += new System.EventHandler(this.menuSeviye1_Click);
            this.menuSeviye2.Text = "Seviye 2";
            this.menuSeviye2.Click += new System.EventHandler(this.menuSeviye2_Click);
            this.menuYardim.DropDownItems.AddRange(new ToolStripItem[] { this.menuKurallar });
            this.menuYardim.Text = "Yardım";
            this.menuKurallar.Text = "Kurallar";
            this.menuKurallar.Click += new System.EventHandler(this.menuKurallar_Click);

            // Top Steel & Brass Header Bar
            this.pnlUstBilgi.BackColor = SinirTemasi.BetonKoyu;
            this.pnlUstBilgi.Location = new Point(0, 25);
            this.pnlUstBilgi.Size = new Size(1160, 66);
            this.pnlUstBilgi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            this.lblGiseBaslik.ForeColor = SinirTemasi.Pirinc;
            this.lblGiseBaslik.Font = new Font("Consolas", 11F, FontStyle.Bold);
            this.lblGiseBaslik.Location = new Point(18, 11);
            this.lblGiseBaslik.Size = new Size(155, 18);
            this.lblGiseBaslik.Text = "GÜMRÜK GİŞE 04";

            this.lblSeviye.ForeColor = SinirTemasi.AcikYazi;
            this.lblSeviye.Font = new Font("Consolas", 9.5F, FontStyle.Bold);
            this.lblSeviye.Location = new Point(18, 31);
            this.lblSeviye.Size = new Size(140, 22);
            this.lblSeviye.Text = "SEVİYE 1";

            this.lblPuanBaslik.ForeColor = SinirTemasi.SolukYazi;
            this.lblPuanBaslik.Font = new Font("Consolas", 8F, FontStyle.Bold);
            this.lblPuanBaslik.Location = new Point(195, 11);
            this.lblPuanBaslik.Size = new Size(120, 15);
            this.lblPuanBaslik.Text = "PUAN";

            this.lblPuan.ForeColor = SinirTemasi.Pirinc;
            this.lblPuan.Font = new Font("Consolas", 17F, FontStyle.Bold);
            this.lblPuan.Location = new Point(193, 25);
            this.lblPuan.Size = new Size(130, 30);
            this.lblPuan.Text = "0";

            this.lblSure.ForeColor = SinirTemasi.AcikYazi;
            this.lblSure.Font = new Font("Consolas", 16F, FontStyle.Bold);
            this.lblSure.Location = new Point(350, 18);
            this.lblSure.Size = new Size(96, 30);
            this.lblSure.Text = "01:30";
            this.lblSure.TextAlign = ContentAlignment.MiddleLeft;

            this.pbSure.Location = new Point(448, 25);
            this.pbSure.Size = new Size(310, 16);
            this.pbSure.Maximum = 90;
            this.pbSure.Value = 90;

            this.lblCanBaslik.ForeColor = SinirTemasi.SolukYazi;
            this.lblCanBaslik.Font = new Font("Consolas", 8F, FontStyle.Bold);
            this.lblCanBaslik.Location = new Point(795, 11);
            this.lblCanBaslik.Size = new Size(135, 15);
            this.lblCanBaslik.Text = "HATA HAKKI";

            this.lblCan.ForeColor = Color.FromArgb(204, 72, 62);
            this.lblCan.Font = new Font("Consolas", 15F, FontStyle.Bold);
            this.lblCan.Location = new Point(795, 26);
            this.lblCan.Size = new Size(160, 28);
            this.lblCan.Text = "■ ■ ■";

            this.lblIncelenenBaslik.ForeColor = SinirTemasi.SolukYazi;
            this.lblIncelenenBaslik.Font = new Font("Consolas", 8F, FontStyle.Bold);
            this.lblIncelenenBaslik.Location = new Point(985, 11);
            this.lblIncelenenBaslik.Size = new Size(140, 15);
            this.lblIncelenenBaslik.Text = "İNCELENEN";

            this.lblIncelenen.ForeColor = SinirTemasi.AcikYazi;
            this.lblIncelenen.Font = new Font("Consolas", 17F, FontStyle.Bold);
            this.lblIncelenen.Location = new Point(985, 25);
            this.lblIncelenen.Size = new Size(120, 30);
            this.lblIncelenen.Text = "0";

            this.pnlUstBilgi.Controls.AddRange(new Control[]
            {
                this.lblGiseBaslik, this.lblSeviye,
                this.lblPuanBaslik, this.lblPuan,
                this.lblSure, this.pbSure,
                this.lblCanBaslik, this.lblCan,
                this.lblIncelenenBaslik, this.lblIncelenen
            });

            // Left: Security Booth Glass Window + Passenger Slip
            this.pnlGisePenceresi.BackColor = SinirTemasi.BetonOrta;
            this.pnlGisePenceresi.Location = new Point(16, 108);
            this.pnlGisePenceresi.Size = new Size(288, 590);

            this.lblPencereBaslik.BackColor = SinirTemasi.BetonKoyu;
            this.lblPencereBaslik.ForeColor = SinirTemasi.Pirinc;
            this.lblPencereBaslik.Font = new Font("Consolas", 9F, FontStyle.Bold);
            this.lblPencereBaslik.Location = new Point(0, 0);
            this.lblPencereBaslik.Size = new Size(288, 30);
            this.lblPencereBaslik.Text = "  KONTROL PENCERESİ";
            this.lblPencereBaslik.TextAlign = ContentAlignment.MiddleLeft;

            this.pbYolcu.BackColor = Color.FromArgb(40, 42, 36);
            this.pbYolcu.Location = new Point(26, 44);
            this.pbYolcu.Size = new Size(236, 283);
            this.pbYolcu.SizeMode = PictureBoxSizeMode.Zoom;
            this.pbYolcu.TabStop = false;

            // Manila Declaration Slip beneath the window
            this.kartBeyan.Location = new Point(16, 342);
            this.kartBeyan.Size = new Size(256, 232);
            this.kartBeyan.KagitRengi = SinirTemasi.RehberKagit;
            this.kartBeyan.KenarRengi = SinirTemasi.PasaportCizgi;

            this.lblBeyanBaslik.BackColor = SinirTemasi.BetonKoyu;
            this.lblBeyanBaslik.ForeColor = SinirTemasi.AcikYazi;
            this.lblBeyanBaslik.Font = new Font("Consolas", 8.5F, FontStyle.Bold);
            this.lblBeyanBaslik.Location = new Point(0, 0);
            this.lblBeyanBaslik.Size = new Size(251, 24);
            this.lblBeyanBaslik.Text = "  YOLCU BEYANI";
            this.lblBeyanBaslik.TextAlign = ContentAlignment.MiddleLeft;

            SetupSlipField(this.lblAdSoyadBaslik, this.lblAdSoyadDeger, "AD SOYAD", 14, 34, 224);
            SetupSlipField(this.lblUlkeBaslik, this.lblUlkeDeger, "UYRUK / ÜLKE", 14, 80, 224);
            SetupSlipField(this.lblDogumBaslik, this.lblDogumDeger, "DOĞUM TARİHİ", 14, 126, 224);
            SetupSlipField(this.lblAmacBaslik, this.lblAmacDeger, "GİRİŞ AMACI", 14, 172, 224);

            this.kartBeyan.Controls.AddRange(new Control[]
            {
                this.lblBeyanBaslik,
                this.lblAdSoyadBaslik, this.lblAdSoyadDeger,
                this.lblUlkeBaslik, this.lblUlkeDeger,
                this.lblDogumBaslik, this.lblDogumDeger,
                this.lblAmacBaslik, this.lblAmacDeger
            });

            this.pnlGisePenceresi.Controls.AddRange(new Control[]
            {
                this.lblPencereBaslik, this.pbYolcu, this.kartBeyan
            });

            // Center: Inspection Desk
            this.pnlMasa.BackColor = SinirTemasi.MasaZemin;
            this.pnlMasa.Location = new Point(320, 108);
            this.pnlMasa.Size = new Size(518, 590);

            this.lblGunlukKural.BackColor = Color.FromArgb(96, 36, 36);
            this.lblGunlukKural.ForeColor = SinirTemasi.Pirinc;
            this.lblGunlukKural.Font = new Font("Consolas", 9F, FontStyle.Bold);
            this.lblGunlukKural.Location = new Point(0, 0);
            this.lblGunlukKural.Size = new Size(518, 28);
            this.lblGunlukKural.Text = "★  BUGÜNKÜ KARARNAME: YÜKLENİYOR...";
            this.lblGunlukKural.TextAlign = ContentAlignment.MiddleCenter;

            this.btnTabPasaport.Location = new Point(0, 34);
            this.btnTabPasaport.Size = new Size(168, 34);
            this.btnTabPasaport.CiftCerceveRengi = null;
            this.btnTabPasaport.Font = new Font("Consolas", 9.5F, FontStyle.Bold);
            this.btnTabPasaport.Text = "PASAPORT";
            this.btnTabPasaport.Click += (s, e) => SekmeSec(0);

            this.btnTabVize.Location = new Point(175, 34);
            this.btnTabVize.Size = new Size(168, 34);
            this.btnTabVize.CiftCerceveRengi = null;
            this.btnTabVize.Font = new Font("Consolas", 9.5F, FontStyle.Bold);
            this.btnTabVize.Text = "VİZE / SAĞLIK";
            this.btnTabVize.Click += (s, e) => SekmeSec(1);

            this.btnTabKurallar.Location = new Point(350, 34);
            this.btnTabKurallar.Size = new Size(168, 34);
            this.btnTabKurallar.CiftCerceveRengi = null;
            this.btnTabKurallar.Font = new Font("Consolas", 9.5F, FontStyle.Bold);
            this.btnTabKurallar.Text = "YÖNETMELİK";
            this.btnTabKurallar.Click += (s, e) => SekmeSec(2);

            // Passport booklet card (burgundy header + aged manila paper)
            this.pnlPasaportKagit.Location = new Point(0, 76);
            this.pnlPasaportKagit.Size = new Size(518, 434);
            this.pnlPasaportKagit.KagitRengi = SinirTemasi.PasaportKagit;
            this.pnlPasaportKagit.KenarRengi = SinirTemasi.PasaportCizgi;

            this.pnlPasaportHeader.BackColor = SinirTemasi.PasaportBordo;
            this.pnlPasaportHeader.Location = new Point(1, 1);
            this.pnlPasaportHeader.Size = new Size(511, 56);

            this.lblPasaportHeaderText.ForeColor = SinirTemasi.Pirinc;
            this.lblPasaportHeaderText.Font = new Font("Georgia", 12.5F, FontStyle.Bold);
            this.lblPasaportHeaderText.Location = new Point(22, 0);
            this.lblPasaportHeaderText.Size = new Size(470, 56);
            this.lblPasaportHeaderText.Text = "PASAPORT   •   RESMİ SEYAHAT BELGESİ";
            this.lblPasaportHeaderText.TextAlign = ContentAlignment.MiddleLeft;
            this.pnlPasaportHeader.Controls.Add(this.lblPasaportHeaderText);

            SetupPaperField(this.lblPasaportAdBaslik, this.lblPasaportAdDeger, "AD SOYAD", 26, 78, 250);
            SetupPaperField(this.lblPasaportNoBaslik, this.lblPasaportNoDeger, "PASAPORT NO", 296, 78, 195);
            SetupPaperField(this.lblPasaportDogumBaslik, this.lblPasaportDogumDeger, "DOĞUM TARİHİ", 26, 152, 220);
            SetupPaperField(this.lblMeslekBaslik, this.lblMeslekDeger, "MESLEK", 296, 152, 195);
            SetupPaperField(this.lblVerilisBaslik, this.lblVerilisDeger, "VERİLİŞ TARİHİ", 26, 226, 220);
            SetupPaperField(this.lblGecerlilikBaslik, this.lblGecerlilikDeger, "SON GEÇERLİLİK", 296, 226, 195);

            this.damgaRozeti.Location = new Point(62, 314);
            this.damgaRozeti.Size = new Size(390, 96);

            this.pnlPasaportKagit.Controls.AddRange(new Control[]
            {
                this.pnlPasaportHeader,
                this.lblPasaportAdBaslik, this.lblPasaportAdDeger,
                this.lblPasaportNoBaslik, this.lblPasaportNoDeger,
                this.lblPasaportDogumBaslik, this.lblPasaportDogumDeger,
                this.lblMeslekBaslik, this.lblMeslekDeger,
                this.lblVerilisBaslik, this.lblVerilisDeger,
                this.lblGecerlilikBaslik, this.lblGecerlilikDeger,
                this.damgaRozeti
            });

            // Visa slip card (mint-sage paper + forest green header)
            this.pnlVizeKagit.Location = new Point(0, 76);
            this.pnlVizeKagit.Size = new Size(518, 434);
            this.pnlVizeKagit.KagitRengi = SinirTemasi.VizeKagit;
            this.pnlVizeKagit.KenarRengi = SinirTemasi.VizeCizgi;
            this.pnlVizeKagit.Visible = false;

            this.pnlVizeHeader.BackColor = SinirTemasi.VizeYesil;
            this.pnlVizeHeader.Location = new Point(1, 1);
            this.pnlVizeHeader.Size = new Size(511, 56);

            this.lblVizeHeaderText.ForeColor = Color.FromArgb(228, 236, 218);
            this.lblVizeHeaderText.Font = new Font("Georgia", 12.5F, FontStyle.Bold);
            this.lblVizeHeaderText.Location = new Point(22, 0);
            this.lblVizeHeaderText.Size = new Size(470, 56);
            this.lblVizeHeaderText.Text = "VİZE VE SAĞLIK BELGESİ   •   SINIR KAYDI";
            this.lblVizeHeaderText.TextAlign = ContentAlignment.MiddleLeft;
            this.pnlVizeHeader.Controls.Add(this.lblVizeHeaderText);

            SetupPaperField(this.lblVizeDurumBaslik, this.lblVizeDurumDeger, "VİZE DURUMU", 30, 82, 440);
            SetupPaperField(this.lblVizeUlkeBaslik, this.lblVizeUlkeDeger, "VİZE ÜLKESİ", 30, 166, 440);
            SetupPaperField(this.lblSaglikBaslik, this.lblSaglikDeger, "SAĞLIK BELGESİ", 30, 250, 440);

            this.lblVizeBilgi.ForeColor = SinirTemasi.MurekkepSoluk;
            this.lblVizeBilgi.Font = new Font("Consolas", 8.5F, FontStyle.Regular);
            this.lblVizeBilgi.Location = new Point(30, 336);
            this.lblVizeBilgi.Size = new Size(446, 66);
            this.lblVizeBilgi.Text = "NOT: Seviye 2'de vize durumu 'Geçerli' olmalı ve ülkeyle eşleşmelidir. Sağlık belgesi günlük kararnameyle zorunlu tutulabilir.";

            this.pnlVizeKagit.Controls.AddRange(new Control[]
            {
                this.pnlVizeHeader,
                this.lblVizeDurumBaslik, this.lblVizeDurumDeger,
                this.lblVizeUlkeBaslik, this.lblVizeUlkeDeger,
                this.lblSaglikBaslik, this.lblSaglikDeger,
                this.lblVizeBilgi
            });

            // Rulebook parchment card
            this.pnlKurallarKagit.Location = new Point(0, 76);
            this.pnlKurallarKagit.Size = new Size(518, 434);
            this.pnlKurallarKagit.KagitRengi = SinirTemasi.RehberKagit;
            this.pnlKurallarKagit.KenarRengi = SinirTemasi.PasaportCizgi;
            this.pnlKurallarKagit.Visible = false;

            this.lblKurallarHeader.BackColor = SinirTemasi.BetonKoyu;
            this.lblKurallarHeader.ForeColor = SinirTemasi.Pirinc;
            this.lblKurallarHeader.Font = new Font("Consolas", 10.5F, FontStyle.Bold);
            this.lblKurallarHeader.Location = new Point(1, 1);
            this.lblKurallarHeader.Size = new Size(511, 40);
            this.lblKurallarHeader.Text = "  SINIR KONTROL YÖNETMELİĞİ";
            this.lblKurallarHeader.TextAlign = ContentAlignment.MiddleLeft;

            this.lstKurallar.BackColor = SinirTemasi.RehberKagit;
            this.lstKurallar.ForeColor = SinirTemasi.MurekkepKoyu;
            this.lstKurallar.BorderStyle = BorderStyle.None;
            this.lstKurallar.Font = new Font("Consolas", 9.5F, FontStyle.Regular);
            this.lstKurallar.ItemHeight = 28;
            this.lstKurallar.HorizontalScrollbar = true;
            this.lstKurallar.Location = new Point(18, 56);
            this.lstKurallar.Size = new Size(478, 378);

            this.pnlKurallarKagit.Controls.AddRange(new Control[] { this.lblKurallarHeader, this.lstKurallar });

            // Heavy rubber stamp decision buttons right under the document desk
            this.btnOnayla.Location = new Point(0, 520);
            this.btnOnayla.Size = new Size(250, 66);
            this.btnOnayla.AnaRenk = SinirTemasi.OnayYesil;
            this.btnOnayla.HoverRenk = SinirTemasi.OnayYesilHover;
            this.btnOnayla.Font = new Font("Consolas", 12.5F, FontStyle.Bold);
            this.btnOnayla.Text = "ONAYLA  [O]";
            this.btnOnayla.Click += new System.EventHandler(this.btnOnayla_Click);

            this.btnReddet.Location = new Point(268, 520);
            this.btnReddet.Size = new Size(250, 66);
            this.btnReddet.AnaRenk = SinirTemasi.RedKirmizi;
            this.btnReddet.HoverRenk = SinirTemasi.RedKirmiziHover;
            this.btnReddet.Font = new Font("Consolas", 12.5F, FontStyle.Bold);
            this.btnReddet.Text = "REDDET  [R]";
            this.btnReddet.Click += new System.EventHandler(this.btnReddet_Click);

            this.pnlMasa.Controls.AddRange(new Control[]
            {
                this.lblGunlukKural,
                this.btnTabPasaport, this.btnTabVize, this.btnTabKurallar,
                this.pnlPasaportKagit, this.pnlVizeKagit, this.pnlKurallarKagit,
                this.btnOnayla, this.btnReddet
            });

            // Right: Olive CRT Baggage Inspection Manifest
            this.pnlBavulKasa.BackColor = SinirTemasi.BetonOrta;
            this.pnlBavulKasa.Location = new Point(854, 108);
            this.pnlBavulKasa.Size = new Size(290, 590);

            this.lblBavulBaslik.BackColor = SinirTemasi.BetonKoyu;
            this.lblBavulBaslik.ForeColor = SinirTemasi.Pirinc;
            this.lblBavulBaslik.Font = new Font("Consolas", 9F, FontStyle.Bold);
            this.lblBavulBaslik.Location = new Point(0, 0);
            this.lblBavulBaslik.Size = new Size(290, 30);
            this.lblBavulBaslik.Text = "  BAVUL ARAMASI";
            this.lblBavulBaslik.TextAlign = ContentAlignment.MiddleLeft;

            this.tvBavul.BackColor = SinirTemasi.EkranZemin;
            this.tvBavul.ForeColor = SinirTemasi.EkranYazi;
            this.tvBavul.BorderStyle = BorderStyle.FixedSingle;
            this.tvBavul.ContextMenuStrip = this.cmsBavul;
            this.tvBavul.Font = new Font("Consolas", 10F, FontStyle.Regular);
            this.tvBavul.HideSelection = false;
            this.tvBavul.ItemHeight = 30;
            this.tvBavul.LineColor = SinirTemasi.PirincSoluk;
            this.tvBavul.Location = new Point(14, 44);
            this.tvBavul.Size = new Size(262, 502);
            this.tvBavul.NodeMouseClick += new TreeNodeMouseClickEventHandler(this.tvBavul_NodeMouseClick);

            this.lblBavulIpucu.ForeColor = SinirTemasi.SolukYazi;
            this.lblBavulIpucu.Font = new Font("Consolas", 8F, FontStyle.Regular);
            this.lblBavulIpucu.Location = new Point(14, 556);
            this.lblBavulIpucu.Size = new Size(262, 22);
            this.lblBavulIpucu.Text = "Sağ tık: Şüpheli işaretle";

            this.pnlBavulKasa.Controls.AddRange(new Control[]
            {
                this.lblBavulBaslik, this.tvBavul, this.lblBavulIpucu
            });

            // Context menu
            this.cmsBavul.Items.Add(this.menuSupheliIsaretle);
            this.menuSupheliIsaretle.Text = "Şüpheli Olarak İşaretle";
            this.menuSupheliIsaretle.Click += new System.EventHandler(this.menuSupheliIsaretle_Click);

            // StatusStrip
            this.statusOyun.Items.AddRange(new ToolStripItem[] { this.lblDurum, this.lblMemur });
            this.statusOyun.Location = new Point(0, 710);
            this.statusOyun.Size = new Size(1160, 24);
            this.lblDurum.Spring = true;
            this.lblDurum.TextAlign = ContentAlignment.MiddleLeft;
            this.lblDurum.Text = "Belgeler inceleniyor...";
            this.lblMemur.Text = "MEMUR: Kullanıcı";

            // Timer & NotifyIcon
            this.tmrOyun.Interval = 1000;
            this.tmrOyun.Tick += new System.EventHandler(this.tmrOyun_Tick);
            this.notifyUyari.Icon = SystemIcons.Information;
            this.notifyUyari.Text = "Sınır Kontrol Oyunu";
            this.notifyUyari.Visible = false;

            // Form
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = SinirTemasi.MasaZemin;
            this.ClientSize = new Size(1160, 734);
            this.Controls.AddRange(new Control[]
            {
                this.pnlBavulKasa, this.pnlMasa, this.pnlGisePenceresi,
                this.pnlUstBilgi, this.menuOyun, this.statusOyun
            });
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MainMenuStrip = this.menuOyun;
            this.MaximizeBox = false;
            this.Name = "FrmOyun";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Sınır Kontrol — Gümrük Kontrol Gişesi";
            this.FormClosed += new FormClosedEventHandler(this.FrmOyun_FormClosed);
            this.KeyDown += new KeyEventHandler(this.FrmOyun_KeyDown);

            ((System.ComponentModel.ISupportInitialize)(this.pbYolcu)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private static void SetupSlipField(Label baslik, Label deger, string metin, int x, int y, int genislik)
        {
            baslik.ForeColor = SinirTemasi.MurekkepSoluk;
            baslik.Font = new Font("Consolas", 7.25F, FontStyle.Bold);
            baslik.Location = new Point(x, y);
            baslik.Size = new Size(genislik, 14);
            baslik.Text = metin;

            deger.ForeColor = SinirTemasi.MurekkepKoyu;
            deger.Font = new Font("Consolas", 10.5F, FontStyle.Bold);
            deger.Location = new Point(x, y + 14);
            deger.Size = new Size(genislik, 22);
            deger.Text = "—";
        }

        private static void SetupPaperField(Label baslik, Label deger, string metin, int x, int y, int genislik)
        {
            baslik.ForeColor = SinirTemasi.MurekkepSoluk;
            baslik.Font = new Font("Consolas", 8F, FontStyle.Bold);
            baslik.Location = new Point(x, y);
            baslik.Size = new Size(genislik, 16);
            baslik.Text = metin;

            deger.ForeColor = SinirTemasi.MurekkepKoyu;
            deger.Font = new Font("Consolas", 12.5F, FontStyle.Bold);
            deger.Location = new Point(x, y + 17);
            deger.Size = new Size(genislik, 28);
            deger.Text = "—";
        }
    }
}
