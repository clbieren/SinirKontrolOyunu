using System;
using System.Drawing;
using System.Windows.Forms;
using SinirKontrolOyunu.Services;

namespace SinirKontrolOyunu.Forms
{
    public partial class FrmOyunRehberi : Form
    {
        private readonly int _seviye;

        public FrmOyunRehberi()
            : this(1)
        {
        }

        public FrmOyunRehberi(int seviye)
        {
            if (seviye != 1 && seviye != 2)
            {
                throw new ArgumentOutOfRangeException(nameof(seviye), "Seviye 1 veya 2 olmalıdır.");
            }

            InitializeComponent();
            _seviye = seviye;
            TemaUygula();
            SeviyeBilgileriniAyarla();
        }

        private void TemaUygula()
        {
            SinirTemasi.CiftTamponAc(this);
            BackColor = SinirTemasi.MasaZemin;
            pnlBaslik.BackColor = SinirTemasi.BetonKoyu;
            pnlBaslik.Paint += (s, e) =>
            {
                using (Pen alt = new Pen(SinirTemasi.Pirinc, 2f))
                {
                    e.Graphics.DrawLine(alt, 0, pnlBaslik.Height - 1, pnlBaslik.Width, pnlBaslik.Height - 1);
                }
            };
            lblBaslik.ForeColor = SinirTemasi.Pirinc;
            lblBaslik.Font = new Font("Georgia", 17F, FontStyle.Bold);
            lblAltBaslik.ForeColor = SinirTemasi.AcikYazi;

            Panel[] kartlar = { pnlBelgeler, pnlEkKontroller, pnlKarar };
            Color[] kagitlar = { SinirTemasi.PasaportKagit, SinirTemasi.VizeKagit, SinirTemasi.RehberKagit };
            Color[] seritler = { SinirTemasi.PasaportBordo, SinirTemasi.VizeYesil, SinirTemasi.BetonKoyu };

            for (int i = 0; i < kartlar.Length; i++)
            {
                Color serit = seritler[i];
                kartlar[i].BorderStyle = BorderStyle.None;
                kartlar[i].BackColor = kagitlar[i];
                kartlar[i].Paint += (s, e) =>
                {
                    Control c = (Control)s;
                    using (SolidBrush br = new SolidBrush(serit))
                    {
                        e.Graphics.FillRectangle(br, 0, 0, c.Width, 4);
                    }
                    using (Pen p = new Pen(SinirTemasi.DemirCerceve, 1.5f))
                    {
                        e.Graphics.DrawRectangle(p, 0, 0, c.Width - 1, c.Height - 1);
                    }
                };
            }

            foreach (Label b in new[] { lblBelgelerBaslik, lblEkKontrollerBaslik, lblKararBaslik })
            {
                b.ForeColor = SinirTemasi.MurekkepKoyu;
                b.Font = new Font("Consolas", 10F, FontStyle.Bold);
            }
            foreach (Label m in new[] { lblBelgelerMetin, lblEkKontrollerMetin, lblKararMetin })
            {
                m.ForeColor = SinirTemasi.MurekkepSoluk;
            }
            lblSureBilgi.ForeColor = SinirTemasi.Pirinc;

            UiTema.ButonStille(btnBasla, SinirTemasi.OnayYesil, SinirTemasi.OnayYesilHover, SinirTemasi.AcikYazi, SinirTemasi.BetonKoyu);
            UiTema.ButonStille(btnVazgec, SinirTemasi.BetonOrta, Color.FromArgb(62, 65, 56), SinirTemasi.AcikYazi, SinirTemasi.DemirCerceve);
        }

        private void SeviyeBilgileriniAyarla()
        {
            if (_seviye == 1)
            {
                lblAltBaslik.Text = "Seviye 1  •  Temel kontrol  •  Pasaport bilgilerini karşılaştırın.";
                lblBelgelerMetin.Text =
                    "Ad-soyad ve doğum tarihi yolcuyla eşleşmeli. No: P + 8 rakam. Veriliş tarihi gelecekte olamaz; " +
                    "son geçerlilik, verilişten sonra en çok 10 yıl olmalı ve bugün/sonrası olmalı. Kolechia'ya giriş yok.";
                lblEkKontrollerBaslik.Text = "2  |  VİZE VE BAVUL";
                lblEkKontrollerMetin.Text =
                    "Bu seviyede vize geçerli kabul edilir; bavul kontrolü yapılmaz. Meslek ve giriş amacı bilgi amaçlıdır.";
                lblSureBilgi.Text = "90 saniye  |  3 hata hakkı";
                return;
            }

            lblAltBaslik.Text = "Seviye 2  •  Detaylı denetim  •  Belgeleri ve bavulu birlikte kontrol edin.";
            lblBelgelerMetin.Text =
                "Pasaport kimliği, numara biçimi ve tarih aralığı Seviye 1 ile aynıdır. Ayrıca Kolechia vatandaşını reddedin.";
            lblEkKontrollerBaslik.Text = "2  |  VİZEYİ VE BAVULU İNCELE";
            lblEkKontrollerMetin.Text =
                "Vize durumu 'Geçerli' olmalı ve vize ülkesi yolcunun ülkesiyle eşleşmeli. " +
                "Bavulda kategori adının yanındaki oka tıklayıp bölmeleri tek tek açın. " +
                "Gizli Bölme'de Sahte Evrak, Kaçak Elektronik veya Şüpheli Paket varsa REDDET. " +
                "Bir eşyayı işaretlemek için sağ tıklayın.";
            lblSureBilgi.Text = "60 saniye  |  3 hata hakkı";
        }
    }
}
