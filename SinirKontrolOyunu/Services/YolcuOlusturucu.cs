using System;
using System.Collections.Generic;
using System.Globalization;
using SinirKontrolOyunu.Models;

namespace SinirKontrolOyunu.Services
{
    public static class YolcuOlusturucu
    {
        private static readonly Random Rastgele = new Random();
        private static readonly object RastgeleKilit = new object();

        private static readonly string[] Ulkeler =
        {
            "Arstotzka", "Obristan", "Republia", "Antegria", "Kolechia"
        };

        private static readonly string[] Adlar =
        {
            "Ahmet", "Elif", "Mert", "Zeynep", "Deniz", "Emre", "Selin", "Can",
            "Derya", "Ece", "Burak", "Mina", "Arda", "Leyla", "Cem", "Aslı",
            "Kerem", "Defne", "Yusuf", "İrem", "Murat", "Melis", "Ozan", "Cansu",
            "Kaan", "Buse", "Tolga", "Nisa", "Serkan", "Sude", "Hakan", "Damla",
            "Barış", "Ezgi", "Umut", "Berna", "Eren", "Pınar", "Sinan", "Seda",
            "Onur", "Tuğçe", "Alper", "Aylin", "Furkan", "Burcu", "Tarık", "Yaren",
            "Selim", "Ceren", "Volkan", "İpek", "Berk", "Naz", "Doruk", "Emir"
        };

        private static readonly string[] Soyadlar =
        {
            "Yılmaz", "Kaya", "Demir", "Şahin", "Çelik", "Yıldız", "Aydın", "Öztürk",
            "Arslan", "Doğan", "Kurt", "Koç", "Özdemir", "Polat", "Aksoy", "Güneş",
            "Karahan", "Yalçın", "Erdoğan", "Acar", "Tekin", "Keskin", "Yavuz", "Şimşek",
            "Kılıç", "Bozkurt", "Çetin", "Güler", "Korkmaz", "Eren", "Sarı", "Bayrak"
        };

        private static readonly string[] Meslekler =
        {
            "Öğretmen", "Mühendis", "Doktor", "Tüccar", "Çiftçi", "Aşçı", "Şoför", "Gazeteci",
            "Mimar", "Eczacı", "Pilot", "Avukat", "Akademisyen", "Grafik Tasarımcı", "Teknisyen", "Hemşire"
        };

        private static readonly string[] GirisAmaclari =
        {
            "Turizm", "Aile ziyareti", "İş görüşmesi", "Eğitim", "Transit geçiş", "Ticaret"
        };

        private static readonly string[] YasakliEsyaAdlari =
        {
            "Sahte Evrak", "Kaçak Elektronik", "Şüpheli Paket"
        };

        private static readonly string[] KiyafetHavuzu =
        {
            "Gömlek", "Pantolon", "Kazak", "Ceket", "Eşofman", "Palto",
            "Atkı", "Eldiven", "Ayakkabı", "Kemer", "Şapka", "Kravat",
            "Bluz", "Elbise", "Çorap (3 çift)", "Yün Bere"
        };

        private static readonly string[] KisiselEsyaHavuzu =
        {
            "Kitap", "Fotoğraf", "Diş Fırçası", "Not Defteri", "İlaç Kutusu",
            "Güneş Gözlüğü", "Parfüm", "Kol Saati", "Yedek Cüzdan", "Anahtarlık",
            "Tarak", "Su Matarası", "Yol Haritası", "Kalem Kutusu"
        };

        private static readonly string[] ElektronikHavuzu =
        {
            "Radyo", "Cep Telefonu", "Şarj Aleti", "Fotoğraf Makinesi",
            "El Feneri", "Kulaklık", "Hesap Makinesi", "Kasetçalar",
            "Tıraş Makinesi", "Seyahat Ütüsü", "Pilli Saat", "Ses Kayıt Cihazı"
        };

        private static readonly string[] EvrakHavuzu =
        {
            "Otel Rezervasyonu", "Otobüs Bileti", "İş Mektubu", "Sağlık Raporu",
            "Fatura", "Sigorta Belgesi", "Davetiye", "Konferans Kartı"
        };

        private static readonly string[] YiyecekHavuzu =
        {
            "Sandviç", "Termos (Çay)", "Çikolata", "Kuru Yemiş",
            "Elma", "Kraker", "Konserve", "Kurabiye Paketi"
        };

        private enum GecersizlikNedeni
        {
            PasaportSuresi,
            YasakliUlke,
            VerilisTarihiGelecek,
            GecerlilikAraligiGecersiz,
            PasaportNoGecersiz,
            PasaportAdSoyadUyusmazligi,
            PasaportDogumTarihiUyusmazligi,
            Vize,
            YasakliEsya,
            GunlukKuralIhlali
        }

        public static Yolcu YolcuOlustur(int seviye)
        {
            return YolcuOlustur(seviye, null);
        }

        public static Yolcu YolcuOlustur(int seviye, GunlukKural gunlukKural)
        {
            if (seviye != 1 && seviye != 2)
            {
                throw new ArgumentOutOfRangeException(nameof(seviye), "Seviye 1 veya 2 olmalıdır.");
            }

            lock (RastgeleKilit)
            {
                bool gecerliMi = Rastgele.Next(2) == 0;
                GecersizlikNedeni? neden = gecerliMi
                    ? (GecersizlikNedeni?)null
                    : GecersizlikSec(seviye, gunlukKural);

                Yolcu yolcu = TemelYolcuOlustur(gunlukKural);
                PasaportOlustur(yolcu, neden, gunlukKural);
                KimlikUyusmazliginiOlustur(yolcu, neden);
                if (neden == GecersizlikNedeni.PasaportNoGecersiz)
                {
                    yolcu.PasaportNo = "PX" + Rastgele.Next(1000000, 9999999).ToString(CultureInfo.InvariantCulture);
                }

                VizeOlustur(yolcu, seviye, neden == GecersizlikNedeni.Vize);
                BavulOlustur(yolcu, seviye, neden == GecersizlikNedeni.YasakliEsya);
                SaglikBelgesiOlustur(yolcu, gunlukKural, neden == GecersizlikNedeni.GunlukKuralIhlali);

                if (neden == GecersizlikNedeni.YasakliUlke)
                {
                    yolcu.Ulke = "Kolechia";
                    yolcu.VizeUlkesi = "Kolechia";
                }
                else if (neden == GecersizlikNedeni.GunlukKuralIhlali && gunlukKural != null)
                {
                    GunlukKuralIhlaliUygula(yolcu, gunlukKural);
                }

                yolcu.GecerliMi = KurallaraUygunMu(yolcu, seviye, gunlukKural);
                yolcu.HataNedeni = HataNedeniOlustur(neden, yolcu, gunlukKural);
                return yolcu;
            }
        }

        private static GecersizlikNedeni GecersizlikSec(int seviye, GunlukKural gunlukKural)
        {
            if (gunlukKural != null && Rastgele.Next(100) < 42)
            {
                return GecersizlikNedeni.GunlukKuralIhlali;
            }

            if (seviye == 1)
            {
                return (GecersizlikNedeni)Rastgele.Next(7);
            }

            return (GecersizlikNedeni)Rastgele.Next(9);
        }

        private static Yolcu TemelYolcuOlustur(GunlukKural gunlukKural)
        {
            string ulke;
            do
            {
                ulke = Ulkeler[Rastgele.Next(Ulkeler.Length - 1)];
            }
            while (gunlukKural != null &&
                   gunlukKural.Tur == GunlukKuralTuru.EkYasakliUlke &&
                   string.Equals(ulke, gunlukKural.HedefDeger, StringComparison.OrdinalIgnoreCase));

            string girisAmaci;
            do
            {
                girisAmaci = GirisAmaclari[Rastgele.Next(GirisAmaclari.Length)];
            }
            while (gunlukKural != null &&
                   gunlukKural.Tur == GunlukKuralTuru.GirisAmaciYasak &&
                   string.Equals(girisAmaci, gunlukKural.HedefDeger, StringComparison.OrdinalIgnoreCase));

            DateTime dogum = DateTime.Today.AddYears(-Rastgele.Next(18, 76)).AddDays(-Rastgele.Next(365));
            string adSoyad = Adlar[Rastgele.Next(Adlar.Length)] + " " + Soyadlar[Rastgele.Next(Soyadlar.Length)];
            string dogumTarihi = dogum.ToString("dd.MM.yyyy", CultureInfo.GetCultureInfo("tr-TR"));

            return new Yolcu
            {
                AdSoyad = adSoyad,
                Ulke = ulke,
                DogumTarihi = dogumTarihi,
                GirisAmaci = girisAmaci,
                PasaportNo = "P" + Rastgele.Next(10000000, 99999999).ToString(CultureInfo.InvariantCulture),
                PasaportAdSoyad = adSoyad,
                PasaportDogumTarihi = dogumTarihi,
                Meslek = Meslekler[Rastgele.Next(Meslekler.Length)],
                SaglikBelgesiDurumu = "Gerekmiyor",
                AvatarTohumu = Rastgele.Next(int.MaxValue)
            };
        }

        private static void PasaportOlustur(Yolcu yolcu, GecersizlikNedeni? neden, GunlukKural gunlukKural)
        {
            int maxYil = (gunlukKural != null &&
                          gunlukKural.Tur == GunlukKuralTuru.PasaportMaxBesYil &&
                          string.Equals(yolcu.Ulke, gunlukKural.HedefDeger, StringComparison.OrdinalIgnoreCase))
                ? 5
                : 10;

            if (neden == GecersizlikNedeni.PasaportSuresi)
            {
                yolcu.GecerlilikTarihi = DateTime.Today.AddDays(-Rastgele.Next(1, 1500));
                yolcu.VerilisTarihi = yolcu.GecerlilikTarihi.AddYears(-maxYil);
            }
            else if (neden == GecersizlikNedeni.VerilisTarihiGelecek)
            {
                yolcu.VerilisTarihi = DateTime.Today.AddDays(Rastgele.Next(1, 366));
                yolcu.GecerlilikTarihi = yolcu.VerilisTarihi.AddYears(maxYil);
            }
            else if (neden == GecersizlikNedeni.GecerlilikAraligiGecersiz)
            {
                yolcu.VerilisTarihi = DateTime.Today.AddDays(-Rastgele.Next(1, 1800));
                yolcu.GecerlilikTarihi = yolcu.VerilisTarihi.AddYears(11);
            }
            else
            {
                yolcu.VerilisTarihi = DateTime.Today.AddDays(-Rastgele.Next(1, maxYil * 220));
                int enGecerlilikTarihi = (yolcu.VerilisTarihi.AddYears(maxYil) - DateTime.Today).Days;
                if (enGecerlilikTarihi < 0)
                {
                    yolcu.VerilisTarihi = DateTime.Today.AddDays(-Rastgele.Next(30, 365));
                    enGecerlilikTarihi = (yolcu.VerilisTarihi.AddYears(maxYil) - DateTime.Today).Days;
                }
                yolcu.GecerlilikTarihi = DateTime.Today.AddDays(Rastgele.Next(0, enGecerlilikTarihi + 1));
            }
        }

        private static void SaglikBelgesiOlustur(Yolcu yolcu, GunlukKural gunlukKural, bool gunlukIhlal)
        {
            if (gunlukKural != null &&
                gunlukKural.Tur == GunlukKuralTuru.SaglikBelgesiZorunlu)
            {
                if (gunlukIhlal)
                {
                    yolcu.Ulke = gunlukKural.HedefDeger;
                    yolcu.VizeUlkesi = gunlukKural.HedefDeger;
                    yolcu.SaglikBelgesiDurumu = Rastgele.Next(2) == 0 ? "Yok" : "Süresi Dolmuş";
                }
                else if (string.Equals(yolcu.Ulke, gunlukKural.HedefDeger, StringComparison.OrdinalIgnoreCase))
                {
                    yolcu.SaglikBelgesiDurumu = "Geçerli";
                }
                else
                {
                    yolcu.SaglikBelgesiDurumu = Rastgele.Next(2) == 0 ? "Geçerli" : "Gerekmiyor";
                }
                return;
            }

            yolcu.SaglikBelgesiDurumu = Rastgele.Next(3) == 0 ? "Geçerli" : "Gerekmiyor";
        }

        private static void GunlukKuralIhlaliUygula(Yolcu yolcu, GunlukKural gunlukKural)
        {
            switch (gunlukKural.Tur)
            {
                case GunlukKuralTuru.EkYasakliUlke:
                    yolcu.Ulke = gunlukKural.HedefDeger;
                    yolcu.VizeUlkesi = gunlukKural.HedefDeger;
                    break;

                case GunlukKuralTuru.GirisAmaciYasak:
                    yolcu.GirisAmaci = gunlukKural.HedefDeger;
                    break;

                case GunlukKuralTuru.PasaportMaxBesYil:
                    yolcu.Ulke = gunlukKural.HedefDeger;
                    yolcu.VizeUlkesi = gunlukKural.HedefDeger;
                    yolcu.VerilisTarihi = DateTime.Today.AddYears(-2).AddDays(-Rastgele.Next(1, 300));
                    yolcu.GecerlilikTarihi = yolcu.VerilisTarihi.AddYears(Rastgele.Next(6, 10));
                    break;

                case GunlukKuralTuru.SaglikBelgesiZorunlu:
                    // SaglikBelgesiOlustur içinde zaten uygulandı
                    break;
            }
        }

        private static void KimlikUyusmazliginiOlustur(Yolcu yolcu, GecersizlikNedeni? neden)
        {
            if (neden == GecersizlikNedeni.PasaportAdSoyadUyusmazligi)
            {
                yolcu.PasaportAdSoyad = "Farklı " + Soyadlar[Rastgele.Next(Soyadlar.Length)];
            }
            else if (neden == GecersizlikNedeni.PasaportDogumTarihiUyusmazligi)
            {
                DateTime dogumTarihi = DateTime.ParseExact(
                    yolcu.PasaportDogumTarihi,
                    "dd.MM.yyyy",
                    CultureInfo.GetCultureInfo("tr-TR"));
                yolcu.PasaportDogumTarihi = dogumTarihi.AddDays(1)
                    .ToString("dd.MM.yyyy", CultureInfo.GetCultureInfo("tr-TR"));
            }
        }

        private static void VizeOlustur(Yolcu yolcu, int seviye, bool vizeGecersiz)
        {
            if (seviye == 1 || !vizeGecersiz)
            {
                yolcu.VizeDurumu = "Geçerli";
                yolcu.VizeUlkesi = yolcu.Ulke;
                return;
            }

            int vizeHatasi = Rastgele.Next(3);
            if (vizeHatasi == 0)
            {
                yolcu.VizeDurumu = "Yok";
                yolcu.VizeUlkesi = yolcu.Ulke;
            }
            else if (vizeHatasi == 1)
            {
                yolcu.VizeDurumu = "Süresi Dolmuş";
                yolcu.VizeUlkesi = yolcu.Ulke;
            }
            else
            {
                yolcu.VizeDurumu = "Geçerli";
                yolcu.VizeUlkesi = UlkeSec(yolcu.Ulke);
            }
        }

        private static void BavulOlustur(Yolcu yolcu, int seviye, bool yasakliEsyaVar)
        {
            Dictionary<string, List<string>> icerik = new Dictionary<string, List<string>>
            {
                { "Kıyafetler", RastgeleBenzersizSec(KiyafetHavuzu, 2, 4) },
                { "Kişisel Eşyalar", RastgeleBenzersizSec(KisiselEsyaHavuzu, 2, 3) },
                { "Elektronik", RastgeleBenzersizSec(ElektronikHavuzu, 1, 3) }
            };

            if (Rastgele.Next(2) == 0)
            {
                icerik.Add("Evraklar", RastgeleBenzersizSec(EvrakHavuzu, 1, 2));
            }

            if (Rastgele.Next(2) == 0)
            {
                icerik.Add("Yiyecek / İçecek", RastgeleBenzersizSec(YiyecekHavuzu, 1, 2));
            }

            List<string> gizliBolme = new List<string>();
            if (seviye == 2 && yasakliEsyaVar)
            {
                string esya = YasakliEsyaAdlari[Rastgele.Next(YasakliEsyaAdlari.Length)];
                gizliBolme.Add(esya);
                yolcu.YasakliEsyaVarMi = true;
                yolcu.YasakliEsyaAdi = esya;
            }
            else
            {
                yolcu.YasakliEsyaVarMi = false;
                yolcu.YasakliEsyaAdi = string.Empty;
            }

            icerik.Add("Gizli Bölme", gizliBolme);
            yolcu.BavulIcerigi = icerik;
        }

        private static List<string> RastgeleBenzersizSec(string[] havuz, int minAdet, int maxAdet)
        {
            int adet = Rastgele.Next(minAdet, maxAdet + 1);
            adet = Math.Min(adet, havuz.Length);

            List<string> kopya = new List<string>(havuz);
            List<string> secilenler = new List<string>(adet);

            for (int i = 0; i < adet; i++)
            {
                int indeks = Rastgele.Next(kopya.Count);
                secilenler.Add(kopya[indeks]);
                kopya.RemoveAt(indeks);
            }

            return secilenler;
        }

        private static string UlkeSec(string haricTutulacakUlke)
        {
            string ulke;
            do
            {
                ulke = Ulkeler[Rastgele.Next(Ulkeler.Length - 1)];
            }
            while (ulke == haricTutulacakUlke);

            return ulke;
        }

        private static bool KurallaraUygunMu(Yolcu yolcu, int seviye, GunlukKural gunlukKural)
        {
            DateTime bugun = DateTime.Today;
            if (yolcu.Ulke == "Kolechia" ||
                yolcu.VerilisTarihi.Date > bugun ||
                yolcu.GecerlilikTarihi.Date < bugun ||
                yolcu.GecerlilikTarihi.Date <= yolcu.VerilisTarihi.Date ||
                yolcu.GecerlilikTarihi.Date > yolcu.VerilisTarihi.AddYears(10).Date ||
                !PasaportNumarasiGecerliMi(yolcu.PasaportNo) ||
                !string.Equals(yolcu.AdSoyad, yolcu.PasaportAdSoyad, StringComparison.OrdinalIgnoreCase) ||
                !string.Equals(yolcu.DogumTarihi, yolcu.PasaportDogumTarihi, StringComparison.Ordinal))
            {
                return false;
            }

            if (gunlukKural != null)
            {
                if (gunlukKural.Tur == GunlukKuralTuru.EkYasakliUlke &&
                    string.Equals(yolcu.Ulke, gunlukKural.HedefDeger, StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }

                if (gunlukKural.Tur == GunlukKuralTuru.GirisAmaciYasak &&
                    string.Equals(yolcu.GirisAmaci, gunlukKural.HedefDeger, StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }

                if (gunlukKural.Tur == GunlukKuralTuru.PasaportMaxBesYil &&
                    string.Equals(yolcu.Ulke, gunlukKural.HedefDeger, StringComparison.OrdinalIgnoreCase) &&
                    yolcu.GecerlilikTarihi.Date > yolcu.VerilisTarihi.AddYears(5).Date)
                {
                    return false;
                }

                if (gunlukKural.Tur == GunlukKuralTuru.SaglikBelgesiZorunlu &&
                    string.Equals(yolcu.Ulke, gunlukKural.HedefDeger, StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(yolcu.SaglikBelgesiDurumu, "Geçerli", StringComparison.Ordinal))
                {
                    return false;
                }
            }

            if (seviye == 2 &&
                (!string.Equals(yolcu.VizeDurumu, "Geçerli", StringComparison.Ordinal) ||
                 !string.Equals(yolcu.VizeUlkesi, yolcu.Ulke, StringComparison.Ordinal)))
            {
                return false;
            }

            if (seviye == 2 && yolcu.YasakliEsyaVarMi)
            {
                return false;
            }

            return true;
        }

        private static bool PasaportNumarasiGecerliMi(string pasaportNo)
        {
            if (string.IsNullOrEmpty(pasaportNo) || pasaportNo.Length != 9 || pasaportNo[0] != 'P')
            {
                return false;
            }

            for (int i = 1; i < pasaportNo.Length; i++)
            {
                if (pasaportNo[i] < '0' || pasaportNo[i] > '9')
                {
                    return false;
                }
            }

            return true;
        }

        private static string HataNedeniOlustur(GecersizlikNedeni? neden, Yolcu yolcu, GunlukKural gunlukKural)
        {
            if (!neden.HasValue)
            {
                return string.Empty;
            }

            switch (neden.Value)
            {
                case GecersizlikNedeni.PasaportSuresi:
                    return "Pasaport süresi dolmuş";
                case GecersizlikNedeni.YasakliUlke:
                    return "Yasaklı ülke: Kolechia";
                case GecersizlikNedeni.VerilisTarihiGelecek:
                    return "Pasaport veriliş tarihi gelecekte";
                case GecersizlikNedeni.GecerlilikAraligiGecersiz:
                    return "Pasaport geçerlilik süresi 10 yılı aşıyor";
                case GecersizlikNedeni.PasaportNoGecersiz:
                    return "Pasaport numarası biçimi geçersiz";
                case GecersizlikNedeni.PasaportAdSoyadUyusmazligi:
                    return "Pasaporttaki ad-soyad yolcu bilgisiyle uyuşmuyor";
                case GecersizlikNedeni.PasaportDogumTarihiUyusmazligi:
                    return "Pasaporttaki doğum tarihi yolcu bilgisiyle uyuşmuyor";
                case GecersizlikNedeni.Vize:
                    return "Vize geçersiz";
                case GecersizlikNedeni.YasakliEsya:
                    return "Bavulda yasaklı eşya: " + yolcu.YasakliEsyaAdi;
                case GecersizlikNedeni.GunlukKuralIhlali:
                    if (gunlukKural == null) return "Günlük kararname ihlali";
                    switch (gunlukKural.Tur)
                    {
                        case GunlukKuralTuru.SaglikBelgesiZorunlu:
                            return "Günlük kural: " + gunlukKural.HedefDeger + " için sağlık belgesi geçersiz (" + yolcu.SaglikBelgesiDurumu + ")";
                        case GunlukKuralTuru.PasaportMaxBesYil:
                            return "Günlük kural: " + gunlukKural.HedefDeger + " pasaportları en fazla 5 yıl geçerli";
                        case GunlukKuralTuru.EkYasakliUlke:
                            return "Günlük kural: Bugün " + gunlukKural.HedefDeger + " girişi yasak";
                        case GunlukKuralTuru.GirisAmaciYasak:
                            return "Günlük kural: '" + gunlukKural.HedefDeger + "' amaçlı giriş yasak";
                        default:
                            return "Günlük kararname ihlali";
                    }
                default:
                    return string.Empty;
            }
        }
    }
}
