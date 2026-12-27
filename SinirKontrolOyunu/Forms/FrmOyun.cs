using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using SinirKontrolOyunu.Database;
using SinirKontrolOyunu.Models;
using SinirKontrolOyunu.Services;

namespace SinirKontrolOyunu.Forms
{
    public partial class FrmOyun : Form
    {
        private const int BaslangicCan = 3;
        private const int DogruKararPuani = 100;
        private const int YanlisKararCezasi = 50;
        private const int SonSureUyariEsigi = 15;

        private readonly int _kullaniciId;
        private readonly string _kullaniciAdi;
        private readonly System.Windows.Forms.Timer _gecisTimer;
        private Yolcu _aktifYolcu;
        private GunlukKural _gunlukKural;
        private int _seviye;
        private int _baslangicSuresi;
        private int _kalanSure;
        private int _puan;
        private int _can;
        private int _dogruSayisi;
        private int _yanlisSayisi;
        private int _incelenenSayisi;
        private bool _oyunBitti;
        private bool _sonSureUyarisiGosterildi;

        public FrmOyun()
        {
            InitializeComponent();
            _kullaniciId = Oturum.AktifKullaniciId;
            _kullaniciAdi = Oturum.AktifKullaniciAdi ?? string.Empty;
            _seviye = 1;
            _gecisTimer = new System.Windows.Forms.Timer { Interval = 700 };
            _gecisTimer.Tick += new EventHandler(gecisTimer_Tick);
            TasarimVarsayilanlariniAyarla();
        }

        public FrmOyun(int kullaniciId, string kullaniciAdi, int seviye)
        {
            if (seviye != 1 && seviye != 2)
            {
                throw new ArgumentOutOfRangeException(nameof(seviye), "Seviye 1 veya 2 olmalıdır.");
            }

            InitializeComponent();
            _kullaniciId = kullaniciId;
            _kullaniciAdi = kullaniciAdi ?? string.Empty;
            _seviye = seviye;
            _gecisTimer = new System.Windows.Forms.Timer { Interval = 700 };
            _gecisTimer.Tick += new EventHandler(gecisTimer_Tick);
            TasarimVarsayilanlariniAyarla();
            VardiyaBaslat();
        }

        private void TasarimVarsayilanlariniAyarla()
        {
            SinirTemasi.CiftTamponAc(this);
            SinirTemasi.MenuStille(menuOyun);
            SinirTemasi.DurumCubuguStille(statusOyun);

            pnlUstBilgi.Paint += (s, e) =>
            {
                using (Pen alt = new Pen(SinirTemasi.PirincSoluk, 2f))
                {
                    e.Graphics.DrawLine(alt, 0, pnlUstBilgi.Height - 1, pnlUstBilgi.Width, pnlUstBilgi.Height - 1);
                }
            };

            PaintEventHandler kasaKenar = (s, e) =>
            {
                Control c = (Control)s;
                using (Pen p = new Pen(SinirTemasi.MasaKenar, 2f))
                {
                    e.Graphics.DrawRectangle(p, 0, 0, c.Width - 1, c.Height - 1);
                }
            };
            pnlGisePenceresi.Paint += kasaKenar;
            pnlBavulKasa.Paint += kasaKenar;

            pnlPasaportKagit.Paint += (s, e) =>
            {
                using (Pen cizgi = new Pen(SinirTemasi.PasaportCizgi, 1f))
                {
                    e.Graphics.DrawLine(cizgi, 26, 134, 488, 134);
                    e.Graphics.DrawLine(cizgi, 26, 208, 488, 208);
                    e.Graphics.DrawLine(cizgi, 26, 282, 488, 282);
                }
            };

            pnlVizeKagit.Paint += (s, e) =>
            {
                using (Pen cizgi = new Pen(SinirTemasi.VizeCizgi, 1f))
                {
                    e.Graphics.DrawLine(cizgi, 30, 146, 484, 146);
                    e.Graphics.DrawLine(cizgi, 30, 230, 484, 230);
                    e.Graphics.DrawLine(cizgi, 30, 314, 484, 314);
                }
            };

            SekmeSec(0);
            damgaRozeti.DurumAyarla(null);
            lblMemur.Text = "MEMUR: " + _kullaniciAdi.ToUpperInvariant();
            lblMemur.ForeColor = SinirTemasi.Pirinc;
            lblDurum.Text = "Belgeler inceleniyor...  |  Kısayollar: [O] Onayla  •  [R] Reddet";
            notifyUyari.Visible = false;
            KurallariGoster();
        }

        private void SekmeSec(int indeks)
        {
            pnlPasaportKagit.Visible = indeks == 0;
            pnlVizeKagit.Visible = indeks == 1;
            pnlKurallarKagit.Visible = indeks == 2;

            MuhurButonu[] butonlar = { btnTabPasaport, btnTabVize, btnTabKurallar };
            Color[] aktifRenkler = { SinirTemasi.PasaportBordo, SinirTemasi.VizeYesil, SinirTemasi.BetonKoyu };

            for (int i = 0; i < butonlar.Length; i++)
            {
                bool aktif = i == indeks;
                butonlar[i].AnaRenk = aktif ? aktifRenkler[i] : SinirTemasi.BetonOrta;
                butonlar[i].HoverRenk = aktif ? ControlPaint.Light(aktifRenkler[i], 0.12f) : Color.FromArgb(68, 71, 62);
                butonlar[i].YaziRengi = aktif ? SinirTemasi.Pirinc : SinirTemasi.SolukYazi;
                butonlar[i].Invalidate();
            }
        }

        private void VardiyaBaslat()
        {
            tmrOyun.Stop();
            _gecisTimer.Stop();
            _aktifYolcu = null;
            _oyunBitti = false;
            _sonSureUyarisiGosterildi = false;
            _puan = 0;
            _can = BaslangicCan;
            _dogruSayisi = 0;
            _yanlisSayisi = 0;
            _incelenenSayisi = 0;
            _baslangicSuresi = _seviye == 1 ? 90 : 60;
            _kalanSure = _baslangicSuresi;
            _gunlukKural = GunlukKural.RastgeleOlustur();
            lblGunlukKural.Text = "★  " + _gunlukKural.KisaEtiket;
            Oturum.SonOyunLoglari = new List<VardiyaLog>();

            damgaRozeti.DurumAyarla(null);
            SekmeSec(0);
            lblSure.ForeColor = SinirTemasi.AcikYazi;
            lblDurum.Text = "Belgeler inceleniyor...  |  Kısayollar: [O] Onayla  •  [R] Reddet";
            btnOnayla.Enabled = true;
            btnReddet.Enabled = true;
            lblSeviye.Text = "SEVİYE " + _seviye;
            lblBavulBaslik.Text = _seviye == 1 ? "  BAVUL (PASİF - TEMİZ)" : "  BAVUL ARAMASI";
            tvBavul.Enabled = _seviye == 2;
            KurallariGoster();
            SayaclariGuncelle();
            YolcuGetir();

            notifyUyari.Visible = true;
            notifyUyari.BalloonTipTitle = _gunlukKural.Baslik;
            notifyUyari.BalloonTipText = _gunlukKural.Aciklama;
            notifyUyari.ShowBalloonTip(4000);
            tmrOyun.Start();
        }

        private void KurallariGoster()
        {
            lstKurallar.Items.Clear();
            if (_gunlukKural != null)
            {
                lstKurallar.Items.Add("★ " + _gunlukKural.Baslik);
                lstKurallar.Items.Add("  " + _gunlukKural.Aciklama);
                lstKurallar.Items.Add("────────────────────────────────────────");
            }
            lstKurallar.Items.Add("1. Ad-soyad ve doğum tarihi pasaportla eşleşmeli.");
            lstKurallar.Items.Add("2. Pasaport no: P + 8 rakam biçiminde olmalı.");
            lstKurallar.Items.Add("3. Veriliş tarihi bugün veya daha önce olmalı.");
            lstKurallar.Items.Add("4. Son geçerlilik verilişten sonra olmalı.");
            lstKurallar.Items.Add("5. Pasaport geçerliliği 10 yılı aşmamalı.");
            lstKurallar.Items.Add("6. Son geçerlilik bugün veya sonrası olmalı.");
            lstKurallar.Items.Add("7. KOLECHIA vatandaşlarının girişi yasaktır.");
            lstKurallar.HorizontalExtent = 600;

            if (_seviye == 1)
            {
                lstKurallar.Items.Add("8. Seviye 1: Vize geçerli, bavul araması pasif.");
                return;
            }

            lstKurallar.Items.Add("8. Vize 'Geçerli' olmalı ve ülkeyle eşleşmeli.");
            lstKurallar.Items.Add("9. Gizli Bölme'de yasaklı eşya bulunmamalı.");
            lstKurallar.Items.Add("   (Sahte Evrak, Kaçak Elektronik, Şüpheli Paket)");
        }

        private void YolcuGetir()
        {
            if (_oyunBitti)
            {
                return;
            }

            _aktifYolcu = YolcuOlusturucu.YolcuOlustur(_seviye, _gunlukKural);
            lblAdSoyadDeger.Text = _aktifYolcu.AdSoyad;
            lblUlkeDeger.Text = _aktifYolcu.Ulke;
            lblUlkeDeger.ForeColor = string.Equals(_aktifYolcu.Ulke, "Kolechia", StringComparison.OrdinalIgnoreCase)
                ? SinirTemasi.RedKirmizi
                : SinirTemasi.MurekkepKoyu;
            lblDogumDeger.Text = _aktifYolcu.DogumTarihi;
            lblAmacDeger.Text = _aktifYolcu.GirisAmaci;

            lblPasaportAdDeger.Text = _aktifYolcu.PasaportAdSoyad;
            lblPasaportDogumDeger.Text = _aktifYolcu.PasaportDogumTarihi;
            lblPasaportNoDeger.Text = _aktifYolcu.PasaportNo;
            lblVerilisDeger.Text = _aktifYolcu.VerilisTarihi.ToString("dd.MM.yyyy", CultureInfo.GetCultureInfo("tr-TR"));
            lblGecerlilikDeger.Text = _aktifYolcu.GecerlilikTarihi.ToString("dd.MM.yyyy", CultureInfo.GetCultureInfo("tr-TR"));
            lblMeslekDeger.Text = _aktifYolcu.Meslek;

            lblVizeDurumDeger.Text = _aktifYolcu.VizeDurumu;
            lblVizeDurumDeger.ForeColor = string.Equals(_aktifYolcu.VizeDurumu, "Geçerli", StringComparison.Ordinal)
                ? SinirTemasi.OnayYesil
                : SinirTemasi.RedKirmizi;
            lblVizeUlkeDeger.Text = _aktifYolcu.VizeUlkesi;
            lblSaglikDeger.Text = _aktifYolcu.SaglikBelgesiDurumu ?? "Gerekmiyor";
            if (string.Equals(lblSaglikDeger.Text, "Geçerli", StringComparison.Ordinal))
            {
                lblSaglikDeger.ForeColor = SinirTemasi.OnayYesil;
            }
            else if (string.Equals(lblSaglikDeger.Text, "Gerekmiyor", StringComparison.Ordinal))
            {
                lblSaglikDeger.ForeColor = SinirTemasi.MurekkepSoluk;
            }
            else
            {
                lblSaglikDeger.ForeColor = SinirTemasi.RedKirmizi;
            }
            BavuluGoster();

            Image eskiResim = pbYolcu.Image;
            pbYolcu.Image = AvatarCizici.Olustur(_aktifYolcu.AvatarTohumu, _aktifYolcu.AdSoyad);
            if (eskiResim != null)
            {
                eskiResim.Dispose();
            }
        }

        private void BavuluGoster()
        {
            tvBavul.BeginUpdate();
            tvBavul.Nodes.Clear();

            foreach (KeyValuePair<string, List<string>> kategori in _aktifYolcu.BavulIcerigi)
            {
                TreeNode kategoriDugumu = new TreeNode(kategori.Key);
                foreach (string esya in kategori.Value)
                {
                    kategoriDugumu.Nodes.Add(new TreeNode(esya));
                }

                tvBavul.Nodes.Add(kategoriDugumu);
            }

            tvBavul.CollapseAll();
            tvBavul.EndUpdate();
        }

        private void FrmOyun_KeyDown(object sender, KeyEventArgs e)
        {
            if (_oyunBitti || !btnOnayla.Enabled)
            {
                return;
            }

            if (e.KeyCode == Keys.O)
            {
                KararVer(true);
            }
            else if (e.KeyCode == Keys.R)
            {
                KararVer(false);
            }
        }

        private void btnOnayla_Click(object sender, EventArgs e)
        {
            KararVer(true);
        }

        private void btnReddet_Click(object sender, EventArgs e)
        {
            KararVer(false);
        }

        private void KararVer(bool giriseIzinVerildi)
        {
            if (_oyunBitti || _aktifYolcu == null || !btnOnayla.Enabled)
            {
                return;
            }

            bool kararDogru = giriseIzinVerildi == _aktifYolcu.GecerliMi;
            _incelenenSayisi++;

            if (kararDogru)
            {
                _puan += DogruKararPuani;
                _dogruSayisi++;
                lblDurum.Text = "DOĞRU KARAR (+100 puan) — Sıradaki yolcu çağrılıyor...";
                damgaRozeti.DurumAyarla(giriseIzinVerildi);
            }
            else
            {
                _puan = Math.Max(0, _puan - YanlisKararCezasi);
                _yanlisSayisi++;
                _can--;
                string neden = _aktifYolcu.GecerliMi
                    ? "Yolcunun belgeleri uygundu; yanlışlıkla giriş reddedildi."
                    : _aktifYolcu.HataNedeni;
                lblDurum.Text = "İHLAL (-50 puan) — " + neden;
                damgaRozeti.DurumAyarla(giriseIzinVerildi);
                notifyUyari.BalloonTipTitle = "Yanlış karar";
                notifyUyari.BalloonTipText = neden;
                notifyUyari.ShowBalloonTip(3000);
            }

            Oturum.SonOyunLoglari.Add(new VardiyaLog
            {
                AdSoyad = _aktifYolcu.AdSoyad,
                Ulke = _aktifYolcu.Ulke,
                VerilenKarar = giriseIzinVerildi ? "ONAYLA" : "REDDET",
                GercekKararGiriseIzin = _aktifYolcu.GecerliMi,
                KararDogru = kararDogru,
                HataNedeni = kararDogru
                    ? string.Empty
                    : (_aktifYolcu.GecerliMi ? "Yolcunun belgeleri uygundu." : _aktifYolcu.HataNedeni),
                Tarih = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)
            });

            SayaclariGuncelle();
            btnOnayla.Enabled = false;
            btnReddet.Enabled = false;

            if (_can <= 0)
            {
                OyunBitir("Hata hakkınız kalmadı.");
                return;
            }

            _gecisTimer.Stop();
            _gecisTimer.Start();
        }

        private void gecisTimer_Tick(object sender, EventArgs e)
        {
            _gecisTimer.Stop();
            if (_oyunBitti)
            {
                return;
            }

            damgaRozeti.DurumAyarla(null);
            YolcuGetir();
            btnOnayla.Enabled = true;
            btnReddet.Enabled = true;
            lblDurum.Text = "Belgeler inceleniyor...  |  Kısayollar: [O] Onayla  •  [R] Reddet";
        }

        private void SayaclariGuncelle()
        {
            lblPuan.Text = _puan.ToString(CultureInfo.InvariantCulture);
            lblIncelenen.Text = _incelenenSayisi.ToString(CultureInfo.InvariantCulture);

            string canMetni = "";
            for (int i = 0; i < BaslangicCan; i++)
            {
                canMetni += i < _can ? "■ " : "□ ";
            }
            lblCan.Text = canMetni.TrimEnd();

            lblSure.Text = (_kalanSure / 60).ToString("00", CultureInfo.InvariantCulture) + ":" +
                (_kalanSure % 60).ToString("00", CultureInfo.InvariantCulture);
            lblSure.ForeColor = _kalanSure <= SonSureUyariEsigi
                ? Color.FromArgb(220, 74, 62)
                : SinirTemasi.AcikYazi;
            pbSure.Maximum = Math.Max(1, _baslangicSuresi);
            pbSure.Value = Math.Max(0, Math.Min(_kalanSure, pbSure.Maximum));
        }

        private void tmrOyun_Tick(object sender, EventArgs e)
        {
            if (_oyunBitti)
            {
                return;
            }

            if (_kalanSure > 0)
            {
                _kalanSure--;
            }

            SayaclariGuncelle();

            if (_kalanSure <= SonSureUyariEsigi && !_sonSureUyarisiGosterildi && _kalanSure > 0)
            {
                _sonSureUyarisiGosterildi = true;
                notifyUyari.BalloonTipTitle = "Süre azalıyor";
                notifyUyari.BalloonTipText = "Vardiyanın bitmesine 15 saniye veya daha az kaldı.";
                notifyUyari.ShowBalloonTip(3000);
            }

            if (_kalanSure == 0)
            {
                OyunBitir("Süre doldu.");
            }
        }

        private void OyunBitir(string bitisNedeni)
        {
            if (_oyunBitti)
            {
                return;
            }

            _oyunBitti = true;
            tmrOyun.Stop();
            _gecisTimer.Stop();
            btnOnayla.Enabled = false;
            btnReddet.Enabled = false;
            notifyUyari.Visible = false;

            try
            {
                DbHelper.SkorKaydet(new SkorKaydi
                {
                    KullaniciId = _kullaniciId,
                    KullaniciAdi = _kullaniciAdi,
                    Seviye = _seviye,
                    Puan = _puan,
                    DogruSayisi = _dogruSayisi,
                    YanlisSayisi = _yanlisSayisi,
                    Tarih = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Skor veritabanına kaydedilemedi: " + ex.Message,
                    "Veritabanı Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            string ozet = bitisNedeni + Environment.NewLine + Environment.NewLine +
                "Seviye: " + _seviye + Environment.NewLine +
                "Puan: " + _puan + Environment.NewLine +
                "Doğru karar: " + _dogruSayisi + Environment.NewLine +
                "Yanlış karar: " + _yanlisSayisi + Environment.NewLine +
                "İncelenen yolcu: " + _incelenenSayisi;
            MessageBox.Show(this, ozet, "Vardiya Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Hide();
            FrmGrafik grafik = new FrmGrafik(_kullaniciId, _kullaniciAdi);
            grafik.FormClosed += (s, args) =>
            {
                if (!IsDisposed)
                {
                    Close();
                }
            };
            grafik.Show();
        }

        private void menuAnaMenu_Click(object sender, EventArgs e)
        {
            tmrOyun.Stop();
            _gecisTimer.Stop();
            Close();
        }

        private void menuYenidenBaslat_Click(object sender, EventArgs e)
        {
            VardiyaBaslat();
        }

        private void menuSeviye1_Click(object sender, EventArgs e)
        {
            _seviye = 1;
            VardiyaBaslat();
        }

        private void menuSeviye2_Click(object sender, EventArgs e)
        {
            _seviye = 2;
            VardiyaBaslat();
        }

        private void menuKurallar_Click(object sender, EventArgs e)
        {
            string kurallar = _seviye == 1
                ? "Seviye 1 - Temel Kontrol\n\nPasaportun geçerlilik tarihini ve yolcunun ülkesini kontrol edin. Pasaport süresi dolmuşsa veya yolcu Kolechia vatandaşıysa girişini reddedin. Vize geçerli, bavul araması pasiftir.\n\nSüre: 90 saniye | Hata hakkı: 3"
                : "Seviye 2 - Detaylı Gümrük Denetimi\n\nPasaport ve ülke kontrolüne ek olarak vizenin geçerliliğini/ülkesini inceleyin. Bavulun Gizli Bölme bölümünde Sahte Evrak, Kaçak Elektronik veya Şüpheli Paket bulunup bulunmadığını kontrol edin.\n\nSüre: 60 saniye | Hata hakkı: 3";

            MessageBox.Show(this, kurallar, "Oyun Kuralları", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void tvBavul_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                tvBavul.SelectedNode = e.Node;
            }
        }

        private void menuSupheliIsaretle_Click(object sender, EventArgs e)
        {
            TreeNode dugum = tvBavul.SelectedNode;
            if (dugum == null || dugum.Nodes.Count > 0 || _seviye != 2)
            {
                return;
            }

            if (!dugum.Text.StartsWith("[ŞÜPHELİ] ", StringComparison.Ordinal))
            {
                dugum.Text = "[ŞÜPHELİ] " + dugum.Text;
            }

            dugum.ForeColor = Color.FromArgb(228, 92, 82);
        }

        private void FrmOyun_FormClosed(object sender, FormClosedEventArgs e)
        {
            tmrOyun.Stop();
            _gecisTimer.Stop();
            _gecisTimer.Dispose();
            notifyUyari.Visible = false;

            if (pbYolcu.Image != null)
            {
                Image resim = pbYolcu.Image;
                pbYolcu.Image = null;
                resim.Dispose();
            }
        }
    }
}
