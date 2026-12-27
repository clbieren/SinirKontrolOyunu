using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using SinirKontrolOyunu.Database;
using SinirKontrolOyunu.Models;
using SinirKontrolOyunu.Services;

namespace SinirKontrolOyunu.Forms
{
    public partial class FrmGrafik : Form
    {
        private readonly int _kullaniciId;
        private readonly string _kullaniciAdi;
        private List<SkorKaydi> _skorlar = new List<SkorKaydi>();

        public FrmGrafik()
            : this(Oturum.AktifKullaniciId, Oturum.AktifKullaniciAdi ?? string.Empty)
        {
        }

        public FrmGrafik(int kullaniciId, string kullaniciAdi)
        {
            InitializeComponent();
            _kullaniciId = kullaniciId;
            _kullaniciAdi = kullaniciAdi ?? string.Empty;
            TemaUygula();

            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                IstatistikleriYukle();
            }
        }

        private void TemaUygula()
        {
            BackColor = SinirTemasi.MasaZemin;
            chartOran.BackColor = SinirTemasi.PasaportKagit;
            chartOran.BorderlineColor = SinirTemasi.DemirCerceve;
            chartOran.BorderlineWidth = 1;
            areaOran.BackColor = SinirTemasi.PasaportKagit;
            legendOran.BackColor = SinirTemasi.PasaportKagit;
            legendOran.ForeColor = SinirTemasi.MurekkepKoyu;

            chartGelisim.BackColor = SinirTemasi.PasaportKagit;
            chartGelisim.BorderlineColor = SinirTemasi.DemirCerceve;
            chartGelisim.BorderlineWidth = 1;
            areaGelisim.BackColor = SinirTemasi.PasaportKagit;
            areaGelisim.AxisX.LabelStyle.ForeColor = SinirTemasi.MurekkepKoyu;
            areaGelisim.AxisY.LabelStyle.ForeColor = SinirTemasi.MurekkepKoyu;
            areaGelisim.AxisY.TitleForeColor = SinirTemasi.MurekkepKoyu;
            areaGelisim.AxisY.MajorGrid.LineColor = SinirTemasi.PasaportCizgi;
            seriesGelisim.LabelForeColor = SinirTemasi.MurekkepKoyu;
            seriesOran.LabelForeColor = Color.White;

            if (chartOran.Titles.Count > 0)
            {
                chartOran.Titles[0].Font = new Font("Georgia", 11F, FontStyle.Bold);
                chartOran.Titles[0].ForeColor = SinirTemasi.PasaportBordo;
            }

            if (chartGelisim.Titles.Count > 0)
            {
                chartGelisim.Titles[0].Font = new Font("Georgia", 11F, FontStyle.Bold);
                chartGelisim.Titles[0].ForeColor = SinirTemasi.PasaportBordo;
            }

            btnRaporKaydet.Font = new Font("Consolas", 9.5F, FontStyle.Bold);
            btnAnaMenu.Font = new Font("Consolas", 9.5F, FontStyle.Bold);
            UiTema.ButonStille(btnRaporKaydet, SinirTemasi.OnayYesil, SinirTemasi.OnayYesilHover, SinirTemasi.AcikYazi, SinirTemasi.BetonKoyu);
            UiTema.ButonStille(btnAnaMenu, SinirTemasi.BetonOrta, Color.FromArgb(62, 65, 56), SinirTemasi.AcikYazi, SinirTemasi.DemirCerceve);
        }

        private void IstatistikleriYukle()
        {
            try
            {
                _skorlar = DbHelper.KullaniciSkorlariniGetir(_kullaniciId);
                GrafikleriDoldur();
            }
            catch (Exception ex)
            {
                _skorlar = new List<SkorKaydi>();
                GrafikleriDoldur();
                MessageBox.Show(this, "İstatistikler yüklenemedi: " + ex.Message, "Veritabanı Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void GrafikleriDoldur()
        {
            int dogruSayisi = 0;
            int yanlisSayisi = 0;

            foreach (SkorKaydi skor in _skorlar)
            {
                dogruSayisi += skor.DogruSayisi;
                yanlisSayisi += skor.YanlisSayisi;
            }

            seriesOran.Points.Clear();
            int dogruNoktasi = seriesOran.Points.AddXY("Doğru", dogruSayisi);
            seriesOran.Points[dogruNoktasi].Color = Color.FromArgb(30, 132, 73);
            int yanlisNoktasi = seriesOran.Points.AddXY("Yanlış", yanlisSayisi);
            seriesOran.Points[yanlisNoktasi].Color = Color.FromArgb(192, 57, 43);

            seriesGelisim.Points.Clear();
            int gosterilecekOyun = Math.Min(10, _skorlar.Count);
            int oyunSirasi = 0;

            for (int i = gosterilecekOyun - 1; i >= 0; i--)
            {
                SkorKaydi skor = _skorlar[i];
                oyunSirasi++;
                string etiket = "Oyun " + oyunSirasi + " (S" + skor.Seviye + ")";
                int noktaIndeksi = seriesGelisim.Points.AddXY(etiket, skor.Puan);
                DataPoint nokta = seriesGelisim.Points[noktaIndeksi];
                nokta.AxisLabel = etiket;
                nokta.Label = skor.Puan.ToString(CultureInfo.InvariantCulture);
                nokta.ToolTip = "Puan: " + skor.Puan + " | Tarih: " + skor.Tarih;
                nokta.Color = skor.Seviye == 1
                    ? Color.FromArgb(52, 120, 168)
                    : Color.FromArgb(142, 93, 162);
            }

            chartOran.Invalidate();
            chartGelisim.Invalidate();
        }

        private void btnRaporKaydet_Click(object sender, EventArgs e)
        {
            saveRapor.FileName = "SinirKontrolRaporu_" + DosyaAdiIcinTemizle(_kullaniciAdi) + "_" +
                DateTime.Now.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture) + ".txt";

            if (saveRapor.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                using (StreamWriter yazici = new StreamWriter(saveRapor.FileName, false, new UTF8Encoding(true)))
                {
                    yazici.WriteLine("SINIR KONTROL - GÜMRÜK RAPORU");
                    yazici.WriteLine(new string('=', 48));
                    yazici.WriteLine("Kullanıcı: " + _kullaniciAdi);
                    yazici.WriteLine("Rapor tarihi: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss", CultureInfo.GetCultureInfo("tr-TR")));
                    yazici.WriteLine();

                    if (_skorlar.Count > 0)
                    {
                        SkorKaydi sonOyun = _skorlar[0];
                        yazici.WriteLine("Son oyun seviyesi: " + sonOyun.Seviye);
                        yazici.WriteLine("Son oyun puanı: " + sonOyun.Puan);
                        yazici.WriteLine("Son oyun doğru karar sayısı: " + sonOyun.DogruSayisi);
                        yazici.WriteLine("Son oyun yanlış karar sayısı: " + sonOyun.YanlisSayisi);
                        yazici.WriteLine("Son oyun tarihi: " + sonOyun.Tarih);
                    }
                    else
                    {
                        yazici.WriteLine("Son oyun puanı: Henüz oyun kaydı yok.");
                        yazici.WriteLine("Doğru karar sayısı: 0");
                        yazici.WriteLine("Yanlış karar sayısı: 0");
                    }

                    yazici.WriteLine();
                    yazici.WriteLine("SON VARDİYA KARAR ÖZETLERİ");
                    yazici.WriteLine(new string('-', 48));

                    List<VardiyaLog> loglar = Oturum.SonOyunLoglari ?? new List<VardiyaLog>();
                    if (loglar.Count == 0)
                    {
                        yazici.WriteLine("Bu oturum için yolcu karar kaydı bulunmuyor.");
                    }
                    else
                    {
                        for (int i = 0; i < loglar.Count; i++)
                        {
                            VardiyaLog log = loglar[i];
                            yazici.WriteLine((i + 1) + ". Yolcu: " + log.AdSoyad + " | Ülke: " + log.Ulke);
                            yazici.WriteLine("   Verilen karar: " + log.VerilenKarar +
                                " | Karar: " + (log.KararDogru ? "Doğru" : "Yanlış"));
                            yazici.WriteLine("   Gerçek durum: " +
                                (log.GercekKararGiriseIzin ? "Girişe uygun" : "Giriş reddedilmeli"));
                            if (!string.IsNullOrWhiteSpace(log.HataNedeni))
                            {
                                yazici.WriteLine("   Açıklama: " + log.HataNedeni);
                            }

                            yazici.WriteLine("   Karar tarihi: " + log.Tarih);
                            yazici.WriteLine();
                        }
                    }
                }

                MessageBox.Show(this, "Gümrük raporu başarıyla kaydedildi.", "Rapor Kaydedildi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Rapor kaydedilemedi: " + ex.Message, "Dosya Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string DosyaAdiIcinTemizle(string deger)
        {
            if (string.IsNullOrWhiteSpace(deger))
            {
                return "Kullanici";
            }

            foreach (char karakter in Path.GetInvalidFileNameChars())
            {
                deger = deger.Replace(karakter, '_');
            }

            return deger;
        }

        private void btnAnaMenu_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
