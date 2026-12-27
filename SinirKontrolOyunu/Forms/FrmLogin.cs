using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using SinirKontrolOyunu.Database;
using SinirKontrolOyunu.Models;
using SinirKontrolOyunu.Services;

namespace SinirKontrolOyunu.Forms
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
            TemaUygula();
            SekmeDegistir(true);
        }

        private void TemaUygula()
        {
            SinirTemasi.CiftTamponAc(this);

            // Sol panel sağ kenarında pirinç şerit
            pnlSol.Paint += (s, e) =>
            {
                using (Pen sag = new Pen(SinirTemasi.PirincSoluk, 2f))
                {
                    e.Graphics.DrawLine(sag, pnlSol.Width - 1, 0, pnlSol.Width - 1, pnlSol.Height);
                }
            };

            // Amblem çift pirinç çerçeve
            lblAmblem.Paint += (s, e) =>
            {
                using (Pen dis = new Pen(SinirTemasi.Pirinc, 2f))
                using (Pen ic = new Pen(SinirTemasi.PirincSoluk, 1f))
                {
                    e.Graphics.DrawRectangle(dis, 1, 1, lblAmblem.Width - 3, lblAmblem.Height - 3);
                    e.Graphics.DrawRectangle(ic, 6, 6, lblAmblem.Width - 13, lblAmblem.Height - 13);
                }
            };
        }

        private void btnSekmeGiris_Click(object sender, EventArgs e)
        {
            SekmeDegistir(true);
        }

        private void btnSekmeKayit_Click(object sender, EventArgs e)
        {
            SekmeDegistir(false);
        }

        private void SekmeDegistir(bool girisModu)
        {
            pnlGiris.Visible = girisModu;
            pnlKayit.Visible = !girisModu;
            AcceptButton = girisModu ? (IButtonControl)btnGiris : btnKayit;

            btnSekmeGiris.AnaRenk = girisModu ? SinirTemasi.PasaportBordo : SinirTemasi.BetonOrta;
            btnSekmeGiris.HoverRenk = girisModu ? Color.FromArgb(124, 48, 48) : Color.FromArgb(62, 65, 56);
            btnSekmeGiris.YaziRengi = girisModu ? SinirTemasi.Pirinc : SinirTemasi.SolukYazi;

            btnSekmeKayit.AnaRenk = !girisModu ? SinirTemasi.PasaportBordo : SinirTemasi.BetonOrta;
            btnSekmeKayit.HoverRenk = !girisModu ? Color.FromArgb(124, 48, 48) : Color.FromArgb(62, 65, 56);
            btnSekmeKayit.YaziRengi = !girisModu ? SinirTemasi.Pirinc : SinirTemasi.SolukYazi;

            btnSekmeGiris.Invalidate();
            btnSekmeKayit.Invalidate();

            if (girisModu)
            {
                txtGirisKullanici.Focus();
            }
            else
            {
                txtKayitKullanici.Focus();
            }
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtGirisKullanici.Text.Trim();
            string sifre = txtGirisSifre.Text;

            if (string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrWhiteSpace(sifre))
            {
                MessageBox.Show(this, "Kullanıcı adı ve şifre boş bırakılamaz.", "Eksik Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Kullanici kullanici;
            try
            {
                kullanici = DbHelper.GirisYap(kullaniciAdi, sifre);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Giriş sırasında veritabanına erişilemedi.\n\nAyrıntı: " + ex.Message,
                    "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (kullanici == null)
            {
                MessageBox.Show(this, "Kullanıcı adı veya şifre hatalı.", "Giriş Başarısız",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtGirisSifre.Clear();
                txtGirisSifre.Focus();
                return;
            }

            Oturum.AktifKullaniciId = kullanici.Id;
            Oturum.AktifKullaniciAdi = kullanici.KullaniciAdi;
            Oturum.SonOyunLoglari = new List<VardiyaLog>();

            FrmAnaMenu anaMenu = new FrmAnaMenu(kullanici.Id, kullanici.KullaniciAdi);
            anaMenu.FormClosed += (s, args) => Close();
            Hide();
            anaMenu.Show();
        }

        private void btnKayit_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtKayitKullanici.Text.Trim();
            string sifre = txtKayitSifre.Text;
            string sifreTekrar = txtKayitSifreTekrar.Text;

            if (string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrWhiteSpace(sifre) ||
                string.IsNullOrWhiteSpace(sifreTekrar))
            {
                MessageBox.Show(this, "Tüm alanları doldurun.", "Eksik Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!string.Equals(sifre, sifreTekrar, StringComparison.Ordinal))
            {
                MessageBox.Show(this, "Girilen şifreler uyuşmuyor.", "Şifre Uyuşmazlığı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtKayitSifreTekrar.Clear();
                txtKayitSifreTekrar.Focus();
                return;
            }

            string hataMesaji;
            if (!DbHelper.KayitOl(kullaniciAdi, sifre, out hataMesaji))
            {
                MessageBox.Show(this, hataMesaji, "Kayıt Başarısız",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show(this, "Kayıt başarılı. Giriş sekmesinden oturum açabilirsiniz.", "Kayıt Tamamlandı",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtGirisKullanici.Text = kullaniciAdi;
            txtKayitKullanici.Clear();
            txtKayitSifre.Clear();
            txtKayitSifreTekrar.Clear();
            SekmeDegistir(true);
            txtGirisSifre.Focus();
        }
    }
}
