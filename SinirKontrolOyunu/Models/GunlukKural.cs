using System;

namespace SinirKontrolOyunu.Models
{
    public enum GunlukKuralTuru
    {
        SaglikBelgesiZorunlu,
        PasaportMaxBesYil,
        EkYasakliUlke,
        GirisAmaciYasak
    }

    public class GunlukKural
    {
        private static readonly Random Rng = new Random();
        private static readonly object Kilit = new object();

        private static readonly string[] UygunUlkeler =
        {
            "Arstotzka", "Obristan", "Republia", "Antegria"
        };

        private static readonly string[] YasaklanabilirAmaclar =
        {
            "Turizm", "Ticaret", "Eğitim"
        };

        public GunlukKuralTuru Tur { get; set; }
        public string HedefDeger { get; set; }
        public string Baslik { get; set; }
        public string Aciklama { get; set; }
        public string KisaEtiket { get; set; }

        public static GunlukKural RastgeleOlustur()
        {
            lock (Kilit)
            {
                GunlukKuralTuru tur = (GunlukKuralTuru)Rng.Next(4);
                string ulke = UygunUlkeler[Rng.Next(UygunUlkeler.Length)];

                switch (tur)
                {
                    case GunlukKuralTuru.SaglikBelgesiZorunlu:
                        return new GunlukKural
                        {
                            Tur = tur,
                            HedefDeger = ulke,
                            Baslik = "GÜNLÜK KARARNAME: SAĞLIK BELGESİ",
                            Aciklama = "Bugün sadece " + ulke + " vatandaşlarından geçerli sağlık belgesi isteyin.",
                            KisaEtiket = "BUGÜN: " + ulke.ToUpperInvariant() + " → SAĞLIK BELGESİ ZORUNLU"
                        };

                    case GunlukKuralTuru.PasaportMaxBesYil:
                        return new GunlukKural
                        {
                            Tur = tur,
                            HedefDeger = ulke,
                            Baslik = "GÜNLÜK KARARNAME: PASAPORT SÜRESİ",
                            Aciklama = "Bugün " + ulke + " pasaportları en fazla 5 yıl geçerli kabul edilir.",
                            KisaEtiket = "BUGÜN: " + ulke.ToUpperInvariant() + " → PASAPORT MAX 5 YIL"
                        };

                    case GunlukKuralTuru.EkYasakliUlke:
                        return new GunlukKural
                        {
                            Tur = tur,
                            HedefDeger = ulke,
                            Baslik = "GÜNLÜK KARARNAME: GİRİŞ YASAĞI",
                            Aciklama = "Acil karar: Bugün Kolechia'ya ek olarak " + ulke + " vatandaşlarının girişi yasaktır.",
                            KisaEtiket = "BUGÜN: " + ulke.ToUpperInvariant() + " GİRİŞİ DE YASAK"
                        };

                    default:
                        string amac = YasaklanabilirAmaclar[Rng.Next(YasaklanabilirAmaclar.Length)];
                        return new GunlukKural
                        {
                            Tur = GunlukKuralTuru.GirisAmaciYasak,
                            HedefDeger = amac,
                            Baslik = "GÜNLÜK KARARNAME: GİRİŞ AMACI",
                            Aciklama = "Bugün '" + amac + "' amaçlı girişler geçici olarak durdurulmuştur.",
                            KisaEtiket = "BUGÜN: '" + amac.ToUpperInvariant() + "' GİRİŞİ YASAK"
                        };
                }
            }
        }
    }
}
