using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Drawing;
using System.IO;

namespace KoreceHafizaOyunu
{
    public static class Veritabani
    {
        public static string dbYolu = "Data Source=oyun.db;Version=3;";

        public static readonly string[] TumSeviyeler = new string[]
{
    "Seviye 1 - Kolay (3x2)",
    "Seviye 2 - Orta (3x4)",
    "Seviye 3 - Zor (4x4)",
    "Seviye 4 - Uzman (6x4)"
};

        public static int KelimeSayisiGetir()
        {
            try
            {
                using (SQLiteConnection baglanti = new SQLiteConnection(dbYolu))
                {
                    baglanti.Open();
                    using (SQLiteCommand cmd = new SQLiteCommand("SELECT COUNT(*) FROM Kelimeler", baglanti))
                    {
                        object sonuc = cmd.ExecuteScalar();
                        return sonuc == null || sonuc == DBNull.Value ? 0 : Convert.ToInt32(sonuc);
                    }
                }
            }
            catch
            {
                return 0;
            }
        }

        private static bool _magazaTablolariHazir = false;
        private static readonly object _magazaKilit = new object();
        private static readonly Random _magazaRnd = new Random();

        // ==================== VERİTABANI KURULUMU ====================
        public static void KurulumYap()
        {
            if (!File.Exists("oyun.db"))
            {
                SQLiteConnection.CreateFile("oyun.db");
            }

            using (SQLiteConnection baglanti = new SQLiteConnection(dbYolu))
            {
                baglanti.Open();

                string temelTablolarSql = @"
                    CREATE TABLE IF NOT EXISTS Kullanicilar (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        KullaniciAdi TEXT UNIQUE NOT NULL,
                        Sifre TEXT NOT NULL
                    );

                    CREATE TABLE IF NOT EXISTS Skorlar (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        KullaniciAdi TEXT NOT NULL,
                        Seviye TEXT NOT NULL,
                        Puan INTEGER NOT NULL,
                        HamleSayisi INTEGER NOT NULL,
                        SureSaniye INTEGER NOT NULL,
                        Tarih TEXT NOT NULL
                    );

                    CREATE TABLE IF NOT EXISTS Kelimeler (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Korece TEXT UNIQUE NOT NULL,
                        Turkce TEXT NOT NULL
                    );

                    CREATE INDEX IF NOT EXISTS idx_skorlar_kullanici ON Skorlar(KullaniciAdi);
                    CREATE INDEX IF NOT EXISTS idx_skorlar_seviye ON Skorlar(Seviye);
                    CREATE INDEX IF NOT EXISTS idx_skorlar_puan ON Skorlar(Puan DESC);";

                using (SQLiteCommand cmd = new SQLiteCommand(temelTablolarSql, baglanti))
                {
                    cmd.ExecuteNonQuery();
                }

                BaslangicKelimeleriniEkle(baglanti);
                MagazaTablolariniOlustur(baglanti);
            }
        }

        private static void BaslangicKelimeleriniEkle(SQLiteConnection baglanti)
        {
            using (SQLiteCommand cmdSay = new SQLiteCommand("SELECT COUNT(1) FROM Kelimeler", baglanti))
            {
                int adet = Convert.ToInt32(cmdSay.ExecuteScalar());
                if (adet > 0) return;
            }

            List<Tuple<string, string>> kelimeler = new List<Tuple<string, string>>
            {
                Tuple.Create("안녕하세요", "Merhaba"),
                Tuple.Create("감사합니다", "Teşekkür ederim"),
                Tuple.Create("죄송합니다", "Özür dilerim"),
                Tuple.Create("네", "Evet"),
                Tuple.Create("아니요", "Hayır"),
                Tuple.Create("사랑", "Sevgi"),
                Tuple.Create("친구", "Arkadaş"),
                Tuple.Create("가족", "Aile"),
                Tuple.Create("엄마", "Anne"),
                Tuple.Create("아빠", "Baba"),
                Tuple.Create("언니", "Abla"),
                Tuple.Create("오빠", "Abi"),
                Tuple.Create("물", "Su"),
                Tuple.Create("커피", "Kahve"),
                Tuple.Create("차", "Çay"),
                Tuple.Create("우유", "Süt"),
                Tuple.Create("빵", "Ekmek"),
                Tuple.Create("밥", "Pilav"),
                Tuple.Create("사과", "Elma"),
                Tuple.Create("딸기", "Çilek"),
                Tuple.Create("바나나", "Muz"),
                Tuple.Create("집", "Ev"),
                Tuple.Create("학교", "Okul"),
                Tuple.Create("도서관", "Kütüphane"),
                Tuple.Create("병원", "Hastane"),
                Tuple.Create("시장", "Pazar"),
                Tuple.Create("책", "Kitap"),
                Tuple.Create("연필", "Kurşun kalem"),
                Tuple.Create("가방", "Çanta"),
                Tuple.Create("핸드폰", "Telefon"),
                Tuple.Create("컴퓨터", "Bilgisayar"),
                Tuple.Create("고양이", "Kedi"),
                Tuple.Create("강아지", "Köpek"),
                Tuple.Create("토끼", "Tavşan"),
                Tuple.Create("새", "Kuş"),
                Tuple.Create("꽃", "Çiçek"),
                Tuple.Create("나무", "Ağaç"),
                Tuple.Create("하늘", "Gökyüzü"),
                Tuple.Create("별", "Yıldız"),
                Tuple.Create("달", "Ay"),
                Tuple.Create("해", "Güneş"),
                Tuple.Create("비", "Yağmur"),
                Tuple.Create("눈", "Kar"),
                Tuple.Create("바람", "Rüzgar"),
                Tuple.Create("바다", "Deniz"),
                Tuple.Create("산", "Dağ"),
                Tuple.Create("노래", "Şarkı"),
                Tuple.Create("영화", "Film"),
                Tuple.Create("사진", "Fotoğraf"),
                Tuple.Create("시간", "Zaman"),
                Tuple.Create("오늘", "Bugün"),
                Tuple.Create("내일", "Yarın"),
                Tuple.Create("어제", "Dün"),
                Tuple.Create("봄", "İlkbahar"),
                Tuple.Create("여름", "Yaz"),
                Tuple.Create("가을", "Sonbahar"),
                Tuple.Create("겨울", "Kış"),
                Tuple.Create("행복", "Mutluluk"),
                Tuple.Create("꿈", "Rüya"),
                Tuple.Create("마음", "Kalp")
            };

            using (SQLiteTransaction tr = baglanti.BeginTransaction())
            {
                using (SQLiteCommand cmd = new SQLiteCommand(
                    "INSERT OR IGNORE INTO Kelimeler (Korece, Turkce) VALUES (@k, @t)", baglanti, tr))
                {
                    SQLiteParameter pK = cmd.Parameters.Add("@k", System.Data.DbType.String);
                    SQLiteParameter pT = cmd.Parameters.Add("@t", System.Data.DbType.String);

                    for (int i = 0; i < kelimeler.Count; i++)
                    {
                        pK.Value = kelimeler[i].Item1;
                        pT.Value = kelimeler[i].Item2;
                        cmd.ExecuteNonQuery();
                    }
                }
                tr.Commit();
            }
        }

        // ==================== MODELLER ====================
        public class OyuncuEnvanterBilgisi
        {
            public string KullaniciAdi { get; set; }
            public int ToplamKazanilan { get; set; }
            public int BonusIade { get; set; }
            public int Harcanan { get; set; }
            public int Bakiye { get; set; }
            public string SeciliTema { get; set; }
            public int JokerZaman { get; set; }
            public int JokerDikiz { get; set; }
            public int JokerKalkan { get; set; }
        }

        public class KoleksiyonKartiTanimi
        {
            public string Kod { get; set; }
            public string Korece { get; set; }
            public string Ad { get; set; }
            public string Nadirlik { get; set; }
            public string Aciklama { get; set; }
            public int IadePuan { get; set; }
        }

        public class TemaTanimi
        {
            public string Kod { get; set; }
            public string Ad { get; set; }
            public int Fiyat { get; set; }
            public string Aciklama { get; set; }
            public Color Renk1 { get; set; }
            public Color Renk2 { get; set; }
            public Color Renk3 { get; set; }
            public Color KenarRenk { get; set; }
        }

        public class KutuSonucu
        {
            public bool Basarili { get; set; }
            public string Mesaj { get; set; }
            public KoleksiyonKartiTanimi Kart { get; set; }
            public bool YeniMi { get; set; }
            public int IadePuan { get; set; }
            public int ToplamAdet { get; set; }
            public int KalanBakiye { get; set; }
        }

        // ==================== KOLEKSİYON KARTLARI (16 ADET) ====================
        public static readonly List<KoleksiyonKartiTanimi> TumKartlar = new List<KoleksiyonKartiTanimi>
        {
            // Yaygın (5 Kart - Tekrar iadesi: 15 Puan)
            new KoleksiyonKartiTanimi { Kod = "kimchi", Korece = "김치", Ad = "Kimchi", Nadirlik = "Yaygın", Aciklama = "Geleneksel fermente Kore lezzeti", IadePuan = 15 },
            new KoleksiyonKartiTanimi { Kod = "ramyeon", Korece = "라면", Ad = "Ramyeon", Nadirlik = "Yaygın", Aciklama = "Sıcacık baharatlı Kore eriştesi", IadePuan = 15 },
            new KoleksiyonKartiTanimi { Kod = "tteokbokki", Korece = "떡볶이", Ad = "Tteokbokki", Nadirlik = "Yaygın", Aciklama = "Tatlı-acı sokak pirinç keki", IadePuan = 15 },
            new KoleksiyonKartiTanimi { Kod = "kalp", Korece = "사랑", Ad = "Kore Kalbi", Nadirlik = "Yaygın", Aciklama = "Parmak kalple sevgi selamı", IadePuan = 15 },
            new KoleksiyonKartiTanimi { Kod = "cay", Korece = "차", Ad = "Çaydanlık", Nadirlik = "Yaygın", Aciklama = "Huzurlu geleneksel Kore çayı", IadePuan = 15 },

            // Nadir (5 Kart - Tekrar iadesi: 30 Puan)
            new KoleksiyonKartiTanimi { Kod = "sakura", Korece = "벚꽃", Ad = "Kiraz Çiçeği", Nadirlik = "Nadir", Aciklama = "İlkbaharda açan pembe yapraklar", IadePuan = 30 },
            new KoleksiyonKartiTanimi { Kod = "fener", Korece = "등불", Ad = "Kore Feneri", Nadirlik = "Nadir", Aciklama = "Geceyi aydınlatan festival ışığı", IadePuan = 30 },
            new KoleksiyonKartiTanimi { Kod = "yelpaze", Korece = "부채", Ad = "Kore Yelpazesi", Nadirlik = "Nadir", Aciklama = "Zarif işlemeli el yelpazesi", IadePuan = 30 },
            new KoleksiyonKartiTanimi { Kod = "kedi", Korece = "고양이", Ad = "Maskot Kedi", Nadirlik = "Nadir", Aciklama = "Tatlı pembe kulaklı şans kedisi", IadePuan = 30 },
            new KoleksiyonKartiTanimi { Kod = "kopek", Korece = "강아지", Ad = "Jindo Köpeği", Nadirlik = "Nadir", Aciklama = "Sadık ve sevimli Kore dostu", IadePuan = 30 },

            // Epik (4 Kart - Tekrar iadesi: 60 Puan)
            new KoleksiyonKartiTanimi { Kod = "hanbok", Korece = "한복", Ad = "Hanboklu Tavşan", Nadirlik = "Epik", Aciklama = "Mor-pembe hanboklu şirin tavşan", IadePuan = 60 },
            new KoleksiyonKartiTanimi { Kod = "seul", Korece = "서울타워", Ad = "Seul Kulesi", Nadirlik = "Epik", Aciklama = "Namsan tepesinde ışıklı kule", IadePuan = 60 },
            new KoleksiyonKartiTanimi { Kod = "ay", Korece = "달빛", Ad = "Gece Ayı", Nadirlik = "Epik", Aciklama = "Mor gökyüzünde gümüş ay ışığı", IadePuan = 60 },
            new KoleksiyonKartiTanimi { Kod = "mikrofon", Korece = "노래", Ad = "Kristal Mikrofon", Nadirlik = "Epik", Aciklama = "Parıltılı K-Pop sahne yıldızı", IadePuan = 60 },

            // Efsanevi (2 Kart - Tekrar iadesi: 100 Puan)
            new KoleksiyonKartiTanimi { Kod = "saray", Korece = "궁궐", Ad = "Altın Hanok Sarayı", Nadirlik = "Efsanevi", Aciklama = "Muhteşem geleneksel saray avlusu", IadePuan = 100 },
            new KoleksiyonKartiTanimi { Kod = "tac", Korece = "왕관", Ad = "Işıltılı Kore Tacı", Nadirlik = "Efsanevi", Aciklama = "Simli efsanevi şampiyon tacı", IadePuan = 100 }
        };

        // ==================== KART ARKASI TEMALARI (4 ADET) ====================
        public static readonly List<TemaTanimi> TumTemalar = new List<TemaTanimi>
        {
            new TemaTanimi
            {
                Kod = "orkide",
                Ad = "Canlı Orkide",
                Fiyat = 0,
                Aciklama = "Fuşya, orkide ve mor gradyan + gümüş yıldızlar",
                Renk1 = Color.FromArgb(255, 20, 147),
                Renk2 = Color.FromArgb(168, 36, 230),
                Renk3 = Color.FromArgb(107, 15, 156),
                KenarRenk = Color.FromArgb(252, 207, 248)
            },
            new TemaTanimi
            {
                Kod = "galaksi",
                Ad = "Gece Galaksisi",
                Fiyat = 200,
                Aciklama = "Derin mürdüm, elektrik mor ve yoğun yıldız tozu",
                Renk1 = Color.FromArgb(109, 40, 217),
                Renk2 = Color.FromArgb(59, 7, 100),
                Renk3 = Color.FromArgb(30, 27, 75),
                KenarRenk = Color.FromArgb(216, 180, 254)
            },
            new TemaTanimi
            {
                Kod = "seker",
                Ad = "Şeker Fuşya",
                Fiyat = 250,
                Aciklama = "Sıcak pembe, şeker fuşya ve parlak mini kalpler",
                Renk1 = Color.FromArgb(255, 77, 166),
                Renk2 = Color.FromArgb(255, 20, 147),
                Renk3 = Color.FromArgb(192, 132, 252),
                KenarRenk = Color.FromArgb(255, 224, 244)
            },
            new TemaTanimi
            {
                Kod = "gulaltin",
                Ad = "Gül Altın Sim",
                Fiyat = 400,
                Aciklama = "Pembe, sedef mor ve parıltılı gül-altın çerçeve",
                Renk1 = Color.FromArgb(230, 0, 126),
                Renk2 = Color.FromArgb(244, 114, 182),
                Renk3 = Color.FromArgb(139, 47, 201),
                KenarRenk = Color.FromArgb(252, 211, 77)
            }
        };

        public static TemaTanimi TemaBilgisiGetir(string temaKodu)
        {
            for (int i = 0; i < TumTemalar.Count; i++)
            {
                if (TumTemalar[i].Kod == temaKodu) return TumTemalar[i];
            }
            return TumTemalar[0];
        }

        public static int KutuFiyatiGetir(string kutuKodu)
        {
            switch (kutuKodu)
            {
                case "gul": return 50;
                case "orkide": return 150;
                case "elmas": return 350;
                default: return 0;
            }
        }

        public static int JokerFiyatiGetir(string jokerKodu)
        {
            switch (jokerKodu)
            {
                case "zaman": return 80;
                case "dikiz": return 120;
                case "kalkan": return 150;
                default: return 0;
            }
        }

        // ==================== MAĞAZA TABLOLARI VE İŞLEMLERİ ====================
        public static void MagazaTablolariniOlustur()
        {
            if (_magazaTablolariHazir) return;
            lock (_magazaKilit)
            {
                if (_magazaTablolariHazir) return;
                using (SQLiteConnection baglanti = new SQLiteConnection(dbYolu))
                {
                    baglanti.Open();
                    MagazaTablolariniOlustur(baglanti);
                }
            }
        }

        private static void MagazaTablolariniOlustur(SQLiteConnection baglanti)
        {
            string sql = @"
                CREATE TABLE IF NOT EXISTS OyuncuEnvanter (
                    KullaniciAdi TEXT PRIMARY KEY,
                    HarcananPuan INTEGER NOT NULL DEFAULT 0,
                    BonusIadePuan INTEGER NOT NULL DEFAULT 0,
                    SeciliTema TEXT NOT NULL DEFAULT 'orkide',
                    JokerZaman INTEGER NOT NULL DEFAULT 0,
                    JokerDikiz INTEGER NOT NULL DEFAULT 0,
                    JokerKalkan INTEGER NOT NULL DEFAULT 0
                );

                CREATE TABLE IF NOT EXISTS KoleksiyonKartlari (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    KullaniciAdi TEXT NOT NULL,
                    KartKodu TEXT NOT NULL,
                    Adet INTEGER NOT NULL DEFAULT 1,
                    IlkKazanmaTarihi TEXT NOT NULL,
                    UNIQUE(KullaniciAdi, KartKodu)
                );

                CREATE TABLE IF NOT EXISTS AcilanTemalar (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    KullaniciAdi TEXT NOT NULL,
                    TemaKodu TEXT NOT NULL,
                    AcilmaTarihi TEXT NOT NULL,
                    UNIQUE(KullaniciAdi, TemaKodu)
                );";

            using (SQLiteCommand cmd = new SQLiteCommand(sql, baglanti))
            {
                cmd.ExecuteNonQuery();
            }
            _magazaTablolariHazir = true;
        }

        private static void EnvanterSatiriGarantiEt(SQLiteConnection baglanti, SQLiteTransaction tr, string kullaniciAdi)
        {
            using (SQLiteCommand cmd = new SQLiteCommand(
                "INSERT OR IGNORE INTO OyuncuEnvanter (KullaniciAdi) VALUES (@k)", baglanti, tr))
            {
                cmd.Parameters.AddWithValue("@k", kullaniciAdi);
                cmd.ExecuteNonQuery();
            }
        }

        private static int BakiyeHesapla(SQLiteConnection baglanti, SQLiteTransaction tr, string kullaniciAdi,
            out int toplamKazanilan, out int bonusIade, out int harcanan)
        {
            toplamKazanilan = 0;
            bonusIade = 0;
            harcanan = 0;

            using (SQLiteCommand cmdSkor = new SQLiteCommand(
                "SELECT COALESCE(SUM(Puan), 0) FROM Skorlar WHERE KullaniciAdi = @k", baglanti, tr))
            {
                cmdSkor.Parameters.AddWithValue("@k", kullaniciAdi);
                object sonuc = cmdSkor.ExecuteScalar();
                if (sonuc != null && sonuc != DBNull.Value)
                {
                    toplamKazanilan = Convert.ToInt32(sonuc);
                }
            }

            using (SQLiteCommand cmdEnv = new SQLiteCommand(
                "SELECT HarcananPuan, BonusIadePuan FROM OyuncuEnvanter WHERE KullaniciAdi = @k", baglanti, tr))
            {
                cmdEnv.Parameters.AddWithValue("@k", kullaniciAdi);
                using (SQLiteDataReader dr = cmdEnv.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        harcanan = dr["HarcananPuan"] == DBNull.Value ? 0 : Convert.ToInt32(dr["HarcananPuan"]);
                        bonusIade = dr["BonusIadePuan"] == DBNull.Value ? 0 : Convert.ToInt32(dr["BonusIadePuan"]);
                    }
                }
            }

            return Math.Max(0, toplamKazanilan + bonusIade - harcanan);
        }

        public static OyuncuEnvanterBilgisi EnvanterGetir(string kullaniciAdi)
        {
            OyuncuEnvanterBilgisi bilgi = new OyuncuEnvanterBilgisi
            {
                KullaniciAdi = kullaniciAdi ?? string.Empty,
                SeciliTema = "orkide"
            };
            if (string.IsNullOrWhiteSpace(kullaniciAdi)) return bilgi;

            MagazaTablolariniOlustur();
            using (SQLiteConnection baglanti = new SQLiteConnection(dbYolu))
            {
                baglanti.Open();
                EnvanterSatiriGarantiEt(baglanti, null, kullaniciAdi);

                int kazanilan, bonus, harcanan;
                bilgi.Bakiye = BakiyeHesapla(baglanti, null, kullaniciAdi, out kazanilan, out bonus, out harcanan);
                bilgi.ToplamKazanilan = kazanilan;
                bilgi.BonusIade = bonus;
                bilgi.Harcanan = harcanan;

                using (SQLiteCommand cmd = new SQLiteCommand(
                    "SELECT SeciliTema, JokerZaman, JokerDikiz, JokerKalkan FROM OyuncuEnvanter WHERE KullaniciAdi = @k", baglanti))
                {
                    cmd.Parameters.AddWithValue("@k", kullaniciAdi);
                    using (SQLiteDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            string tema = dr["SeciliTema"] == DBNull.Value ? "orkide" : dr["SeciliTema"].ToString();
                            bilgi.SeciliTema = TemaBilgisiGetir(tema).Kod;
                            bilgi.JokerZaman = dr["JokerZaman"] == DBNull.Value ? 0 : Convert.ToInt32(dr["JokerZaman"]);
                            bilgi.JokerDikiz = dr["JokerDikiz"] == DBNull.Value ? 0 : Convert.ToInt32(dr["JokerDikiz"]);
                            bilgi.JokerKalkan = dr["JokerKalkan"] == DBNull.Value ? 0 : Convert.ToInt32(dr["JokerKalkan"]);
                        }
                    }
                }
            }
            return bilgi;
        }

        public static int BakiyeGetir(string kullaniciAdi)
        {
            return EnvanterGetir(kullaniciAdi).Bakiye;
        }

        public static Dictionary<string, int> SahipOlunanKartlariGetir(string kullaniciAdi)
        {
            Dictionary<string, int> sonuc = new Dictionary<string, int>();
            if (string.IsNullOrWhiteSpace(kullaniciAdi)) return sonuc;

            MagazaTablolariniOlustur();
            using (SQLiteConnection baglanti = new SQLiteConnection(dbYolu))
            {
                baglanti.Open();
                using (SQLiteCommand cmd = new SQLiteCommand(
                    "SELECT KartKodu, Adet FROM KoleksiyonKartlari WHERE KullaniciAdi = @k", baglanti))
                {
                    cmd.Parameters.AddWithValue("@k", kullaniciAdi);
                    using (SQLiteDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            string kod = dr["KartKodu"].ToString();
                            int adet = dr["Adet"] == DBNull.Value ? 1 : Convert.ToInt32(dr["Adet"]);
                            sonuc[kod] = adet;
                        }
                    }
                }
            }
            return sonuc;
        }

        public static HashSet<string> AcilanTemalariGetir(string kullaniciAdi)
        {
            HashSet<string> sonuc = new HashSet<string> { "orkide" };
            if (string.IsNullOrWhiteSpace(kullaniciAdi)) return sonuc;

            MagazaTablolariniOlustur();
            using (SQLiteConnection baglanti = new SQLiteConnection(dbYolu))
            {
                baglanti.Open();
                using (SQLiteCommand cmd = new SQLiteCommand(
                    "SELECT TemaKodu FROM AcilanTemalar WHERE KullaniciAdi = @k", baglanti))
                {
                    cmd.Parameters.AddWithValue("@k", kullaniciAdi);
                    using (SQLiteDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            sonuc.Add(dr["TemaKodu"].ToString());
                        }
                    }
                }
            }
            return sonuc;
        }

        private static KoleksiyonKartiTanimi KutuIcinKartCek(string kutuKodu)
        {
            int zar;
            lock (_magazaKilit)
            {
                zar = _magazaRnd.Next(1, 101);
            }

            string nadirlik;
            if (kutuKodu == "gul")
            {
                if (zar <= 70) nadirlik = "Yaygın";
                else if (zar <= 94) nadirlik = "Nadir";
                else if (zar <= 99) nadirlik = "Epik";
                else nadirlik = "Efsanevi";
            }
            else if (kutuKodu == "orkide")
            {
                if (zar <= 35) nadirlik = "Yaygın";
                else if (zar <= 80) nadirlik = "Nadir";
                else if (zar <= 96) nadirlik = "Epik";
                else nadirlik = "Efsanevi";
            }
            else
            {
                if (zar <= 50) nadirlik = "Nadir";
                else if (zar <= 88) nadirlik = "Epik";
                else nadirlik = "Efsanevi";
            }

            List<KoleksiyonKartiTanimi> havuz = new List<KoleksiyonKartiTanimi>();
            for (int i = 0; i < TumKartlar.Count; i++)
            {
                if (TumKartlar[i].Nadirlik == nadirlik) havuz.Add(TumKartlar[i]);
            }

            int secim;
            lock (_magazaKilit)
            {
                secim = _magazaRnd.Next(0, havuz.Count);
            }
            return havuz[secim];
        }

        public static KutuSonucu KutuAc(string kullaniciAdi, string kutuKodu)
        {
            KutuSonucu sonuc = new KutuSonucu();
            int fiyat = KutuFiyatiGetir(kutuKodu);
            if (string.IsNullOrWhiteSpace(kullaniciAdi) || fiyat <= 0)
            {
                sonuc.Mesaj = "Geçersiz kutu veya kullanıcı bilgisi.";
                return sonuc;
            }

            MagazaTablolariniOlustur();
            using (SQLiteConnection baglanti = new SQLiteConnection(dbYolu))
            {
                baglanti.Open();
                using (SQLiteTransaction tr = baglanti.BeginTransaction())
                {
                    EnvanterSatiriGarantiEt(baglanti, tr, kullaniciAdi);

                    int kazanilan, bonus, harcanan;
                    int bakiye = BakiyeHesapla(baglanti, tr, kullaniciAdi, out kazanilan, out bonus, out harcanan);
                    if (bakiye < fiyat)
                    {
                        tr.Rollback();
                        sonuc.Mesaj = $"Bu kutu için {fiyat} puan gerekiyor. Mevcut bakiyen: {bakiye} puan.";
                        sonuc.KalanBakiye = bakiye;
                        return sonuc;
                    }

                    using (SQLiteCommand cmdHarca = new SQLiteCommand(
                        "UPDATE OyuncuEnvanter SET HarcananPuan = HarcananPuan + @f WHERE KullaniciAdi = @k", baglanti, tr))
                    {
                        cmdHarca.Parameters.AddWithValue("@f", fiyat);
                        cmdHarca.Parameters.AddWithValue("@k", kullaniciAdi);
                        cmdHarca.ExecuteNonQuery();
                    }

                    KoleksiyonKartiTanimi cekilen = KutuIcinKartCek(kutuKodu);
                    int mevcutAdet = 0;

                    using (SQLiteCommand cmdVar = new SQLiteCommand(
                        "SELECT Adet FROM KoleksiyonKartlari WHERE KullaniciAdi = @k AND KartKodu = @kart", baglanti, tr))
                    {
                        cmdVar.Parameters.AddWithValue("@k", kullaniciAdi);
                        cmdVar.Parameters.AddWithValue("@kart", cekilen.Kod);
                        object mevcutObj = cmdVar.ExecuteScalar();
                        if (mevcutObj != null && mevcutObj != DBNull.Value)
                        {
                            mevcutAdet = Convert.ToInt32(mevcutObj);
                        }
                    }

                    if (mevcutAdet == 0)
                    {
                        using (SQLiteCommand cmdEkle = new SQLiteCommand(
                            "INSERT INTO KoleksiyonKartlari (KullaniciAdi, KartKodu, Adet, IlkKazanmaTarihi) VALUES (@k, @kart, 1, @t)", baglanti, tr))
                        {
                            cmdEkle.Parameters.AddWithValue("@k", kullaniciAdi);
                            cmdEkle.Parameters.AddWithValue("@kart", cekilen.Kod);
                            cmdEkle.Parameters.AddWithValue("@t", DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
                            cmdEkle.ExecuteNonQuery();
                        }
                        sonuc.YeniMi = true;
                        sonuc.ToplamAdet = 1;
                        sonuc.IadePuan = 0;
                    }
                    else
                    {
                        using (SQLiteCommand cmdArtir = new SQLiteCommand(
                            "UPDATE KoleksiyonKartlari SET Adet = Adet + 1 WHERE KullaniciAdi = @k AND KartKodu = @kart", baglanti, tr))
                        {
                            cmdArtir.Parameters.AddWithValue("@k", kullaniciAdi);
                            cmdArtir.Parameters.AddWithValue("@kart", cekilen.Kod);
                            cmdArtir.ExecuteNonQuery();
                        }
                        using (SQLiteCommand cmdIade = new SQLiteCommand(
                            "UPDATE OyuncuEnvanter SET BonusIadePuan = BonusIadePuan + @i WHERE KullaniciAdi = @k", baglanti, tr))
                        {
                            cmdIade.Parameters.AddWithValue("@i", cekilen.IadePuan);
                            cmdIade.Parameters.AddWithValue("@k", kullaniciAdi);
                            cmdIade.ExecuteNonQuery();
                        }
                        sonuc.YeniMi = false;
                        sonuc.ToplamAdet = mevcutAdet + 1;
                        sonuc.IadePuan = cekilen.IadePuan;
                    }

                    sonuc.KalanBakiye = Math.Max(0, bakiye - fiyat + sonuc.IadePuan);
                    sonuc.Kart = cekilen;
                    sonuc.Basarili = true;
                    sonuc.Mesaj = sonuc.YeniMi
                        ? $"Harika! Yeni {cekilen.Nadirlik} kart kazandın: {cekilen.Ad} ({cekilen.Korece})"
                        : $"Bu kart zaten vardı (x{sonuc.ToplamAdet})! +{sonuc.IadePuan} bonus puan iade edildi.";

                    tr.Commit();
                }
            }
            return sonuc;
        }

        public static bool JokerSatinAl(string kullaniciAdi, string jokerKodu, out string mesaj, out int kalanBakiye)
        {
            mesaj = string.Empty;
            kalanBakiye = 0;

            string sutun;
            string ad;
            switch (jokerKodu)
            {
                case "zaman": sutun = "JokerZaman"; ad = "Süre Dondurucu"; break;
                case "dikiz": sutun = "JokerDikiz"; ad = "Simli Dikizleme"; break;
                case "kalkan": sutun = "JokerKalkan"; ad = "Hata Kalkanı"; break;
                default:
                    mesaj = "Geçersiz joker seçimi.";
                    return false;
            }

            int fiyat = JokerFiyatiGetir(jokerKodu);
            if (string.IsNullOrWhiteSpace(kullaniciAdi))
            {
                mesaj = "Geçersiz kullanıcı.";
                return false;
            }

            MagazaTablolariniOlustur();
            using (SQLiteConnection baglanti = new SQLiteConnection(dbYolu))
            {
                baglanti.Open();
                using (SQLiteTransaction tr = baglanti.BeginTransaction())
                {
                    EnvanterSatiriGarantiEt(baglanti, tr, kullaniciAdi);

                    int kazanilan, bonus, harcanan;
                    int bakiye = BakiyeHesapla(baglanti, tr, kullaniciAdi, out kazanilan, out bonus, out harcanan);
                    if (bakiye < fiyat)
                    {
                        tr.Rollback();
                        kalanBakiye = bakiye;
                        mesaj = $"{ad} için {fiyat} puan gerekiyor. Mevcut bakiyen: {bakiye} puan.";
                        return false;
                    }

                    using (SQLiteCommand cmd = new SQLiteCommand(
                        $"UPDATE OyuncuEnvanter SET HarcananPuan = HarcananPuan + @f, {sutun} = {sutun} + 1 WHERE KullaniciAdi = @k", baglanti, tr))
                    {
                        cmd.Parameters.AddWithValue("@f", fiyat);
                        cmd.Parameters.AddWithValue("@k", kullaniciAdi);
                        cmd.ExecuteNonQuery();
                    }

                    tr.Commit();
                    kalanBakiye = bakiye - fiyat;
                    mesaj = $"{ad} satın alındı ve oyun çantana eklendi!";
                    return true;
                }
            }
        }

        public static bool JokerKullan(string kullaniciAdi, string jokerKodu)
        {
            string sutun;
            switch (jokerKodu)
            {
                case "zaman": sutun = "JokerZaman"; break;
                case "dikiz": sutun = "JokerDikiz"; break;
                case "kalkan": sutun = "JokerKalkan"; break;
                default: return false;
            }
            if (string.IsNullOrWhiteSpace(kullaniciAdi)) return false;

            MagazaTablolariniOlustur();
            using (SQLiteConnection baglanti = new SQLiteConnection(dbYolu))
            {
                baglanti.Open();
                using (SQLiteTransaction tr = baglanti.BeginTransaction())
                {
                    EnvanterSatiriGarantiEt(baglanti, tr, kullaniciAdi);
                    using (SQLiteCommand cmd = new SQLiteCommand(
                        $"UPDATE OyuncuEnvanter SET {sutun} = {sutun} - 1 WHERE KullaniciAdi = @k AND {sutun} > 0", baglanti, tr))
                    {
                        cmd.Parameters.AddWithValue("@k", kullaniciAdi);
                        int etkilenen = cmd.ExecuteNonQuery();
                        tr.Commit();
                        return etkilenen == 1;
                    }
                }
            }
        }

        public static bool TemaSatinAlVeyaSec(string kullaniciAdi, string temaKodu, out string mesaj, out int kalanBakiye, out bool yeniSatinAlindi)
        {
            mesaj = string.Empty;
            kalanBakiye = 0;
            yeniSatinAlindi = false;

            TemaTanimi tema = TemaBilgisiGetir(temaKodu);
            if (string.IsNullOrWhiteSpace(kullaniciAdi) || tema.Kod != temaKodu)
            {
                mesaj = "Geçersiz tema veya kullanıcı.";
                return false;
            }

            MagazaTablolariniOlustur();
            using (SQLiteConnection baglanti = new SQLiteConnection(dbYolu))
            {
                baglanti.Open();
                using (SQLiteTransaction tr = baglanti.BeginTransaction())
                {
                    EnvanterSatiriGarantiEt(baglanti, tr, kullaniciAdi);

                    bool sahipMi = (tema.Kod == "orkide");
                    if (!sahipMi)
                    {
                        using (SQLiteCommand cmdKontrol = new SQLiteCommand(
                            "SELECT COUNT(1) FROM AcilanTemalar WHERE KullaniciAdi = @k AND TemaKodu = @t", baglanti, tr))
                        {
                            cmdKontrol.Parameters.AddWithValue("@k", kullaniciAdi);
                            cmdKontrol.Parameters.AddWithValue("@t", tema.Kod);
                            sahipMi = Convert.ToInt32(cmdKontrol.ExecuteScalar()) > 0;
                        }
                    }

                    int kazanilan, bonus, harcanan;
                    int bakiye = BakiyeHesapla(baglanti, tr, kullaniciAdi, out kazanilan, out bonus, out harcanan);

                    if (sahipMi)
                    {
                        using (SQLiteCommand cmdSec = new SQLiteCommand(
                            "UPDATE OyuncuEnvanter SET SeciliTema = @t WHERE KullaniciAdi = @k", baglanti, tr))
                        {
                            cmdSec.Parameters.AddWithValue("@t", tema.Kod);
                            cmdSec.Parameters.AddWithValue("@k", kullaniciAdi);
                            cmdSec.ExecuteNonQuery();
                        }
                        tr.Commit();
                        kalanBakiye = bakiye;
                        mesaj = $"\"{tema.Ad}\" kart teması aktif edildi!";
                        return true;
                    }

                    if (bakiye < tema.Fiyat)
                    {
                        tr.Rollback();
                        kalanBakiye = bakiye;
                        mesaj = $"\"{tema.Ad}\" teması için {tema.Fiyat} puan gerekiyor. Mevcut bakiyen: {bakiye} puan.";
                        return false;
                    }

                    using (SQLiteCommand cmdHarca = new SQLiteCommand(
                        "UPDATE OyuncuEnvanter SET HarcananPuan = HarcananPuan + @f, SeciliTema = @t WHERE KullaniciAdi = @k", baglanti, tr))
                    {
                        cmdHarca.Parameters.AddWithValue("@f", tema.Fiyat);
                        cmdHarca.Parameters.AddWithValue("@t", tema.Kod);
                        cmdHarca.Parameters.AddWithValue("@k", kullaniciAdi);
                        cmdHarca.ExecuteNonQuery();
                    }

                    using (SQLiteCommand cmdEkle = new SQLiteCommand(
                        "INSERT INTO AcilanTemalar (KullaniciAdi, TemaKodu, AcilmaTarihi) VALUES (@k, @t, @tarih)", baglanti, tr))
                    {
                        cmdEkle.Parameters.AddWithValue("@k", kullaniciAdi);
                        cmdEkle.Parameters.AddWithValue("@t", tema.Kod);
                        cmdEkle.Parameters.AddWithValue("@tarih", DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
                        cmdEkle.ExecuteNonQuery();
                    }

                    tr.Commit();
                    kalanBakiye = bakiye - tema.Fiyat;
                    yeniSatinAlindi = true;
                    mesaj = $"\"{tema.Ad}\" teması satın alındı ve oyun kartlarına uygulandı!";
                    return true;
                }
            }
        }
    }
}