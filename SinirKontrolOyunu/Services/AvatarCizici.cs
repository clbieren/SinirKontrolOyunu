using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Reflection;

namespace SinirKontrolOyunu.Services
{
    public static class AvatarCizici
    {
        private static readonly HashSet<string> ErkekAdlari = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Ahmet", "Mert", "Emre", "Can", "Burak", "Arda", "Cem", "Kerem",
            "Yusuf", "Murat", "Ozan", "Kaan", "Tolga", "Serkan", "Hakan", "Barış",
            "Umut", "Eren", "Sinan", "Onur", "Alper", "Furkan", "Tarik", "Tarık",
            "Selim", "İlker", "Volkan", "Berk", "Doruk", "Emir"
        };

        private static readonly HashSet<string> KadinAdlari = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Elif", "Zeynep", "Selin", "Derya", "Ece", "Mina", "Leyla", "Aslı",
            "Defne", "İrem", "Melis", "Cansu", "Buse", "Nisa", "Sude", "Damla",
            "Ezgi", "Gül", "Berna", "Pınar", "Seda", "Tuğçe", "Nil", "Aylin",
            "Naz", "Burcu", "Yaren", "Şeyma", "Ceren", "İpek"
        };

        private static readonly object Kilit = new object();
        private static readonly Dictionary<string, Bitmap> PortreOnbellegi =
            new Dictionary<string, Bitmap>(StringComparer.OrdinalIgnoreCase);

        private static List<string> _erkekKaynaklari;
        private static List<string> _kadinKaynaklari;
        private static List<string> _tumKaynaklar;

        // Tekrarsız deste (shuffle-bag)
        private static readonly Queue<string> ErkekDestesi = new Queue<string>();
        private static readonly Queue<string> KadinDestesi = new Queue<string>();
        private static readonly Queue<string> TumDeste = new Queue<string>();
        private static string _sonGosterilenDosya;
        private static readonly Random Rng = new Random();

        public static Bitmap Olustur(int tohum)
        {
            return Olustur(tohum, null);
        }

        public static Bitmap Olustur(int tohum, string adSoyad)
        {
            lock (Kilit)
            {
                KaynaklariKesfet();

                string dosyaAdi = DestedenSec(adSoyad);
                if (!string.IsNullOrEmpty(dosyaAdi))
                {
                    Bitmap kaynak = PortreGetir(dosyaAdi);
                    if (kaynak != null)
                    {
                        bool aynaCevir = (tohum & 1) == 1;
                        float parlaklik = 0.96f + ((Math.Abs(tohum >> 2) % 9) * 0.01f); // 0.96 - 1.04
                        return CerceveliPortreOlustur(kaynak, 400, 480, aynaCevir, parlaklik);
                    }
                }
            }

            return ProsedurelOlustur(tohum);
        }

        private static void KaynaklariKesfet()
        {
            if (_tumKaynaklar != null)
            {
                return;
            }

            HashSet<string> bulunanlar = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            // Gömülü kaynakları tara
            Assembly assembly = Assembly.GetExecutingAssembly();
            foreach (string ad in assembly.GetManifestResourceNames())
            {
                int idx = ad.IndexOf(".Assets.Portraits.", StringComparison.OrdinalIgnoreCase);
                if (idx >= 0)
                {
                    string dosya = ad.Substring(idx + ".Assets.Portraits.".Length);
                    if (dosya.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                        dosya.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase) ||
                        dosya.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
                    {
                        bulunanlar.Add(dosya);
                    }
                }
            }

            // Disk klasörünü de tara (kullanıcı sonradan yeni foto eklerse otomatik algılar)
            string klasor = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "Portraits");
            if (Directory.Exists(klasor))
            {
                foreach (string yol in Directory.GetFiles(klasor))
                {
                    string uzanti = Path.GetExtension(yol);
                    if (uzanti.Equals(".jpg", StringComparison.OrdinalIgnoreCase) ||
                        uzanti.Equals(".jpeg", StringComparison.OrdinalIgnoreCase) ||
                        uzanti.Equals(".png", StringComparison.OrdinalIgnoreCase))
                    {
                        bulunanlar.Add(Path.GetFileName(yol));
                    }
                }
            }

            _erkekKaynaklari = bulunanlar
                .Where(f => f.StartsWith("male", StringComparison.OrdinalIgnoreCase))
                .OrderBy(f => f)
                .ToList();
            _kadinKaynaklari = bulunanlar
                .Where(f => f.StartsWith("female", StringComparison.OrdinalIgnoreCase))
                .OrderBy(f => f)
                .ToList();
            _tumKaynaklar = bulunanlar.OrderBy(f => f).ToList();
        }

        private static string DestedenSec(string adSoyad)
        {
            List<string> havuz = _tumKaynaklar;
            Queue<string> deste = TumDeste;

            if (!string.IsNullOrWhiteSpace(adSoyad))
            {
                string ilkAd = adSoyad.Trim().Split(' ')[0];
                if (ErkekAdlari.Contains(ilkAd) && _erkekKaynaklari.Count > 0)
                {
                    havuz = _erkekKaynaklari;
                    deste = ErkekDestesi;
                }
                else if (KadinAdlari.Contains(ilkAd) && _kadinKaynaklari.Count > 0)
                {
                    havuz = _kadinKaynaklari;
                    deste = KadinDestesi;
                }
            }

            if (havuz.Count == 0)
            {
                return null;
            }

            if (deste.Count == 0)
            {
                List<string> karisik = havuz.OrderBy(_ => Rng.Next()).ToList();
                // Yeniden karıştırıldığında bir önceki kişiyle aynı yüz arka arkaya gelmesin
                if (karisik.Count > 1 && string.Equals(karisik[0], _sonGosterilenDosya, StringComparison.OrdinalIgnoreCase))
                {
                    string ilk = karisik[0];
                    karisik[0] = karisik[1];
                    karisik[1] = ilk;
                }

                foreach (string d in karisik)
                {
                    deste.Enqueue(d);
                }
            }

            string secilen = deste.Dequeue();
            _sonGosterilenDosya = secilen;
            return secilen;
        }

        private static Bitmap PortreGetir(string dosyaAdi)
        {
            Bitmap mevcut;
            if (PortreOnbellegi.TryGetValue(dosyaAdi, out mevcut))
            {
                return mevcut;
            }

            Bitmap yuklenen = KaynaktanYukle(dosyaAdi) ?? DisktenYukle(dosyaAdi);
            if (yuklenen != null)
            {
                PortreOnbellegi[dosyaAdi] = yuklenen;
            }

            return yuklenen;
        }

        private static Bitmap KaynaktanYukle(string dosyaAdi)
        {
            Assembly assembly = Assembly.GetExecutingAssembly();
            string sonek = ".Assets.Portraits." + dosyaAdi;
            string kaynakAdi = assembly.GetManifestResourceNames()
                .FirstOrDefault(ad => ad.EndsWith(sonek, StringComparison.OrdinalIgnoreCase));

            if (string.IsNullOrEmpty(kaynakAdi))
            {
                return null;
            }

            using (Stream akis = assembly.GetManifestResourceStream(kaynakAdi))
            {
                if (akis == null)
                {
                    return null;
                }

                using (Image ham = Image.FromStream(akis))
                {
                    return new Bitmap(ham);
                }
            }
        }

        private static Bitmap DisktenYukle(string dosyaAdi)
        {
            string yol = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "Portraits", dosyaAdi);
            if (!File.Exists(yol))
            {
                return null;
            }

            using (Image ham = Image.FromFile(yol))
            {
                return new Bitmap(ham);
            }
        }

        private static Bitmap CerceveliPortreOlustur(
            Bitmap kaynak,
            int hedefGenislik,
            int hedefYukseklik,
            bool aynaCevir,
            float parlaklik)
        {
            Bitmap sonuc = new Bitmap(hedefGenislik, hedefYukseklik, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(sonuc))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.CompositingQuality = CompositingQuality.HighQuality;
                g.Clear(Color.FromArgb(224, 230, 236));

                float kaynakOran = (float)kaynak.Width / kaynak.Height;
                float hedefOran = (float)hedefGenislik / hedefYukseklik;
                Rectangle kaynakAlani;

                if (kaynakOran > hedefOran)
                {
                    int yeniGenislik = (int)Math.Round(kaynak.Height * hedefOran);
                    int x = (kaynak.Width - yeniGenislik) / 2;
                    kaynakAlani = new Rectangle(x, 0, yeniGenislik, kaynak.Height);
                }
                else
                {
                    int yeniYukseklik = (int)Math.Round(kaynak.Width / hedefOran);
                    int y = (int)Math.Round((kaynak.Height - yeniYukseklik) * 0.16f);
                    y = Math.Max(0, Math.Min(y, kaynak.Height - yeniYukseklik));
                    kaynakAlani = new Rectangle(0, y, kaynak.Width, yeniYukseklik);
                }

                using (ImageAttributes attrs = new ImageAttributes())
                {
                    float[][] matris =
                    {
                        new float[] { parlaklik, 0, 0, 0, 0 },
                        new float[] { 0, parlaklik, 0, 0, 0 },
                        new float[] { 0, 0, parlaklik, 0, 0 },
                        new float[] { 0, 0, 0, 1, 0 },
                        new float[] { 0, 0, 0, 0, 1 }
                    };
                    attrs.SetColorMatrix(new ColorMatrix(matris));

                    if (aynaCevir)
                    {
                        g.TranslateTransform(hedefGenislik, 0);
                        g.ScaleTransform(-1, 1);
                    }

                    g.DrawImage(
                        kaynak,
                        new Rectangle(0, 0, hedefGenislik, hedefYukseklik),
                        kaynakAlani.X,
                        kaynakAlani.Y,
                        kaynakAlani.Width,
                        kaynakAlani.Height,
                        GraphicsUnit.Pixel,
                        attrs);

                    g.ResetTransform();
                }

                // Hafif sıcak film vinyeti (gerçek gişe / vesikalık görünümü)
                using (LinearGradientBrush vinyet = new LinearGradientBrush(
                    new Rectangle(0, hedefYukseklik - 52, hedefGenislik, 52),
                    Color.FromArgb(0, 28, 25, 20),
                    Color.FromArgb(65, 28, 25, 20),
                    LinearGradientMode.Vertical))
                {
                    g.FillRectangle(vinyet, 0, hedefYukseklik - 52, hedefGenislik, 52);
                }

                // Klasik ince mat fotoğraf kenarlığı (beyaz vesikalık çerçevesi)
                using (Pen mat = new Pen(Color.FromArgb(228, 220, 200), 6f))
                {
                    g.DrawRectangle(mat, 3, 3, hedefGenislik - 6, hedefYukseklik - 6);
                }
                using (Pen ince = new Pen(Color.FromArgb(120, 75, 68, 56), 1.5f))
                {
                    g.DrawRectangle(ince, 0, 0, hedefGenislik - 1, hedefYukseklik - 1);
                }
            }

            return sonuc;
        }

        private static Bitmap ProsedurelOlustur(int tohum)
        {
            const int genislik = 200;
            const int yukseklik = 240;
            Random rastgele = new Random(tohum);
            Bitmap bitmap = new Bitmap(genislik, yukseklik);

            using (Graphics grafik = Graphics.FromImage(bitmap))
            {
                grafik.SmoothingMode = SmoothingMode.AntiAlias;
                using (LinearGradientBrush arkaPlan = new LinearGradientBrush(
                    new Rectangle(0, 0, genislik, yukseklik),
                    Color.FromArgb(226, 232, 240),
                    Color.FromArgb(148, 163, 184),
                    LinearGradientMode.Vertical))
                {
                    grafik.FillRectangle(arkaPlan, 0, 0, genislik, yukseklik);
                }

                Color[] palet =
                {
                    Color.FromArgb(30, 58, 95),
                    Color.FromArgb(71, 85, 105),
                    Color.FromArgb(120, 53, 62),
                    Color.FromArgb(55, 95, 85)
                };
                using (SolidBrush kiyafet = new SolidBrush(palet[rastgele.Next(palet.Length)]))
                using (SolidBrush ten = new SolidBrush(Color.FromArgb(228, 190, 158)))
                using (SolidBrush sac = new SolidBrush(Color.FromArgb(45, 35, 30)))
                {
                    grafik.FillEllipse(kiyafet, 20, 160, 160, 120);
                    grafik.FillRectangle(ten, 82, 130, 36, 40);
                    grafik.FillEllipse(ten, 58, 45, 84, 102);
                    grafik.FillEllipse(sac, 56, 34, 88, 52);
                }
            }

            return bitmap;
        }
    }
}
