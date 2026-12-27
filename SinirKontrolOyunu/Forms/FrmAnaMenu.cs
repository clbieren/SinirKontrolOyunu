using System;
using System.Drawing;
using System.Windows.Forms;
using SinirKontrolOyunu.Models;
using SinirKontrolOyunu.Services;

namespace SinirKontrolOyunu.Forms
{
    public partial class FrmAnaMenu : Form
    {
        private readonly int _kullaniciId;
        private readonly string _kullaniciAdi;

        public FrmAnaMenu()
            : this(Oturum.AktifKullaniciId, Oturum.AktifKullaniciAdi ?? string.Empty)
        {
        }

        public FrmAnaMenu(int kullaniciId, string kullaniciAdi)
        {
            InitializeComponent();
            _kullaniciId = kullaniciId;
            _kullaniciAdi = kullaniciAdi ?? string.Empty;
            lblHosgeldin.Text = "Hoş geldiniz, " + _kullaniciAdi;
            TemaUygula();
        }

        private void TemaUygula()
        {
            SinirTemasi.CiftTamponAc(this);
            BackColor = SinirTemasi.MasaZemin;
            SinirTemasi.MenuStille(menuAna);
            pnlBaslik.BackColor = SinirTemasi.BetonKoyu;
            pnlBaslik.Paint += (s, e) =>
            {
                using (Pen alt = new Pen(SinirTemasi.Pirinc, 2f))
                {
                    e.Graphics.DrawLine(alt, 0, pnlBaslik.Height - 1, pnlBaslik.Width, pnlBaslik.Height - 1);
                }
            };
            lblMarka.ForeColor = SinirTemasi.Pirinc;
            lblMarka.Font = new Font("Consolas", 8.5F, FontStyle.Bold);
            lblHosgeldin.ForeColor = SinirTemasi.AcikYazi;
            lblHosgeldin.Font = new Font("Georgia", 19F, FontStyle.Bold);
            lblAciklama.ForeColor = SinirTemasi.SolukYazi;
            lblVardiyaDurum.BackColor = SinirTemasi.OnayYesil;
            lblVardiyaDurum.ForeColor = SinirTemasi.AcikYazi;

            lblModBaslik.ForeColor = SinirTemasi.Pirinc;
            lblModBaslik.Font = new Font("Consolas", 11F, FontStyle.Bold);
            lblRaporlarBaslik.ForeColor = SinirTemasi.SolukYazi;
            lblRaporlarBaslik.Font = new Font("Consolas", 9F, FontStyle.Bold);
            lblAltBilgi.ForeColor = SinirTemasi.SolukYazi;

            pnlSeviye1.BorderStyle = BorderStyle.None;
            pnlSeviye1.BackColor = SinirTemasi.PasaportKagit;
            pnlSeviye1Vurgu.BackColor = SinirTemasi.PasaportBordo;
            lblSeviye1Numara.BackColor = SinirTemasi.PasaportBordo;
            lblSeviye1Numara.ForeColor = SinirTemasi.Pirinc;
            lblSeviye1Baslik.ForeColor = SinirTemasi.MurekkepKoyu;
            lblSeviye1Baslik.Font = new Font("Georgia", 13F, FontStyle.Bold);
            lblSeviye1Aciklama.ForeColor = SinirTemasi.MurekkepSoluk;
            lblSeviye1Sure.ForeColor = SinirTemasi.MurekkepKoyu;

            pnlSeviye2.BorderStyle = BorderStyle.None;
            pnlSeviye2.BackColor = SinirTemasi.VizeKagit;
            pnlSeviye2Vurgu.BackColor = SinirTemasi.VizeYesil;
            lblSeviye2Numara.BackColor = SinirTemasi.VizeYesil;
            lblSeviye2Numara.ForeColor = SinirTemasi.AcikYazi;
            lblSeviye2Baslik.ForeColor = SinirTemasi.MurekkepKoyu;
            lblSeviye2Baslik.Font = new Font("Georgia", 13F, FontStyle.Bold);
            lblSeviye2Aciklama.ForeColor = SinirTemasi.MurekkepSoluk;
            lblSeviye2Sure.ForeColor = SinirTemasi.MurekkepKoyu;

            PaintEventHandler belgeKenar = (s, e) =>
            {
                Control c = (Control)s;
                using (Pen p = new Pen(SinirTemasi.DemirCerceve, 2f))
                {
                    e.Graphics.DrawRectangle(p, 0, 0, c.Width - 1, c.Height - 1);
                }
            };
            pnlSeviye1.Paint += belgeKenar;
            pnlSeviye2.Paint += belgeKenar;

            UiTema.ButonStille(btnSeviye1, SinirTemasi.PasaportBordo, Color.FromArgb(124, 48, 48), SinirTemasi.Pirinc, SinirTemasi.BetonKoyu);
            UiTema.ButonStille(btnSeviye2, SinirTemasi.VizeYesil, Color.FromArgb(56, 98, 62), SinirTemasi.AcikYazi, SinirTemasi.BetonKoyu);
            UiTema.ButonStille(btnSkorlar, SinirTemasi.BetonOrta, Color.FromArgb(62, 65, 56), SinirTemasi.AcikYazi, SinirTemasi.DemirCerceve);
            UiTema.ButonStille(btnIstatistikler, SinirTemasi.BetonOrta, Color.FromArgb(62, 65, 56), SinirTemasi.AcikYazi, SinirTemasi.DemirCerceve);
            UiTema.ButonStille(btnCikis, SinirTemasi.RedKirmizi, SinirTemasi.RedKirmiziHover, SinirTemasi.AcikYazi, SinirTemasi.BetonKoyu);
        }

        private void MenuSeviye1_Click(object sender, EventArgs e)
        {
            OyunuBaslat(1);
        }

        private void MenuSeviye2_Click(object sender, EventArgs e)
        {
            OyunuBaslat(2);
        }

        private void OyunuBaslat(int seviye)
        {
            using (FrmOyunRehberi rehber = new FrmOyunRehberi(seviye))
            {
                if (rehber.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }
            }

            FrmOyun oyun = new FrmOyun(_kullaniciId, _kullaniciAdi, seviye);
            AltFormuAc(oyun);
        }

        private void MenuSkorlar_Click(object sender, EventArgs e)
        {
            AltFormuAc(new FrmSkorlar());
        }

        private void MenuGrafikler_Click(object sender, EventArgs e)
        {
            AltFormuAc(new FrmGrafik(_kullaniciId, _kullaniciAdi));
        }

        private void AltFormuAc(Form altForm)
        {
            altForm.FormClosed += (s, args) =>
            {
                if (!IsDisposed)
                {
                    Show();
                    Activate();
                }
            };

            Hide();
            altForm.Show();
        }

        private void MenuCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void MenuKurallar_Click(object sender, EventArgs e)
        {
            const string kurallar =
                "Amaç: Sınırdan geçiş yapmak isteyen yolcuların belgelerini inceleyip doğru karar vermektir.\n\n" +
                "Seviye 1 - Temel Kontrol: 90 saniye ve 3 hata hakkınız vardır. Yalnızca pasaport geçerlilik tarihini ve yolcunun Kolechia vatandaşı olup olmadığını kontrol edin. Vize geçerli, bavul temiz kabul edilir.\n\n" +
                "Seviye 2 - Detaylı Gümrük Denetimi: 60 saniye ve 3 hata hakkınız vardır. Pasaport ve ülke kontrolüne ek olarak vizenin geçerliliğini/ülkesini ve bavuldaki Gizli Bölme içeriğini inceleyin. Yasaklı eşyalar Sahte Evrak, Kaçak Elektronik ve Şüpheli Paket'tir.\n\n" +
                "Doğru karar +100 puan kazandırır. Yanlış karar -50 puan ve bir hata hakkı kaybettirir. Puan sıfırın altına düşmez.";

            MessageBox.Show(this, kurallar, "Oyun Kuralları", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
