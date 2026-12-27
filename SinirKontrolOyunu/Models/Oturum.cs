using System.Collections.Generic;

namespace SinirKontrolOyunu.Models
{
    public static class Oturum
    {
        public static int AktifKullaniciId { get; set; }
        public static string AktifKullaniciAdi { get; set; } = string.Empty;
        public static List<VardiyaLog> SonOyunLoglari { get; set; } = new List<VardiyaLog>();
    }
}
