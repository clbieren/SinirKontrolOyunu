namespace SinirKontrolOyunu.Models
{
    public class SkorKaydi
    {
        public int Id { get; set; }
        public int KullaniciId { get; set; }
        public string KullaniciAdi { get; set; }
        public int Seviye { get; set; }
        public int Puan { get; set; }
        public int DogruSayisi { get; set; }
        public int YanlisSayisi { get; set; }
        public string Tarih { get; set; }
    }
}
