namespace SinirKontrolOyunu.Models
{
    public class VardiyaLog
    {
        public string AdSoyad { get; set; }
        public string Ulke { get; set; }
        public string VerilenKarar { get; set; }
        public bool GercekKararGiriseIzin { get; set; }
        public bool KararDogru { get; set; }
        public string HataNedeni { get; set; }
        public string Tarih { get; set; }
    }
}
