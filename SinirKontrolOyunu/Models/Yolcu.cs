using System;
using System.Collections.Generic;

namespace SinirKontrolOyunu.Models
{
    public class Yolcu
    {
        public string AdSoyad { get; set; }
        public string Ulke { get; set; }
        public string DogumTarihi { get; set; }
        public string GirisAmaci { get; set; }
        public string PasaportNo { get; set; }
        public string PasaportAdSoyad { get; set; }
        public string PasaportDogumTarihi { get; set; }
        public DateTime VerilisTarihi { get; set; }
        public DateTime GecerlilikTarihi { get; set; }
        public string Meslek { get; set; }
        public string VizeDurumu { get; set; }
        public string VizeUlkesi { get; set; }
        public string SaglikBelgesiDurumu { get; set; }
        public Dictionary<string, List<string>> BavulIcerigi { get; set; } = new Dictionary<string, List<string>>();
        public bool YasakliEsyaVarMi { get; set; }
        public string YasakliEsyaAdi { get; set; }
        public bool GecerliMi { get; set; }
        public string HataNedeni { get; set; }
        public int AvatarTohumu { get; set; }
    }
}
