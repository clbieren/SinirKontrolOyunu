# Sınır Kontrol Oyunu

*Papers, Please* esintili, C# Windows Forms (.NET Framework 4.8) ve SQLite kullanılarak geliştirilmiş bir gümrük kontrol simülasyonu.

## Özellikler

- **1980'ler Gümrük Kontrol Gişesi Teması:** Beton, zeytin yeşili, pirinç detaylar, bordo kapaklı pasaport kâğıdı, adaçayı yeşili vize/sağlık fişi ve eğik kauçuk mühür (`DamgaRozeti`).
- **Gerçekçi Yolcu Portreleri:** Projeye gömülü 16 adet gerçekçi insan fotoğrafı (cinsiyet eşleşmeli ve tekrarsız deste algoritmalı) + 56 ad × 32 soyad ile zengin kimlik kombinasyonları.
- **Günlük Kararname (Dinamik Kurallar):** Her vardiyada rastgele belirlenen geçici kurallar:
  - Belirli bir ülke vatandaşlarından sağlık belgesi zorunluluğu
  - Belirli bir ülke pasaportlarında maksimum 5 yıl geçerlilik sınırı
  - Kolechia'ya ek olarak geçici yasaklı ülke
  - Belirli bir giriş amacının (Turizm, Ticaret, Eğitim) geçici olarak durdurulması
- **Seviye 1 ve Seviye 2:**
  - Seviye 1 (90 sn): Temel pasaport, kimlik ve ülke kontrolü
  - Seviye 2 (60 sn): Ek olarak vize ve her yolcuda rastgele oluşturulan bavul araması (`Gizli Bölme` kontrolü)
- **Kısayollar:** `O` (Onayla), `R` (Reddet) ve bavul eşyalarında sağ tık ile `[ŞÜPHELİ]` işaretleme.
- **SQLite Veritabanı, Skorlar & Grafikler:** Kullanıcı girişi/kayıt, seviyeye göre filtrelenebilir skor tablosu, doğru/yanlış oran pasta grafiği, puan gelişimi sütun grafiği ve `.txt` rapor dışa aktarma.

## Kurulum ve Çalıştırma

1. Depoyu klonlayın veya ZIP olarak indirin.
2. `SinirKontrolOyunu.slnx` dosyasını Visual Studio ile açın.
3. Projeyi derleyip çalıştırın (`F5`). `SinirKontrol.db` veritabanı ilk çalıştırmada otomatik oluşturulur.

## Kullanılan Teknolojiler

- C# / Windows Forms (`.NET Framework 4.8`)
- `System.Data.SQLite.Core`
- `System.Windows.Forms.DataVisualization` (Chart)
