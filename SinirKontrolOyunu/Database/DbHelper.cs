using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using SinirKontrolOyunu.Models;

namespace SinirKontrolOyunu.Database
{
    public static class DbHelper
    {
        private static string VeritabaniYolu
        {
            get { return Path.Combine(Application.StartupPath, "SinirKontrol.db"); }
        }

        private static string BaglantiDizesi
        {
            get { return "Data Source=" + VeritabaniYolu + ";Version=3;"; }
        }

        public static void VeritabaniHazirla()
        {
            using (SQLiteConnection baglanti = new SQLiteConnection(BaglantiDizesi))
            {
                baglanti.Open();

                using (SQLiteCommand komut = baglanti.CreateCommand())
                {
                    komut.CommandText = @"
                        CREATE TABLE IF NOT EXISTS Kullanicilar (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            KullaniciAdi TEXT NOT NULL UNIQUE,
                            Sifre TEXT NOT NULL,
                            KayitTarihi TEXT NOT NULL
                        );

                        CREATE TABLE IF NOT EXISTS Skorlar (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            KullaniciId INTEGER NOT NULL,
                            KullaniciAdi TEXT NOT NULL,
                            Seviye INTEGER NOT NULL,
                            Puan INTEGER NOT NULL,
                            DogruSayisi INTEGER NOT NULL,
                            YanlisSayisi INTEGER NOT NULL,
                            Tarih TEXT NOT NULL
                        );";
                    komut.ExecuteNonQuery();
                }
            }
        }

        public static bool KayitOl(string kullaniciAdi, string sifre, out string hataMesaji)
        {
            hataMesaji = string.Empty;

            if (string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrWhiteSpace(sifre))
            {
                hataMesaji = "Kullanıcı adı ve şifre boş bırakılamaz.";
                return false;
            }

            try
            {
                using (SQLiteConnection baglanti = new SQLiteConnection(BaglantiDizesi))
                {
                    baglanti.Open();

                    using (SQLiteCommand komut = baglanti.CreateCommand())
                    {
                        komut.CommandText = @"
                            INSERT INTO Kullanicilar (KullaniciAdi, Sifre, KayitTarihi)
                            VALUES (@KullaniciAdi, @Sifre, @KayitTarihi);";
                        komut.Parameters.AddWithValue("@KullaniciAdi", kullaniciAdi.Trim());
                        komut.Parameters.AddWithValue("@Sifre", sifre);
                        komut.Parameters.AddWithValue("@KayitTarihi", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
                        komut.ExecuteNonQuery();
                    }
                }

                return true;
            }
            catch (SQLiteException ex)
            {
                if (ex.ErrorCode == (int)SQLiteErrorCode.Constraint)
                {
                    hataMesaji = "Bu kullanıcı adı daha önce alınmış.";
                }
                else
                {
                    hataMesaji = "Kayıt sırasında veritabanı hatası oluştu: " + ex.Message;
                }

                return false;
            }
        }

        public static Kullanici GirisYap(string kullaniciAdi, string sifre)
        {
            if (string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrWhiteSpace(sifre))
            {
                return null;
            }

            using (SQLiteConnection baglanti = new SQLiteConnection(BaglantiDizesi))
            {
                baglanti.Open();

                using (SQLiteCommand komut = baglanti.CreateCommand())
                {
                    komut.CommandText = @"
                        SELECT Id, KullaniciAdi, Sifre, KayitTarihi
                        FROM Kullanicilar
                        WHERE KullaniciAdi = @KullaniciAdi AND Sifre = @Sifre
                        LIMIT 1;";
                    komut.Parameters.AddWithValue("@KullaniciAdi", kullaniciAdi.Trim());
                    komut.Parameters.AddWithValue("@Sifre", sifre);

                    using (SQLiteDataReader okuyucu = komut.ExecuteReader())
                    {
                        if (!okuyucu.Read())
                        {
                            return null;
                        }

                        return new Kullanici
                        {
                            Id = okuyucu.GetInt32(0),
                            KullaniciAdi = okuyucu.GetString(1),
                            Sifre = okuyucu.GetString(2),
                            KayitTarihi = okuyucu.GetString(3)
                        };
                    }
                }
            }
        }

        public static void SkorKaydet(SkorKaydi skor)
        {
            if (skor == null)
            {
                throw new ArgumentNullException(nameof(skor));
            }

            using (SQLiteConnection baglanti = new SQLiteConnection(BaglantiDizesi))
            {
                baglanti.Open();

                using (SQLiteCommand komut = baglanti.CreateCommand())
                {
                    komut.CommandText = @"
                        INSERT INTO Skorlar
                            (KullaniciId, KullaniciAdi, Seviye, Puan, DogruSayisi, YanlisSayisi, Tarih)
                        VALUES
                            (@KullaniciId, @KullaniciAdi, @Seviye, @Puan, @DogruSayisi, @YanlisSayisi, @Tarih);";
                    komut.Parameters.AddWithValue("@KullaniciId", skor.KullaniciId);
                    komut.Parameters.AddWithValue("@KullaniciAdi", skor.KullaniciAdi ?? string.Empty);
                    komut.Parameters.AddWithValue("@Seviye", skor.Seviye);
                    komut.Parameters.AddWithValue("@Puan", skor.Puan);
                    komut.Parameters.AddWithValue("@DogruSayisi", skor.DogruSayisi);
                    komut.Parameters.AddWithValue("@YanlisSayisi", skor.YanlisSayisi);
                    komut.Parameters.AddWithValue("@Tarih", string.IsNullOrWhiteSpace(skor.Tarih)
                        ? DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)
                        : skor.Tarih);
                    komut.ExecuteNonQuery();
                }
            }
        }

        public static DataTable TumSkorlariGetir(int? seviyeFiltre = null)
        {
            DataTable tablo = new DataTable("Skorlar");

            using (SQLiteConnection baglanti = new SQLiteConnection(BaglantiDizesi))
            {
                baglanti.Open();

                using (SQLiteCommand komut = baglanti.CreateCommand())
                {
                    komut.CommandText = @"
                        SELECT Id, KullaniciId, KullaniciAdi, Seviye, Puan,
                               DogruSayisi, YanlisSayisi, Tarih
                        FROM Skorlar
                        WHERE (@Seviye IS NULL OR Seviye = @Seviye)
                        ORDER BY Puan DESC, Tarih DESC;";
                    komut.Parameters.Add("@Seviye", DbType.Int32).Value = seviyeFiltre.HasValue
                        ? (object)seviyeFiltre.Value
                        : DBNull.Value;

                    using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(komut))
                    {
                        adapter.Fill(tablo);
                    }
                }
            }

            return tablo;
        }

        public static List<SkorKaydi> KullaniciSkorlariniGetir(int kullaniciId)
        {
            List<SkorKaydi> skorlar = new List<SkorKaydi>();

            using (SQLiteConnection baglanti = new SQLiteConnection(BaglantiDizesi))
            {
                baglanti.Open();

                using (SQLiteCommand komut = baglanti.CreateCommand())
                {
                    komut.CommandText = @"
                        SELECT Id, KullaniciId, KullaniciAdi, Seviye, Puan,
                               DogruSayisi, YanlisSayisi, Tarih
                        FROM Skorlar
                        WHERE KullaniciId = @KullaniciId
                        ORDER BY Id DESC;";
                    komut.Parameters.AddWithValue("@KullaniciId", kullaniciId);

                    using (SQLiteDataReader okuyucu = komut.ExecuteReader())
                    {
                        while (okuyucu.Read())
                        {
                            skorlar.Add(new SkorKaydi
                            {
                                Id = okuyucu.GetInt32(0),
                                KullaniciId = okuyucu.GetInt32(1),
                                KullaniciAdi = okuyucu.GetString(2),
                                Seviye = okuyucu.GetInt32(3),
                                Puan = okuyucu.GetInt32(4),
                                DogruSayisi = okuyucu.GetInt32(5),
                                YanlisSayisi = okuyucu.GetInt32(6),
                                Tarih = okuyucu.GetString(7)
                            });
                        }
                    }
                }
            }

            return skorlar;
        }
    }
}
