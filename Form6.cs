using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Reflection;
using System.Windows.Forms;

namespace KoreceHafizaOyunu
{
    public partial class Form6 : Form
    {
        // ==================== CANLI RENK PALETİ (Vivid Orchid & Hot Rose) ====================
        private static readonly Color UstMor = Color.FromArgb(91, 10, 145);          // #5B0A91
        private static readonly Color UstOrkide = Color.FromArgb(147, 51, 234);      // #9333EA
        private static readonly Color UstFusya = Color.FromArgb(230, 0, 126);        // #E6007E

        private static readonly Color CtaPembe = Color.FromArgb(255, 20, 147);       // #FF1493
        private static readonly Color CtaOrkide = Color.FromArgb(168, 36, 230);      // #A824E6
        private static readonly Color CtaMor = Color.FromArgb(107, 15, 156);         // #6B0F9C

        private static readonly Color ZeminPembe = Color.FromArgb(255, 214, 235);    // #FFD6EB
        private static readonly Color ZeminOrta = Color.FromArgb(247, 214, 255);     // #F7D6FF
        private static readonly Color ZeminLila = Color.FromArgb(229, 199, 255);     // #E5C7FF

        private static readonly Color InciBeyaz = Color.FromArgb(255, 255, 255);     // #FFFFFF
        private static readonly Color KenarOrkide = Color.FromArgb(228, 168, 244);   // #E4A8F4

        private static readonly Color YaziMurdum = Color.FromArgb(59, 7, 100);       // #3B0764
        private static readonly Color YaziSoluk = Color.FromArgb(130, 72, 156);      // #82489C

        private static readonly Color SimBeyaz = Color.FromArgb(255, 255, 255);
        private static readonly Color SimLila = Color.FromArgb(245, 208, 254);
        private static readonly Color SimBuz = Color.FromArgb(224, 231, 255);
        private static readonly Color AltinSim = Color.FromArgb(251, 191, 36);
        private static readonly Color GumusSim = Color.FromArgb(226, 232, 240);

        private sealed class KutuGorunum
        {
            public string Kod { get; set; }
            public string Ad { get; set; }
            public string Etiket { get; set; }
            public string Aciklama { get; set; }
            public string OranBilgisi { get; set; }
            public int Fiyat { get; set; }
            public Color Renk1 { get; set; }
            public Color Renk2 { get; set; }
            public Color KartZemin { get; set; }
        }

        private sealed class JokerGorunum
        {
            public string Kod { get; set; }
            public string Ad { get; set; }
            public string Aciklama { get; set; }
            public int Fiyat { get; set; }
            public Color Renk1 { get; set; }
            public Color Renk2 { get; set; }
            public string Sembol { get; set; }
        }

        private readonly string _kullaniciAdi;
        private Veritabani.OyuncuEnvanterBilgisi _envanter;
        private readonly List<Veritabani.KoleksiyonKartiTanimi> _tumKartlar = new List<Veritabani.KoleksiyonKartiTanimi>();
        private readonly List<Veritabani.KoleksiyonKartiTanimi> _filtreliKartlar = new List<Veritabani.KoleksiyonKartiTanimi>();
        private readonly List<Veritabani.TemaTanimi> _tumTemalar = new List<Veritabani.TemaTanimi>();
        private Dictionary<string, int> _sahipOlunanKartlar = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        private HashSet<string> _acilanTemalar = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        private readonly List<KutuGorunum> _kutular = new List<KutuGorunum>();
        private readonly List<JokerGorunum> _jokerler = new List<JokerGorunum>();
        private readonly List<Button> _temaButonlari = new List<Button>();

        private int _aktifSekme = 0;
        private int _albumFiltre = 0; // 0 = Tümü, 1 = Açılanlar, 2 = Kilitli
        private int _hoverKartIndex = -1;
        private int _acilanKartSayisi = 0;
        private int _toplamKartAdet = 0;

        // Kutu açılış animasyon durumu
        private Timer _pariltiTimer;
        private float _pariltiFaz = 0f;
        private Timer _kutuAnimTimer;
        private bool _kutuAnimAktif = false;
        private int _kutuAnimAdim = 0;
        private const int KutuAnimToplamAdim = 14;
        private string _acilanKutuKodu = string.Empty;
        private Veritabani.KutuSonucu _bekleyenSonuc;
        private Veritabani.KutuSonucu _sonSonuc;
        private readonly Random _rnd = new Random();

        public Form6() : this(null)
        {
        }

        public Form6(string kullaniciAdi)
        {
            _kullaniciAdi = string.IsNullOrWhiteSpace(kullaniciAdi) ? "Misafir" : kullaniciAdi.Trim();
            InitializeComponent();

            _temaButonlari.Add(btnTema0);
            _temaButonlari.Add(btnTema1);
            _temaButonlari.Add(btnTema2);
            _temaButonlari.Add(btnTema3);

            TanimlariYukle();
            StilVeOlaylariBagla();

            this.Load += Form6_Load;
            this.FormClosed += Form6_FormClosed;
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            if (this.DesignMode) return;

            lblAltBaslik.Text = $"{_kullaniciAdi} • Şans kutuları, Kore kültürü kart albümü, jokerler ve temalar";
            TumVerileriYenile();
            SekmeSec(0);

            _pariltiTimer = new Timer();
            _pariltiTimer.Interval = 105;
            _pariltiTimer.Tick += delegate
            {
                if (this.IsDisposed || !this.Visible) return;
                _pariltiFaz += 0.17f;
                pnlUst.Invalidate();
                if (_aktifSekme == 0)
                {
                    pnlKutular.Invalidate();
                    pnlKutuSonuc.Invalidate();
                }
                else if (_aktifSekme == 1 && _acilanKartSayisi > 0)
                {
                    pnlAlbumIzgara.Invalidate();
                }
            };
            _pariltiTimer.Start();

            _kutuAnimTimer = new Timer();
            _kutuAnimTimer.Interval = 52;
            _kutuAnimTimer.Tick += KutuAnimTimer_Tick;
        }

        private void Form6_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (_pariltiTimer != null)
            {
                _pariltiTimer.Stop();
                _pariltiTimer.Dispose();
                _pariltiTimer = null;
            }
            if (_kutuAnimTimer != null)
            {
                _kutuAnimTimer.Stop();
                _kutuAnimTimer.Dispose();
                _kutuAnimTimer = null;
            }
        }

        // ==================== VERİ & TANIM YÜKLEME ====================
        private void TanimlariYukle()
        {
            _kutular.Clear();
            _kutular.Add(new KutuGorunum
            {
                Kod = "gul",
                Ad = "Gül Kutusu",
                Etiket = "BAŞLANGIÇ",
                Aciklama = "Tatlı bir sürpriz! Kore kültürü koleksiyonuna başlamak için ideal.",
                OranBilgisi = "Yaygın & Nadir kart ağırlıklı",
                Fiyat = GuvenliKutuFiyati("gul", 50),
                Renk1 = Color.FromArgb(244, 114, 182),
                Renk2 = UstFusya,
                KartZemin = Color.FromArgb(255, 240, 248)
            });
            _kutular.Add(new KutuGorunum
            {
                Kod = "orkide",
                Ad = "Orkide Simli Kutu",
                Etiket = "POPÜLER",
                Aciklama = "Nadir ve destansı Kore kültürü kartları için artırılmış şans.",
                OranBilgisi = "Yüksek Nadir & Destansı oranı",
                Fiyat = GuvenliKutuFiyati("orkide", 150),
                Renk1 = CtaOrkide,
                Renk2 = UstMor,
                KartZemin = Color.FromArgb(249, 238, 255)
            });
            _kutular.Add(new KutuGorunum
            {
                Kod = "elmas",
                Ad = "Elmas Işıltılı Kutu",
                Etiket = "EFSANEVİ",
                Aciklama = "Göz kamaştıran efsanevi kart avı için en yüksek nadirlik şansı!",
                OranBilgisi = "En yüksek Efsanevi kart şansı",
                Fiyat = GuvenliKutuFiyati("elmas", 350),
                Renk1 = AltinSim,
                Renk2 = CtaPembe,
                KartZemin = Color.FromArgb(255, 246, 238)
            });

            _jokerler.Clear();
            _jokerler.Add(new JokerGorunum
            {
                Kod = "zaman",
                Ad = "Süre Dondurucu",
                Aciklama = "Oyun süresini 10 saniye boyunca durdurur, rahatça eşleştirme yapmanı sağlar.",
                Fiyat = GuvenliJokerFiyati("zaman", 80),
                Renk1 = CtaPembe,
                Renk2 = UstFusya,
                Sembol = "saat"
            });
            _jokerler.Add(new JokerGorunum
            {
                Kod = "dikiz",
                Ad = "Simli Dikiz",
                Aciklama = "Tüm kapalı kartları 2.5 saniye boyunca geçici olarak görünür hâle getirir.",
                Fiyat = GuvenliJokerFiyati("dikiz", 120),
                Renk1 = UstOrkide,
                Renk2 = CtaOrkide,
                Sembol = "yildiz"
            });
            _jokerler.Add(new JokerGorunum
            {
                Kod = "kalkan",
                Ad = "Hata Kalkanı",
                Aciklama = "Bir sonraki yanlış eşleşmede puan cezasını ve kombo sıfırlamasını engeller.",
                Fiyat = GuvenliJokerFiyati("kalkan", 150),
                Renk1 = UstMor,
                Renk2 = CtaOrkide,
                Sembol = "kalkan"
            });

            _tumKartlar.Clear();
            try
            {
                if (Veritabani.TumKartlar != null)
                {
                    foreach (Veritabani.KoleksiyonKartiTanimi k in Veritabani.TumKartlar)
                    {
                        if (k != null) _tumKartlar.Add(k);
                    }
                }
            }
            catch
            {
                // Veritabani listesi boşsa sessizce geç
            }

            _tumTemalar.Clear();
            try
            {
                if (Veritabani.TumTemalar != null)
                {
                    foreach (Veritabani.TemaTanimi t in Veritabani.TumTemalar)
                    {
                        if (t != null) _tumTemalar.Add(t);
                    }
                }
            }
            catch
            {
                // Tema listesi okunamazsa yedek temalar eklenir
            }
        }

        private void TumVerileriYenile()
        {
            try
            {
                _envanter = Veritabani.EnvanterGetir(_kullaniciAdi);
            }
            catch
            {
                _envanter = null;
            }

            if (_envanter == null)
            {
                _envanter = new Veritabani.OyuncuEnvanterBilgisi
                {
                    KullaniciAdi = _kullaniciAdi,
                    SeciliTema = "orkide"
                };
            }

            try
            {
                Dictionary<string, int> dict = Veritabani.SahipOlunanKartlariGetir(_kullaniciAdi);
                _sahipOlunanKartlar = dict != null
                    ? new Dictionary<string, int>(dict, StringComparer.OrdinalIgnoreCase)
                    : new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            }
            catch
            {
                _sahipOlunanKartlar = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            }

            try
            {
                HashSet<string> set = Veritabani.AcilanTemalariGetir(_kullaniciAdi);
                _acilanTemalar = set != null
                    ? new HashSet<string>(set, StringComparer.OrdinalIgnoreCase)
                    : new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            }
            catch
            {
                _acilanTemalar = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            }

            if (!_acilanTemalar.Contains("orkide"))
            {
                _acilanTemalar.Add("orkide");
            }

            _acilanKartSayisi = 0;
            _toplamKartAdet = 0;
            foreach (Veritabani.KoleksiyonKartiTanimi k in _tumKartlar)
            {
                int adet;
                if (_sahipOlunanKartlar.TryGetValue(k.Kod, out adet) && adet > 0)
                {
                    _acilanKartSayisi++;
                    _toplamKartAdet += adet;
                }
            }

            int toplamKart = _tumKartlar.Count > 0 ? _tumKartlar.Count : 16;
            lblBakiyeRozet.Text = $"Bakiye: {_envanter.Bakiye} Puan  •  {_acilanKartSayisi}/{toplamKart} Kart";
            lblBakiyeRozet.Invalidate();

            lblMagazaBakiye.Text = $"Mevcut Bakiye: {_envanter.Bakiye} Puan";
            btnTabAlbum.Text = $"Koleksiyon Albümü ({_acilanKartSayisi}/{toplamKart})";

            ButonMetinleriniGuncelle();
            AlbumFiltreUygula();

            pnlKutuUst.Invalidate();
            pnlKutular.Invalidate();
            pnlKutuSonuc.Invalidate();
            pnlAlbumUst.Invalidate();
            pnlAlbumIzgara.Invalidate();
            pnlMagaza.Invalidate();
        }

        private void ButonMetinleriniGuncelle()
        {
            if (_kutular.Count >= 3)
            {
                btnKutuGul.Text = $"{_kutular[0].Ad} Aç ({_kutular[0].Fiyat} Puan)";
                btnKutuOrkide.Text = $"Orkide Kutusu Aç ({_kutular[1].Fiyat} Puan)";
                btnKutuElmas.Text = $"Elmas Kutusu Aç ({_kutular[2].Fiyat} Puan)";
            }

            if (_jokerler.Count >= 3)
            {
                btnJokerZaman.Text = $"Satın Al ({_jokerler[0].Fiyat} Puan)";
                btnJokerDikiz.Text = $"Satın Al ({_jokerler[1].Fiyat} Puan)";
                btnJokerKalkan.Text = $"Satın Al ({_jokerler[2].Fiyat} Puan)";
            }

            string seciliTema = string.IsNullOrWhiteSpace(_envanter.SeciliTema) ? "orkide" : _envanter.SeciliTema;
            for (int i = 0; i < _temaButonlari.Count; i++)
            {
                Button btn = _temaButonlari[i];
                if (i < _tumTemalar.Count)
                {
                    Veritabani.TemaTanimi t = _tumTemalar[i];
                    btn.Visible = true;
                    bool acik = t.Fiyat == 0 || _acilanTemalar.Contains(t.Kod);
                    bool secili = string.Equals(seciliTema, t.Kod, StringComparison.OrdinalIgnoreCase);

                    if (secili)
                    {
                        btn.Text = "Seçili Tema";
                        btn.ForeColor = UstMor;
                    }
                    else if (acik)
                    {
                        btn.Text = "Temayı Kullan";
                        btn.ForeColor = UstOrkide;
                    }
                    else
                    {
                        btn.Text = $"Aç ({t.Fiyat} Puan)";
                        btn.ForeColor = Color.White;
                    }
                    btn.Invalidate();
                }
                else
                {
                    btn.Visible = false;
                }
            }
        }

        private void AlbumFiltreUygula()
        {
            _filtreliKartlar.Clear();
            foreach (Veritabani.KoleksiyonKartiTanimi k in _tumKartlar)
            {
                int adet;
                bool acik = _sahipOlunanKartlar.TryGetValue(k.Kod, out adet) && adet > 0;
                if (_albumFiltre == 0 || (_albumFiltre == 1 && acik) || (_albumFiltre == 2 && !acik))
                {
                    _filtreliKartlar.Add(k);
                }
            }

            int toplam = _tumKartlar.Count;
            btnFiltreTumu.Text = $"Tümü ({toplam})";
            btnFiltreAcilan.Text = $"Açılanlar ({_acilanKartSayisi})";
            btnFiltreKilitli.Text = $"Kilitli ({Math.Max(0, toplam - _acilanKartSayisi)})";

            btnFiltreTumu.Invalidate();
            btnFiltreAcilan.Invalidate();
            btnFiltreKilitli.Invalidate();
            _hoverKartIndex = -1;
            pnlAlbumIzgara.Invalidate();
        }

        // ==================== ETKİLEŞİM OLAYLARI ====================
        private void KutuAcTiklandi(string kutuKodu)
        {
            if (_kutuAnimAktif) return;

            Veritabani.KutuSonucu sonuc;
            try
            {
                sonuc = Veritabani.KutuAc(_kullaniciAdi, kutuKodu);
            }
            catch (Exception ex)
            {
                MesajFormu.Hata("Kutu Hatası", "Şans kutusu açılırken bir hata oluştu:\n" + ex.Message);
                return;
            }

            if (sonuc == null || !sonuc.Basarili)
            {
                string mesaj = (sonuc != null && !string.IsNullOrWhiteSpace(sonuc.Mesaj))
                    ? sonuc.Mesaj
                    : "Bu kutuyu açmak için yeterli puanın bulunmuyor.";
                MesajFormu.Uyari("Kutu Açılamadı", mesaj);
                return;
            }

            _acilanKutuKodu = kutuKodu;
            _bekleyenSonuc = sonuc;
            _kutuAnimAktif = true;
            _kutuAnimAdim = 0;
            KutuButonlariniAyarla(false);

            if (_kutuAnimTimer != null)
            {
                _kutuAnimTimer.Start();
            }
            else
            {
                KutuAnimasyonuBitir();
            }
        }

        private void KutuAnimTimer_Tick(object sender, EventArgs e)
        {
            if (this.IsDisposed) return;
            _kutuAnimAdim++;
            pnlKutuSonuc.Invalidate();
            if (_kutuAnimAdim >= KutuAnimToplamAdim)
            {
                KutuAnimasyonuBitir();
            }
        }

        private void KutuAnimasyonuBitir()
        {
            if (_kutuAnimTimer != null) _kutuAnimTimer.Stop();
            _kutuAnimAktif = false;
            _sonSonuc = _bekleyenSonuc;
            _bekleyenSonuc = null;
            KutuButonlariniAyarla(true);
            TumVerileriYenile();
        }

        private void KutuButonlariniAyarla(bool aktif)
        {
            btnKutuGul.Enabled = aktif;
            btnKutuOrkide.Enabled = aktif;
            btnKutuElmas.Enabled = aktif;
            btnKutuGul.Invalidate();
            btnKutuOrkide.Invalidate();
            btnKutuElmas.Invalidate();
        }

        private void JokerSatinAlTiklandi(string jokerKodu)
        {
            string mesaj;
            int kalanBakiye;
            bool ok;
            try
            {
                ok = Veritabani.JokerSatinAl(_kullaniciAdi, jokerKodu, out mesaj, out kalanBakiye);
            }
            catch (Exception ex)
            {
                MesajFormu.Hata("Satın Alma Hatası", "Joker satın alınırken hata oluştu:\n" + ex.Message);
                return;
            }

            if (ok)
            {
                TumVerileriYenile();
                MesajFormu.Basari("Joker Eklendi", $"{mesaj}\nKalan Bakiye: {kalanBakiye} Puan");
            }
            else
            {
                MesajFormu.Uyari("Satın Alınamadı", string.IsNullOrWhiteSpace(mesaj) ? "Yetersiz bakiye." : mesaj);
            }
        }

        private void TemaTiklandi(int index)
        {
            if (index < 0 || index >= _tumTemalar.Count) return;
            Veritabani.TemaTanimi tema = _tumTemalar[index];

            string mesaj;
            int kalanBakiye;
            bool yeniAlindi;
            bool ok;
            try
            {
                ok = Veritabani.TemaSatinAlVeyaSec(_kullaniciAdi, tema.Kod, out mesaj, out kalanBakiye, out yeniAlindi);
            }
            catch (Exception ex)
            {
                MesajFormu.Hata("Tema Hatası", "Tema işlemi sırasında hata oluştu:\n" + ex.Message);
                return;
            }

            if (ok)
            {
                TumVerileriYenile();
                if (yeniAlindi)
                {
                    MesajFormu.Basari("Yeni Tema Açıldı!", $"{mesaj}\nKalan Bakiye: {kalanBakiye} Puan");
                }
                else
                {
                    MesajFormu.Bilgi("Tema Seçildi", mesaj);
                }
            }
            else
            {
                MesajFormu.Uyari("İşlem Başarısız", string.IsNullOrWhiteSpace(mesaj) ? "Tema açılamadı." : mesaj);
            }
        }

        private void PnlAlbumIzgara_MouseClick(object sender, MouseEventArgs e)
        {
            for (int i = 0; i < _filtreliKartlar.Count; i++)
            {
                if (!AlbumKartAlani(i).Contains(e.Location)) continue;

                Veritabani.KoleksiyonKartiTanimi k = _filtreliKartlar[i];
                int adet;
                bool acik = _sahipOlunanKartlar.TryGetValue(k.Kod, out adet) && adet > 0;
                if (acik)
                {
                    MesajFormu.Bilgi(
                        $"{k.Korece} — {k.Ad}",
                        $"Nadirlik: {k.Nadirlik}\n" +
                        $"Koleksiyonda: {adet} adet\n" +
                        $"Tekrar çıkarsa bonus iade: +{k.IadePuan} Puan\n\n" +
                        k.Aciklama);
                }
                else
                {
                    MesajFormu.Bilgi(
                        "Kilitli Koleksiyon Kartı",
                        $"Bu kart henüz açılmadı!\nNadirlik Sınıfı: {k.Nadirlik}\n\n" +
                        "Şans Kutuları sekmesinden kutu açarak bu Kore kültürü kartını yakalayabilirsin. " +
                        "Orkide ve Elmas kutuları nadir/efsanevi kart şansını artırır!");
                }
                break;
            }
        }

        // ==================== SEKME & STİL BAĞLANTILARI ====================
        private void SekmeSec(int index)
        {
            _aktifSekme = index;
            pnlKutular.Visible = (index == 0);
            pnlAlbum.Visible = (index == 1);
            pnlMagaza.Visible = (index == 2);

            btnTabKutular.Invalidate();
            btnTabAlbum.Invalidate();
            btnTabMagaza.Invalidate();

            if (index == 0) { pnlKutular.Invalidate(); pnlKutuUst.Invalidate(); pnlKutuSonuc.Invalidate(); }
            if (index == 1) { pnlAlbum.Invalidate(); pnlAlbumUst.Invalidate(); pnlAlbumIzgara.Invalidate(); }
            if (index == 2) { pnlMagaza.Invalidate(); }
        }

        private void StilVeOlaylariBagla()
        {
            CiftTamponAc(this);
            CiftTamponAc(pnlUst);
            CiftTamponAc(lblBaslik);
            CiftTamponAc(lblAltBaslik);
            CiftTamponAc(lblBakiyeRozet);
            CiftTamponAc(pnlGovde);
            CiftTamponAc(pnlSekmeler);
            CiftTamponAc(pnlKutular);
            CiftTamponAc(pnlKutuUst);
            CiftTamponAc(pnlKutuSonuc);
            CiftTamponAc(pnlAlbum);
            CiftTamponAc(pnlAlbumUst);
            CiftTamponAc(pnlAlbumIzgara);
            CiftTamponAc(pnlMagaza);

            pnlUst.Paint += PnlUst_Paint;
            lblBaslik.Paint += delegate (object s, PaintEventArgs e) { UstBarLabelCiz(e.Graphics, lblBaslik, true); };
            lblAltBaslik.Paint += delegate (object s, PaintEventArgs e) { UstBarLabelCiz(e.Graphics, lblAltBaslik, false); };
            lblBakiyeRozet.Paint += LblBakiyeRozet_Paint;

            UstCamButonStilVer(btnYenile);
            UstBeyazButonStilVer(btnKapat);
            btnYenile.Click += delegate { TumVerileriYenile(); };
            btnKapat.Click += delegate { this.Close(); };

            pnlGovde.Paint += PnlGovde_Paint;
            pnlSekmeler.Paint += delegate (object s, PaintEventArgs e) { BeyazKartKabiCiz(e.Graphics, pnlSekmeler.ClientRectangle, 16); };

            SekmeButonStilVer(btnTabKutular, 0);
            SekmeButonStilVer(btnTabAlbum, 1);
            SekmeButonStilVer(btnTabMagaza, 2);
            btnTabKutular.Click += delegate { SekmeSec(0); };
            btnTabAlbum.Click += delegate { SekmeSec(1); };
            btnTabMagaza.Click += delegate { SekmeSec(2); };

            // Sekme 1: Kutular
            pnlKutular.Paint += PnlKutular_Paint;
            pnlKutuUst.Paint += PnlKutuUst_Paint;
            pnlKutuSonuc.Paint += PnlKutuSonuc_Paint;

            KutuCtaButonStilVer(btnKutuGul, 0);
            KutuCtaButonStilVer(btnKutuOrkide, 1);
            KutuCtaButonStilVer(btnKutuElmas, 2);

            btnKutuGul.Click += delegate { KutuAcTiklandi("gul"); };
            btnKutuOrkide.Click += delegate { KutuAcTiklandi("orkide"); };
            btnKutuElmas.Click += delegate { KutuAcTiklandi("elmas"); };

            // Sekme 2: Albüm
            pnlAlbum.Paint += delegate (object s, PaintEventArgs e) { BeyazKartKabiCiz(e.Graphics, pnlAlbum.ClientRectangle, 18); };
            pnlAlbumUst.Paint += PnlAlbumUst_Paint;
            pnlAlbumIzgara.Paint += PnlAlbumIzgara_Paint;
            pnlAlbumIzgara.MouseMove += PnlAlbumIzgara_MouseMove;
            pnlAlbumIzgara.MouseLeave += delegate { if (_hoverKartIndex != -1) { _hoverKartIndex = -1; pnlAlbumIzgara.Invalidate(); } };
            pnlAlbumIzgara.MouseClick += PnlAlbumIzgara_MouseClick;

            FiltreButonStilVer(btnFiltreTumu, 0);
            FiltreButonStilVer(btnFiltreAcilan, 1);
            FiltreButonStilVer(btnFiltreKilitli, 2);
            btnFiltreTumu.Click += delegate { _albumFiltre = 0; AlbumFiltreUygula(); };
            btnFiltreAcilan.Click += delegate { _albumFiltre = 1; AlbumFiltreUygula(); };
            btnFiltreKilitli.Click += delegate { _albumFiltre = 2; AlbumFiltreUygula(); };

            // Sekme 3: Mağaza (Joker & Tema)
            pnlMagaza.Paint += PnlMagaza_Paint;
            JokerButonStilVer(btnJokerZaman, 0);
            JokerButonStilVer(btnJokerDikiz, 1);
            JokerButonStilVer(btnJokerKalkan, 2);

            btnJokerZaman.Click += delegate { JokerSatinAlTiklandi("zaman"); };
            btnJokerDikiz.Click += delegate { JokerSatinAlTiklandi("dikiz"); };
            btnJokerKalkan.Click += delegate { JokerSatinAlTiklandi("kalkan"); };

            for (int i = 0; i < _temaButonlari.Count; i++)
            {
                int capturedIdx = i;
                TemaButonStilVer(_temaButonlari[i], capturedIdx);
                _temaButonlari[i].Click += delegate { TemaTiklandi(capturedIdx); };
            }
        }

        // ==================== ÖZEL ÇİZİMLER ====================
        private void PnlUst_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            KaliteAyarla(g);
            Rectangle r = pnlUst.ClientRectangle;
            if (r.Width <= 1 || r.Height <= 1) return;

            GradyanDoldur(g, r, UstMor, UstOrkide, UstFusya, 0f);

            using (SolidBrush bokeh = new SolidBrush(Color.FromArgb(28, 255, 255, 255)))
            {
                g.FillEllipse(bokeh, -24, -26, 120, 120);
                g.FillEllipse(bokeh, r.Width / 2 - 48, -32, 114, 114);
                g.FillEllipse(bokeh, r.Width - 134, -22, 128, 128);
            }

            float p1 = 0.65f + 0.35f * (float)Math.Sin(_pariltiFaz);
            float p2 = 0.65f + 0.35f * (float)Math.Sin(_pariltiFaz + 2.1f);
            YildizCiz(g, 392, 20, 5.4f * p1, Color.FromArgb(235, SimBeyaz), true);
            YildizCiz(g, 496, 52, 4.4f * p2, Color.FromArgb(220, SimLila), false);
            YildizCiz(g, 536, 18, 4.6f * p1, Color.FromArgb(225, SimBuz), false);
            YildizCiz(g, r.Width - 18, 16, 4.8f * p2, Color.FromArgb(225, SimLila), false);

            using (LinearGradientBrush alt = UcRenkFirca(new Rectangle(0, r.Height - 3, r.Width, 3),
                Color.FromArgb(225, SimBeyaz), Color.FromArgb(245, SimLila), Color.FromArgb(215, SimBuz), 0f))
            {
                g.FillRectangle(alt, 0, r.Height - 3, r.Width, 3);
            }
        }

        private void UstBarLabelCiz(Graphics g, Label lbl, bool golgeVar)
        {
            Rectangle pr = new Rectangle(-lbl.Left, -lbl.Top, pnlUst.Width, pnlUst.Height);
            using (LinearGradientBrush bg = UcRenkFirca(pr, UstMor, UstOrkide, UstFusya, 0f))
            {
                g.FillRectangle(bg, lbl.ClientRectangle);
            }
            if (golgeVar)
            {
                TextRenderer.DrawText(g, lbl.Text, lbl.Font, new Rectangle(1, 2, lbl.Width, lbl.Height),
                    Color.FromArgb(72, 59, 7, 100),
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            }
            TextRenderer.DrawText(g, lbl.Text, lbl.Font, lbl.ClientRectangle, lbl.ForeColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
        }

        private void LblBakiyeRozet_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            KaliteAyarla(g);
            Rectangle pr = new Rectangle(-lblBakiyeRozet.Left, -lblBakiyeRozet.Top, pnlUst.Width, pnlUst.Height);
            using (LinearGradientBrush bg = UcRenkFirca(pr, UstMor, UstOrkide, UstFusya, 0f))
            {
                g.FillRectangle(bg, lblBakiyeRozet.ClientRectangle);
            }

            Rectangle hap = new Rectangle(0, 0, lblBakiyeRozet.Width - 1, lblBakiyeRozet.Height - 1);
            using (GraphicsPath gp = YuvarlakYol(hap, 17))
            using (SolidBrush sb = new SolidBrush(Color.FromArgb(58, 255, 255, 255)))
            using (Pen p = new Pen(Color.FromArgb(182, 255, 255, 255), 1.2f))
            {
                g.FillPath(sb, gp);
                g.DrawPath(p, gp);
            }

            YildizCiz(g, 16, hap.Height / 2f, 5f, AltinSim, true);
            TextRenderer.DrawText(g, lblBakiyeRozet.Text, lblBakiyeRozet.Font,
                new Rectangle(24, 0, hap.Width - 30, hap.Height), Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }

        private void PnlGovde_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            KaliteAyarla(g);
            Rectangle r = pnlGovde.ClientRectangle;
            if (r.Width <= 1 || r.Height <= 1) return;

            GradyanDoldur(g, r, ZeminPembe, ZeminOrta, ZeminLila, 28f);
            KartGolgesiCiz(g, pnlSekmeler, 16);
            KartGolgesiCiz(g, pnlKutular, 18);
        }

        private void BeyazKartKabiCiz(Graphics g, Rectangle r, int yaricap)
        {
            KaliteAyarla(g);
            if (r.Width <= 1 || r.Height <= 1) return;
            using (SolidBrush dis = new SolidBrush(ZeminOrta)) g.FillRectangle(dis, r);

            Rectangle kr = new Rectangle(0, 0, r.Width - 1, r.Height - 1);
            using (GraphicsPath gp = YuvarlakYol(kr, yaricap))
            {
                using (SolidBrush zb = new SolidBrush(InciBeyaz)) g.FillPath(zb, gp);
                g.SetClip(gp);
                using (LinearGradientBrush ust = UcRenkFirca(new Rectangle(0, 0, r.Width, 5), UstMor, CtaOrkide, CtaPembe, 0f))
                {
                    g.FillRectangle(ust, 0, 0, r.Width, 5);
                }
                g.ResetClip();
                using (Pen p = new Pen(KenarOrkide, 1.3f)) g.DrawPath(p, gp);
            }
        }

        // --- SEKME 1: ŞANS KUTULARI ---
        private void PnlKutuUst_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            KaliteAyarla(g);
            Rectangle r = pnlKutuUst.ClientRectangle;
            using (SolidBrush dis = new SolidBrush(InciBeyaz)) g.FillRectangle(dis, r);

            Rectangle kr = new Rectangle(0, 0, r.Width - 1, r.Height - 1);
            using (GraphicsPath gp = YuvarlakYol(kr, 14))
            {
                using (LinearGradientBrush gb = UcRenkFirca(kr,
                    Color.FromArgb(255, 236, 248), Color.FromArgb(247, 228, 255), Color.FromArgb(255, 236, 248), 0f))
                {
                    g.FillPath(gb, gp);
                }
                using (Pen p = new Pen(KenarOrkide, 1.2f)) g.DrawPath(p, gp);
            }

            OzetMiniKutuCiz(g, 18, 10, 218, 36, "HARCANABİLİR BAKİYE", $"{_envanter.Bakiye} Puan", UstFusya);
            OzetMiniKutuCiz(g, 256, 10, 218, 36, "TOPLAM KAZANILAN", $"{_envanter.ToplamKazanilan} Puan", UstOrkide);
            OzetMiniKutuCiz(g, 494, 10, 218, 36, "TEKRAR BONUS İADE", $"+{_envanter.BonusIade} Puan", CtaPembe);
            OzetMiniKutuCiz(g, 732, 10, 218, 36, "TOPLAM HARCANAN", $"{_envanter.Harcanan} Puan", UstMor);
        }

        private static void OzetMiniKutuCiz(Graphics g, int x, int y, int w, int h, string baslik, string deger, Color vurgu)
        {
            Rectangle mr = new Rectangle(x, y, w, h);
            using (GraphicsPath mp = YuvarlakYol(mr, 10))
            using (SolidBrush sb = new SolidBrush(Color.White))
            using (Pen p = new Pen(Color.FromArgb(236, 206, 246), 1.1f))
            {
                g.FillPath(sb, mp);
                g.DrawPath(p, mp);
            }
            using (Font fb = new Font("Segoe UI", 6.8F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, baslik, fb, new Rectangle(x + 8, y + 3, w - 16, 12), YaziSoluk,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
            using (Font fd = new Font("Segoe UI", 10F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, deger, fd, new Rectangle(x + 8, y + 15, w - 16, 19), vurgu,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
        }

        private void PnlKutular_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            BeyazKartKabiCiz(g, pnlKutular.ClientRectangle, 18);

            int cardW = 312;
            int cardH = 256;
            int gap = 16;
            int y = 82;

            for (int i = 0; i < _kutular.Count; i++)
            {
                KutuGorunum k = _kutular[i];
                int x = 16 + i * (cardW + gap);
                Rectangle kr = new Rectangle(x, y, cardW - 1, cardH - 1);

                using (GraphicsPath gp = YuvarlakYol(kr, 18))
                {
                    using (SolidBrush sb = new SolidBrush(k.KartZemin)) g.FillPath(sb, gp);
                    g.SetClip(gp);
                    using (LinearGradientBrush ust = new LinearGradientBrush(
                        new Rectangle(kr.X, kr.Y, kr.Width, 6), k.Renk1, k.Renk2, LinearGradientMode.Horizontal))
                    {
                        g.FillRectangle(ust, kr.X, kr.Y, kr.Width, 6);
                    }
                    g.ResetClip();
                    using (Pen pen = new Pen(i == 2 ? AltinSim : KenarOrkide, i == 2 ? 1.8f : 1.3f))
                    {
                        g.DrawPath(pen, gp);
                    }
                }

                // Etiket rozeti
                Rectangle pill = new Rectangle(kr.Right - 96, kr.Y + 14, 82, 20);
                using (GraphicsPath pp = YuvarlakYol(pill, 10))
                using (LinearGradientBrush pb = new LinearGradientBrush(pill, k.Renk1, k.Renk2, LinearGradientMode.Horizontal))
                {
                    g.FillPath(pb, pp);
                }
                using (Font fp = new Font("Segoe UI", 6.8F, FontStyle.Bold))
                {
                    TextRenderer.DrawText(g, k.Etiket, fp, pill, Color.White,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                }

                // Hediye kutusu illüstrasyonu
                float cx = kr.X + kr.Width / 2f;
                float cy = kr.Y + 72f;
                float bob = (float)Math.Sin(_pariltiFaz + i * 1.4f) * 2.5f;
                HediyeKutusuCiz(g, cx, cy + bob, 60f, k.Renk1, k.Renk2, i == 2 ? AltinSim : SimBeyaz);

                using (Font fb = new Font("Segoe UI", 12.2F, FontStyle.Bold))
                {
                    TextRenderer.DrawText(g, k.Ad, fb, new Rectangle(kr.X + 14, kr.Y + 114, kr.Width - 28, 26), YaziMurdum,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                }

                using (Font fa = new Font("Segoe UI", 8.2F, FontStyle.Regular))
                {
                    TextRenderer.DrawText(g, k.Aciklama, fa, new Rectangle(kr.X + 20, kr.Y + 140, kr.Width - 40, 34), YaziSoluk,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl);
                }

                Rectangle oranPill = new Rectangle(kr.X + 36, kr.Y + 174, kr.Width - 72, 20);
                using (GraphicsPath op = YuvarlakYol(oranPill, 9))
                using (SolidBrush ob = new SolidBrush(Color.FromArgb(200, 255, 255, 255)))
                using (Pen opPen = new Pen(Color.FromArgb(140, k.Renk1), 1f))
                {
                    g.FillPath(ob, op);
                    g.DrawPath(opPen, op);
                }
                using (Font fo = new Font("Segoe UI", 7.4F, FontStyle.Bold))
                {
                    TextRenderer.DrawText(g, k.OranBilgisi, fo, oranPill, UstMor,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                }
            }
        }

        private void PnlKutuSonuc_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            KaliteAyarla(g);
            Rectangle r = pnlKutuSonuc.ClientRectangle;
            using (SolidBrush dis = new SolidBrush(InciBeyaz)) g.FillRectangle(dis, r);

            Rectangle kr = new Rectangle(0, 0, r.Width - 1, r.Height - 1);
            using (GraphicsPath gp = YuvarlakYol(kr, 18))
            {
                using (LinearGradientBrush bg = UcRenkFirca(kr,
                    Color.FromArgb(255, 236, 249), Color.FromArgb(245, 226, 255), Color.FromArgb(255, 236, 248), 10f))
                {
                    g.FillPath(bg, gp);
                }
                using (Pen pen = new Pen(_kutuAnimAktif ? CtaPembe : KenarOrkide, _kutuAnimAktif ? 2f : 1.3f))
                {
                    g.DrawPath(pen, gp);
                }
            }

            if (_kutuAnimAktif)
            {
                float progress = (float)_kutuAnimAdim / KutuAnimToplamAdim;
                float cx = r.Width / 2f;
                float cy = r.Height / 2f - 8f;
                float shake = (float)Math.Sin(_kutuAnimAdim * 1.9f) * 8f;
                Color c1 = CtaPembe;
                Color c2 = CtaOrkide;
                foreach (KutuGorunum kg in _kutular)
                {
                    if (string.Equals(kg.Kod, _acilanKutuKodu, StringComparison.OrdinalIgnoreCase))
                    {
                        c1 = kg.Renk1;
                        c2 = kg.Renk2;
                        break;
                    }
                }

                for (int s = 0; s < 10; s++)
                {
                    double aci = (Math.PI * 2.0 * s / 10.0) + progress * 4.5;
                    float dist = 36f + progress * 110f;
                    float sx = cx + (float)Math.Cos(aci) * dist;
                    float sy = cy + (float)Math.Sin(aci) * (dist * 0.48f);
                    YildizCiz(g, sx, sy, 4f + (s % 3) * 1.8f, s % 2 == 0 ? AltinSim : CtaPembe, true);
                }

                HediyeKutusuCiz(g, cx + shake, cy, 68f + progress * 10f, c1, c2, AltinSim);
                using (Font ft = new Font("Segoe UI", 11.5F, FontStyle.Bold))
                {
                    TextRenderer.DrawText(g, "Sürpriz kart açılıyor... ✨", ft, new Rectangle(20, r.Height - 40, r.Width - 40, 28),
                        UstMor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                }
                return;
            }

            if (_sonSonuc == null || _sonSonuc.Kart == null)
            {
                float p1 = 0.65f + 0.35f * (float)Math.Sin(_pariltiFaz);
                YildizCiz(g, r.Width / 2f - 170, r.Height / 2f - 12, 6f * p1, CtaPembe, true);
                YildizCiz(g, r.Width / 2f + 170, r.Height / 2f - 12, 6f * p1, CtaOrkide, true);
                using (Font fb = new Font("Segoe UI", 12.5F, FontStyle.Bold))
                {
                    TextRenderer.DrawText(g, "Yukarıdan bir Şans Kutusu seç ve koleksiyonunu büyüt!", fb,
                        new Rectangle(20, 44, r.Width - 40, 36), UstMor,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                }
                using (Font fa = new Font("Segoe UI", 9.2F, FontStyle.Regular))
                {
                    TextRenderer.DrawText(g, "Aynı kart tekrar çıkarsa otomatik olarak bonus puan iadesi bakiyene eklenir.", fa,
                        new Rectangle(20, 86, r.Width - 40, 28), YaziSoluk,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                }
                return;
            }

            // Çıkan Kart Vitrini
            Veritabani.KoleksiyonKartiTanimi kart = _sonSonuc.Kart;
            Color r1, r2;
            KartNadirlikRenkleri(kart.Nadirlik, out r1, out r2);

            // Sol vitrin kartı
            Rectangle mini = new Rectangle(32, 20, 210, 132);
            using (GraphicsPath mp = YuvarlakYol(mini, 15))
            {
                using (LinearGradientBrush mb = new LinearGradientBrush(mini, r1, r2, LinearGradientMode.ForwardDiagonal))
                {
                    g.FillPath(mb, mp);
                }
                using (Pen mpen = new Pen(Color.White, 2f)) g.DrawPath(mpen, mp);
            }
            YildizCiz(g, mini.X + 26, mini.Y + 26, 6f, AltinSim, true);
            YildizCiz(g, mini.Right - 24, mini.Bottom - 24, 5.5f, SimBeyaz, false);

            using (Font fk = new Font("Malgun Gothic", 20F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, kart.Korece, fk, new Rectangle(mini.X + 8, mini.Y + 24, mini.Width - 16, 48),
                    Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
            using (Font fa = new Font("Segoe UI", 10.5F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, kart.Ad, fa, new Rectangle(mini.X + 8, mini.Y + 76, mini.Width - 16, 26),
                    Color.FromArgb(255, 245, 252), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            }
            using (Font fn = new Font("Segoe UI", 7.8F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, kart.Nadirlik.ToUpper(new CultureInfo("tr-TR")), fn,
                    new Rectangle(mini.X + 8, mini.Bottom - 28, mini.Width - 16, 20),
                    AltinSim, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }

            // Sağ açıklama bölümü
            Rectangle durumPill = new Rectangle(270, 26, _sonSonuc.YeniMi ? 136 : 206, 26);
            using (GraphicsPath dp = YuvarlakYol(durumPill, 13))
            using (SolidBrush db = new SolidBrush(_sonSonuc.YeniMi ? CtaPembe : UstOrkide))
            {
                g.FillPath(db, dp);
            }
            using (Font fd = new Font("Segoe UI", 8.4F, FontStyle.Bold))
            {
                string durumYazi = _sonSonuc.YeniMi
                    ? "★ YENİ KART AÇILDI!"
                    : $"TEKRAR KART (+{_sonSonuc.IadePuan} Puan İade)";
                TextRenderer.DrawText(g, durumYazi, fd, durumPill, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }

            using (Font fb = new Font("Segoe UI", 15F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, $"{kart.Korece} — {kart.Ad}", fb, new Rectangle(270, 58, 660, 32), YaziMurdum,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            }
            using (Font fac = new Font("Segoe UI", 9.4F, FontStyle.Regular))
            {
                TextRenderer.DrawText(g, kart.Aciklama, fac, new Rectangle(270, 92, 660, 38), YaziSoluk,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl);
            }
            using (Font fi = new Font("Segoe UI", 8.8F, FontStyle.Bold))
            {
                string alt = $"Nadirlik: {kart.Nadirlik}  •  Koleksiyondaki Adet: x{_sonSonuc.ToplamAdet}  •  Kalan Bakiye: {_sonSonuc.KalanBakiye} Puan";
                TextRenderer.DrawText(g, alt, fi, new Rectangle(270, 132, 660, 22), UstMor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
        }

        // --- SEKME 2: KOLEKSİYON ALBÜMÜ ---
        private void PnlAlbumUst_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            KaliteAyarla(g);
            Rectangle r = pnlAlbumUst.ClientRectangle;
            using (SolidBrush dis = new SolidBrush(InciBeyaz)) g.FillRectangle(dis, r);

            Rectangle kr = new Rectangle(0, 0, r.Width - 1, r.Height - 1);
            using (GraphicsPath gp = YuvarlakYol(kr, 14))
            {
                using (LinearGradientBrush gb = UcRenkFirca(kr,
                    Color.FromArgb(255, 236, 248), Color.FromArgb(247, 228, 255), Color.FromArgb(255, 236, 248), 0f))
                {
                    g.FillPath(gb, gp);
                }
                using (Pen p = new Pen(KenarOrkide, 1.2f)) g.DrawPath(p, gp);
            }

            int toplam = _tumKartlar.Count > 0 ? _tumKartlar.Count : 16;
            using (Font fb = new Font("Segoe UI", 11.4F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, $"Kore Kültürü Albümü: {_acilanKartSayisi} / {toplam} Benzersiz Kart",
                    fb, new Rectangle(20, 10, 560, 22), YaziMurdum,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }

            using (Font fs = new Font("Segoe UI", 9F, FontStyle.Bold))
            {
                string sag = $"Toplam Kart Adedi: {_toplamKartAdet}  •  Bonus İade: +{_envanter.BonusIade} Puan";
                TextRenderer.DrawText(g, sag, fs, new Rectangle(580, 11, 366, 20), UstOrkide,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }

            Rectangle bar = new Rectangle(20, 38, r.Width - 40, 14);
            using (GraphicsPath bp = YuvarlakYol(bar, 7))
            using (SolidBrush bbg = new SolidBrush(Color.FromArgb(236, 206, 246)))
            {
                g.FillPath(bbg, bp);
            }
            float oran = toplam > 0 ? Math.Min(1f, (float)_acilanKartSayisi / toplam) : 0f;
            if (oran > 0f)
            {
                int fw = Math.Max(14, (int)(bar.Width * oran));
                Rectangle dolu = new Rectangle(bar.X, bar.Y, fw, bar.Height);
                using (GraphicsPath dp = YuvarlakYol(dolu, 7))
                using (LinearGradientBrush gb = UcRenkFirca(dolu, CtaPembe, CtaOrkide, UstMor, 0f))
                {
                    g.FillPath(gb, dp);
                }
            }
        }

        private Rectangle AlbumKartAlani(int i)
        {
            int cols = 4;
            int gapX = 12;
            int gapY = 10;
            int w = (pnlAlbumIzgara.Width - gapX * (cols - 1)) / cols;
            int h = (pnlAlbumIzgara.Height - gapY * 3) / 4;
            int col = i % cols;
            int row = i / cols;
            return new Rectangle(col * (w + gapX), row * (h + gapY), w, h);
        }

        private void PnlAlbumIzgara_MouseMove(object sender, MouseEventArgs e)
        {
            int yeniHover = -1;
            for (int i = 0; i < _filtreliKartlar.Count; i++)
            {
                if (AlbumKartAlani(i).Contains(e.Location))
                {
                    yeniHover = i;
                    break;
                }
            }
            if (yeniHover != _hoverKartIndex)
            {
                _hoverKartIndex = yeniHover;
                pnlAlbumIzgara.Invalidate();
            }
        }

        private void PnlAlbumIzgara_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            KaliteAyarla(g);
            using (SolidBrush dis = new SolidBrush(InciBeyaz)) g.FillRectangle(dis, pnlAlbumIzgara.ClientRectangle);

            if (_filtreliKartlar.Count == 0)
            {
                using (Font fe = new Font("Segoe UI", 10.5F, FontStyle.Bold))
                {
                    TextRenderer.DrawText(g, "Bu filtreye uyan kart bulunmuyor.", fe, pnlAlbumIzgara.ClientRectangle,
                        YaziSoluk, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
                return;
            }

            for (int i = 0; i < _filtreliKartlar.Count; i++)
            {
                Veritabani.KoleksiyonKartiTanimi k = _filtreliKartlar[i];
                int adet;
                bool acik = _sahipOlunanKartlar.TryGetValue(k.Kod, out adet) && adet > 0;
                bool hover = (_hoverKartIndex == i);

                Rectangle r = AlbumKartAlani(i);
                Rectangle kr = new Rectangle(r.X, r.Y, r.Width - 1, r.Height - 1);
                Color r1, r2;
                KartNadirlikRenkleri(k.Nadirlik, out r1, out r2);

                using (GraphicsPath gp = YuvarlakYol(kr, 13))
                {
                    if (acik)
                    {
                        using (LinearGradientBrush bg = UcRenkFirca(kr,
                            Color.FromArgb(255, 240, 250), Color.FromArgb(248, 234, 255), Color.White, 90f))
                        {
                            g.FillPath(bg, gp);
                        }
                    }
                    else
                    {
                        using (SolidBrush sb = new SolidBrush(hover ? Color.FromArgb(248, 242, 252) : Color.FromArgb(243, 238, 248)))
                        {
                            g.FillPath(sb, gp);
                        }
                    }

                    g.SetClip(gp);
                    using (LinearGradientBrush ust = new LinearGradientBrush(
                        new Rectangle(kr.X, kr.Y, kr.Width, 5),
                        acik ? r1 : Color.FromArgb(212, 198, 224),
                        acik ? r2 : Color.FromArgb(196, 182, 210),
                        LinearGradientMode.Horizontal))
                    {
                        g.FillRectangle(ust, kr.X, kr.Y, kr.Width, 5);
                    }
                    g.ResetClip();

                    using (Pen pen = new Pen(acik ? (hover ? UstFusya : r1) : Color.FromArgb(218, 200, 230),
                        hover ? 2f : 1.2f))
                    {
                        g.DrawPath(pen, gp);
                    }
                }

                // Nadirlik etiketi (sol üst)
                Rectangle pill = new Rectangle(kr.X + 8, kr.Y + 10, 62, 16);
                using (GraphicsPath pp = YuvarlakYol(pill, 8))
                using (SolidBrush pb = new SolidBrush(acik ? r1 : Color.FromArgb(204, 188, 216)))
                {
                    g.FillPath(pb, pp);
                }
                using (Font fp = new Font("Segoe UI", 6.2F, FontStyle.Bold))
                {
                    TextRenderer.DrawText(g, k.Nadirlik.ToUpper(new CultureInfo("tr-TR")), fp, pill,
                        Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                }

                if (acik)
                {
                    // Adet etiketi (sağ üst)
                    Rectangle adetPill = new Rectangle(kr.Right - 42, kr.Y + 10, 34, 16);
                    using (GraphicsPath ap = YuvarlakYol(adetPill, 8))
                    using (SolidBrush ab = new SolidBrush(UstMor))
                    {
                        g.FillPath(ab, ap);
                    }
                    using (Font fa = new Font("Segoe UI", 6.8F, FontStyle.Bold))
                    {
                        TextRenderer.DrawText(g, $"x{adet}", fa, adetPill, Color.White,
                            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                    }

                    float pulse = 0.65f + 0.35f * (float)Math.Sin(_pariltiFaz + i * 0.7f);
                    if (k.Nadirlik.ToLower(new CultureInfo("tr-TR")).Contains("efsan"))
                    {
                        YildizCiz(g, kr.Right - 52, kr.Y + 18, 4.8f * pulse, AltinSim, true);
                    }

                    using (Font fk = new Font("Malgun Gothic", 14.5F, FontStyle.Bold))
                    {
                        TextRenderer.DrawText(g, k.Korece, fk, new Rectangle(kr.X + 8, kr.Y + 29, kr.Width - 16, 30),
                            UstMor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
                    }
                    using (Font fad = new Font("Segoe UI", 8.6F, FontStyle.Bold))
                    {
                        TextRenderer.DrawText(g, k.Ad, fad, new Rectangle(kr.X + 8, kr.Y + 59, kr.Width - 16, 18),
                            YaziMurdum, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
                    }
                    using (Font fbon = new Font("Segoe UI", 6.8F, FontStyle.Regular))
                    {
                        TextRenderer.DrawText(g, $"Tekrar iadesi: +{k.IadePuan}p", fbon, new Rectangle(kr.X + 8, kr.Bottom - 16, kr.Width - 16, 14),
                            YaziSoluk, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                    }
                }
                else
                {
                    using (Font fq = new Font("Segoe UI", 22F, FontStyle.Bold))
                    {
                        TextRenderer.DrawText(g, "?", fq, new Rectangle(kr.X, kr.Y + 22, kr.Width, 38),
                            Color.FromArgb(182, 158, 200), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                    }
                    using (Font fl = new Font("Segoe UI", 8F, FontStyle.Bold))
                    {
                        TextRenderer.DrawText(g, "Kilitli Kart", fl, new Rectangle(kr.X + 8, kr.Bottom - 24, kr.Width - 16, 18),
                            Color.FromArgb(150, 122, 168), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                    }
                }
            }
        }

        // --- SEKME 3: JOKERLER & TEMALAR ---
        private void PnlMagaza_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            BeyazKartKabiCiz(g, pnlMagaza.ClientRectangle, 18);

            // Bölüm 1 Başlığı: Jokerler
            YildizCiz(g, 24, 26, 5.2f, CtaPembe, true);
            using (Font fb = new Font("Segoe UI", 11.4F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, "Oyun İçi Jokerler", fb, new Rectangle(34, 13, 300, 26), YaziMurdum,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }

            int[] stoklar = { _envanter.JokerZaman, _envanter.JokerDikiz, _envanter.JokerKalkan };
            for (int i = 0; i < _jokerler.Count; i++)
            {
                JokerGorunum j = _jokerler[i];
                int x = 16 + i * (312 + 16);
                Rectangle kr = new Rectangle(x, 44, 311, 163);

                using (GraphicsPath gp = YuvarlakYol(kr, 15))
                {
                    using (SolidBrush sb = new SolidBrush(Color.FromArgb(255, 248, 253))) g.FillPath(sb, gp);
                    g.SetClip(gp);
                    using (LinearGradientBrush ust = new LinearGradientBrush(
                        new Rectangle(kr.X, kr.Y, kr.Width, 5), j.Renk1, j.Renk2, LinearGradientMode.Horizontal))
                    {
                        g.FillRectangle(ust, kr.X, kr.Y, kr.Width, 5);
                    }
                    g.ResetClip();
                    using (Pen pen = new Pen(KenarOrkide, 1.2f)) g.DrawPath(pen, gp);
                }

                // İkon dairesi
                RectangleF ikon = new RectangleF(kr.X + 16, kr.Y + 18, 42, 42);
                using (LinearGradientBrush ib = new LinearGradientBrush(ikon, j.Renk1, j.Renk2, LinearGradientMode.ForwardDiagonal))
                {
                    g.FillEllipse(ib, ikon);
                }
                JokerSembolCiz(g, j.Sembol, ikon.X + ikon.Width / 2f, ikon.Y + ikon.Height / 2f, Color.White);

                // Stok rozeti
                Rectangle stokPill = new Rectangle(kr.Right - 84, kr.Y + 18, 68, 20);
                using (GraphicsPath sp = YuvarlakYol(stokPill, 10))
                using (SolidBrush sb = new SolidBrush(Color.FromArgb(243, 214, 255)))
                {
                    g.FillPath(sb, sp);
                }
                using (Font fst = new Font("Segoe UI", 7.4F, FontStyle.Bold))
                {
                    TextRenderer.DrawText(g, $"Stok: {stoklar[i]}", fst, stokPill, UstMor,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                }

                using (Font fj = new Font("Segoe UI", 10.6F, FontStyle.Bold))
                {
                    TextRenderer.DrawText(g, j.Ad, fj, new Rectangle(kr.X + 68, kr.Y + 18, 152, 24), YaziMurdum,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                }
                using (Font ff = new Font("Segoe UI", 8.2F, FontStyle.Bold))
                {
                    TextRenderer.DrawText(g, $"{j.Fiyat} Puan", ff, new Rectangle(kr.X + 68, kr.Y + 40, 120, 18), UstFusya,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                }
                using (Font fa = new Font("Segoe UI", 8F, FontStyle.Regular))
                {
                    TextRenderer.DrawText(g, j.Aciklama, fa, new Rectangle(kr.X + 16, kr.Y + 66, kr.Width - 32, 42), YaziSoluk,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl);
                }
            }

            // Bölüm 2 Başlığı: Kart Arkası Temaları
            YildizCiz(g, 24, 236, 5.2f, UstOrkide, true);
            using (Font fb = new Font("Segoe UI", 11.4F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, "Kart Arkası Temaları (Kalıcı Koleksiyon)", fb, new Rectangle(34, 223, 440, 26), YaziMurdum,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }

            string seciliTema = string.IsNullOrWhiteSpace(_envanter.SeciliTema) ? "orkide" : _envanter.SeciliTema;
            int gap = 14;
            int tw = 231;

            for (int i = 0; i < Math.Min(_tumTemalar.Count, 4); i++)
            {
                Veritabani.TemaTanimi t = _tumTemalar[i];
                bool acik = t.Fiyat == 0 || _acilanTemalar.Contains(t.Kod);
                bool secili = string.Equals(seciliTema, t.Kod, StringComparison.OrdinalIgnoreCase);

                int x = 16 + i * (tw + gap);
                Rectangle kr = new Rectangle(x, 256, tw - 1, 263);

                using (GraphicsPath gp = YuvarlakYol(kr, 15))
                {
                    using (SolidBrush sb = new SolidBrush(secili ? Color.FromArgb(255, 236, 250) : Color.FromArgb(255, 250, 254)))
                    {
                        g.FillPath(sb, gp);
                    }
                    using (Pen pen = new Pen(secili ? UstFusya : KenarOrkide, secili ? 2f : 1.2f))
                    {
                        g.DrawPath(pen, gp);
                    }
                }

                // Canlı mini kart arkası önizlemesi
                Rectangle preview = new Rectangle(kr.X + 40, kr.Y + 18, kr.Width - 80, 108);
                using (GraphicsPath pp = YuvarlakYol(preview, 12))
                {
                    using (LinearGradientBrush pb = UcRenkFirca(preview, t.Renk1, t.Renk2, t.Renk3, 45f))
                    {
                        g.FillPath(pb, pp);
                    }
                    using (Pen ppen = new Pen(t.KenarRenk, 2f)) g.DrawPath(ppen, pp);
                }
                Rectangle icCer = Rectangle.Inflate(preview, -7, -7);
                using (GraphicsPath icp = YuvarlakYol(icCer, 8))
                using (Pen icPen = new Pen(Color.FromArgb(140, 255, 255, 255), 1.1f))
                {
                    g.DrawPath(icPen, icp);
                }
                YildizCiz(g, preview.X + preview.Width / 2f, preview.Y + preview.Height / 2f, 12f, Color.FromArgb(235, 255, 255, 255), true);
                YildizCiz(g, preview.X + 18, preview.Y + 18, 4f, AltinSim, false);
                YildizCiz(g, preview.Right - 18, preview.Bottom - 18, 4f, SimBeyaz, false);

                // Durum rozeti
                if (secili || acik)
                {
                    Rectangle st = new Rectangle(kr.Right - 64, kr.Y + 10, 54, 17);
                    using (GraphicsPath stp = YuvarlakYol(st, 8))
                    using (SolidBrush stb = new SolidBrush(secili ? CtaPembe : UstOrkide))
                    {
                        g.FillPath(stb, stp);
                    }
                    using (Font fs = new Font("Segoe UI", 6.2F, FontStyle.Bold))
                    {
                        TextRenderer.DrawText(g, secili ? "SEÇİLİ" : "AÇIK", fs, st, Color.White,
                            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                    }
                }

                using (Font fad = new Font("Segoe UI", 10F, FontStyle.Bold))
                {
                    TextRenderer.DrawText(g, t.Ad, fad, new Rectangle(kr.X + 10, kr.Y + 134, kr.Width - 20, 24), YaziMurdum,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
                }
                using (Font fac = new Font("Segoe UI", 7.6F, FontStyle.Regular))
                {
                    TextRenderer.DrawText(g, t.Aciklama, fac, new Rectangle(kr.X + 12, kr.Y + 158, kr.Width - 24, 34), YaziSoluk,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl);
                }
                using (Font ff = new Font("Segoe UI", 8.2F, FontStyle.Bold))
                {
                    string fiyatMetin = t.Fiyat == 0 ? "Ücretsiz" : $"{t.Fiyat} Puan";
                    TextRenderer.DrawText(g, fiyatMetin, ff, new Rectangle(kr.X + 10, kr.Y + 193, kr.Width - 20, 18),
                        acik ? UstOrkide : UstFusya,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                }
            }
        }

        // ==================== BUTON STİLLERİ ====================
        private void SekmeButonStilVer(Button btn, int sekmeIndex)
        {
            CiftTamponAc(btn);
            bool hover = false;
            btn.MouseEnter += delegate { hover = true; btn.Invalidate(); };
            btn.MouseLeave += delegate { hover = false; btn.Invalidate(); };

            btn.Paint += delegate (object s, PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                KaliteAyarla(g);
                Rectangle cr = btn.ClientRectangle;
                using (SolidBrush dis = new SolidBrush(InciBeyaz)) g.FillRectangle(dis, cr);

                bool aktif = (_aktifSekme == sekmeIndex);
                Rectangle br = new Rectangle(0, 0, cr.Width - 1, cr.Height - 1);
                using (GraphicsPath gp = YuvarlakYol(br, 12))
                {
                    if (aktif)
                    {
                        using (LinearGradientBrush gb = UcRenkFirca(br, CtaPembe, CtaOrkide, CtaMor, 0f))
                        {
                            g.FillPath(gb, gp);
                        }
                        using (Pen p = new Pen(Color.White, 1.3f)) g.DrawPath(p, gp);
                        YildizCiz(g, 18, br.Height / 2f, 4.8f, SimBeyaz, true);
                    }
                    else
                    {
                        using (SolidBrush sb = new SolidBrush(hover ? Color.FromArgb(255, 232, 248) : Color.FromArgb(255, 246, 253)))
                        {
                            g.FillPath(sb, gp);
                        }
                        using (Pen p = new Pen(hover ? CtaOrkide : Color.FromArgb(236, 200, 248), 1.2f))
                        {
                            g.DrawPath(p, gp);
                        }
                    }
                }

                TextRenderer.DrawText(g, btn.Text, btn.Font,
                    new Rectangle(aktif ? 22 : 6, 0, br.Width - (aktif ? 28 : 12), br.Height),
                    aktif ? Color.White : YaziMurdum,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            };
        }

        private void KutuCtaButonStilVer(Button btn, int kutuIdx)
        {
            CiftTamponAc(btn);
            bool hover = false;
            bool basili = false;
            btn.MouseEnter += delegate { hover = true; btn.Invalidate(); };
            btn.MouseLeave += delegate { hover = false; basili = false; btn.Invalidate(); };
            btn.MouseDown += delegate { basili = true; btn.Invalidate(); };
            btn.MouseUp += delegate { basili = false; btn.Invalidate(); };

            btn.Paint += delegate (object s, PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                KaliteAyarla(g);
                Rectangle cr = btn.ClientRectangle;
                Color disRenk = kutuIdx < _kutular.Count ? _kutular[kutuIdx].KartZemin : InciBeyaz;
                using (SolidBrush dis = new SolidBrush(disRenk)) g.FillRectangle(dis, cr);

                Color c1 = kutuIdx < _kutular.Count ? _kutular[kutuIdx].Renk1 : CtaPembe;
                Color c2 = kutuIdx < _kutular.Count ? _kutular[kutuIdx].Renk2 : CtaMor;

                Rectangle br = new Rectangle(0, basili ? 1 : 0, cr.Width - 1, cr.Height - 2);
                using (GraphicsPath gp = YuvarlakYol(br, 12))
                {
                    if (!btn.Enabled)
                    {
                        using (SolidBrush sb = new SolidBrush(Color.FromArgb(216, 198, 226))) g.FillPath(sb, gp);
                    }
                    else
                    {
                        using (LinearGradientBrush gb = new LinearGradientBrush(br,
                            hover ? ControlPaint.Light(c1, 0.12f) : c1,
                            hover ? ControlPaint.Light(c2, 0.08f) : c2,
                            LinearGradientMode.Horizontal))
                        {
                            g.FillPath(gb, gp);
                        }
                        using (Pen p = new Pen(hover ? Color.White : Color.FromArgb(230, 255, 255, 255), 1.3f))
                        {
                            g.DrawPath(p, gp);
                        }
                    }
                }

                TextRenderer.DrawText(g, btn.Text, btn.Font, br, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            };
        }

        private void FiltreButonStilVer(Button btn, int filtreIdx)
        {
            CiftTamponAc(btn);
            bool hover = false;
            btn.MouseEnter += delegate { hover = true; btn.Invalidate(); };
            btn.MouseLeave += delegate { hover = false; btn.Invalidate(); };

            btn.Paint += delegate (object s, PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                KaliteAyarla(g);
                Rectangle cr = btn.ClientRectangle;
                using (SolidBrush dis = new SolidBrush(InciBeyaz)) g.FillRectangle(dis, cr);

                bool aktif = (_albumFiltre == filtreIdx);
                Rectangle br = new Rectangle(0, 0, cr.Width - 1, cr.Height - 1);
                using (GraphicsPath gp = YuvarlakYol(br, 10))
                {
                    if (aktif)
                    {
                        using (LinearGradientBrush gb = UcRenkFirca(br, CtaPembe, CtaOrkide, UstMor, 0f)) g.FillPath(gb, gp);
                    }
                    else
                    {
                        using (SolidBrush sb = new SolidBrush(hover ? Color.FromArgb(255, 232, 248) : Color.FromArgb(255, 246, 253))) g.FillPath(sb, gp);
                        using (Pen p = new Pen(hover ? CtaOrkide : KenarOrkide, 1.1f)) g.DrawPath(p, gp);
                    }
                }

                TextRenderer.DrawText(g, btn.Text, btn.Font, br, aktif ? Color.White : YaziMurdum,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            };
        }

        private void JokerButonStilVer(Button btn, int jokerIdx)
        {
            CiftTamponAc(btn);
            bool hover = false;
            btn.MouseEnter += delegate { hover = true; btn.Invalidate(); };
            btn.MouseLeave += delegate { hover = false; btn.Invalidate(); };

            btn.Paint += delegate (object s, PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                KaliteAyarla(g);
                Rectangle cr = btn.ClientRectangle;
                using (SolidBrush dis = new SolidBrush(Color.FromArgb(255, 248, 253))) g.FillRectangle(dis, cr);

                Color c1 = jokerIdx < _jokerler.Count ? _jokerler[jokerIdx].Renk1 : CtaPembe;
                Color c2 = jokerIdx < _jokerler.Count ? _jokerler[jokerIdx].Renk2 : CtaMor;
                Rectangle br = new Rectangle(0, 0, cr.Width - 1, cr.Height - 1);
                using (GraphicsPath gp = YuvarlakYol(br, 11))
                using (LinearGradientBrush gb = new LinearGradientBrush(br,
                    hover ? ControlPaint.Light(c1, 0.12f) : c1,
                    hover ? ControlPaint.Light(c2, 0.08f) : c2,
                    LinearGradientMode.Horizontal))
                {
                    g.FillPath(gb, gp);
                    using (Pen p = new Pen(hover ? Color.White : Color.FromArgb(220, 255, 255, 255), 1.2f)) g.DrawPath(p, gp);
                }

                TextRenderer.DrawText(g, btn.Text, btn.Font, br, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            };
        }

        private void TemaButonStilVer(Button btn, int temaIdx)
        {
            CiftTamponAc(btn);
            bool hover = false;
            btn.MouseEnter += delegate { hover = true; btn.Invalidate(); };
            btn.MouseLeave += delegate { hover = false; btn.Invalidate(); };

            btn.Paint += delegate (object s, PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                KaliteAyarla(g);
                Rectangle cr = btn.ClientRectangle;
                string seciliTema = (_envanter != null && !string.IsNullOrWhiteSpace(_envanter.SeciliTema)) ? _envanter.SeciliTema : "orkide";
                bool acik = false;
                bool secili = false;
                if (temaIdx < _tumTemalar.Count)
                {
                    Veritabani.TemaTanimi t = _tumTemalar[temaIdx];
                    acik = t.Fiyat == 0 || _acilanTemalar.Contains(t.Kod);
                    secili = string.Equals(seciliTema, t.Kod, StringComparison.OrdinalIgnoreCase);
                }

                using (SolidBrush dis = new SolidBrush(secili ? Color.FromArgb(255, 236, 250) : Color.FromArgb(255, 250, 254)))
                {
                    g.FillRectangle(dis, cr);
                }

                Rectangle br = new Rectangle(0, 0, cr.Width - 1, cr.Height - 1);
                using (GraphicsPath gp = YuvarlakYol(br, 10))
                {
                    if (secili)
                    {
                        using (SolidBrush sb = new SolidBrush(Color.FromArgb(243, 214, 255))) g.FillPath(sb, gp);
                        using (Pen p = new Pen(UstFusya, 1.5f)) g.DrawPath(p, gp);
                    }
                    else if (acik)
                    {
                        using (SolidBrush sb = new SolidBrush(hover ? Color.FromArgb(245, 224, 255) : Color.White)) g.FillPath(sb, gp);
                        using (Pen p = new Pen(UstOrkide, hover ? 1.8f : 1.3f)) g.DrawPath(p, gp);
                    }
                    else
                    {
                        using (LinearGradientBrush gb = UcRenkFirca(br,
                            hover ? Color.FromArgb(255, 77, 174) : CtaPembe,
                            hover ? Color.FromArgb(192, 68, 248) : CtaOrkide,
                            hover ? Color.FromArgb(139, 47, 201) : CtaMor, 0f))
                        {
                            g.FillPath(gb, gp);
                        }
                    }
                }

                TextRenderer.DrawText(g, btn.Text, btn.Font, br, btn.ForeColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            };
        }

        private void UstCamButonStilVer(Button btn)
        {
            CiftTamponAc(btn);
            bool hover = false;
            btn.MouseEnter += delegate { hover = true; btn.Invalidate(); };
            btn.MouseLeave += delegate { hover = false; btn.Invalidate(); };

            btn.Paint += delegate (object s, PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                KaliteAyarla(g);
                Rectangle pr = new Rectangle(-btn.Left, -btn.Top, pnlUst.Width, pnlUst.Height);
                using (LinearGradientBrush bg = UcRenkFirca(pr, UstMor, UstOrkide, UstFusya, 0f))
                {
                    g.FillRectangle(bg, btn.ClientRectangle);
                }

                Rectangle br = new Rectangle(0, 0, btn.Width - 1, btn.Height - 1);
                using (GraphicsPath gp = YuvarlakYol(br, 15))
                using (SolidBrush sb = new SolidBrush(Color.FromArgb(hover ? 88 : 54, 255, 255, 255)))
                using (Pen p = new Pen(Color.FromArgb(hover ? 235 : 175, 255, 255, 255), 1.3f))
                {
                    g.FillPath(sb, gp);
                    g.DrawPath(p, gp);
                }

                TextRenderer.DrawText(g, btn.Text, btn.Font, br, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            };
        }

        private void UstBeyazButonStilVer(Button btn)
        {
            CiftTamponAc(btn);
            bool hover = false;
            btn.MouseEnter += delegate { hover = true; btn.Invalidate(); };
            btn.MouseLeave += delegate { hover = false; btn.Invalidate(); };

            btn.Paint += delegate (object s, PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                KaliteAyarla(g);
                Rectangle pr = new Rectangle(-btn.Left, -btn.Top, pnlUst.Width, pnlUst.Height);
                using (LinearGradientBrush bg = UcRenkFirca(pr, UstMor, UstOrkide, UstFusya, 0f))
                {
                    g.FillRectangle(bg, btn.ClientRectangle);
                }

                Rectangle br = new Rectangle(0, 0, btn.Width - 1, btn.Height - 1);
                using (GraphicsPath gp = YuvarlakYol(br, 15))
                {
                    using (LinearGradientBrush gb = UcRenkFirca(br,
                        hover ? Color.White : Color.FromArgb(245, 255, 244, 252),
                        hover ? Color.FromArgb(255, 224, 244) : Color.FromArgb(238, 252, 220, 244),
                        hover ? Color.FromArgb(243, 214, 255) : Color.FromArgb(235, 240, 208, 255), 0f))
                    {
                        g.FillPath(gb, gp);
                    }
                    using (Pen p = new Pen(Color.White, 1.2f)) g.DrawPath(p, gp);
                }

                TextRenderer.DrawText(g, btn.Text, btn.Font, br, UstMor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            };
        }

        // ==================== ÇİZİM & YARDIMCI METOTLAR ====================
        private static int GuvenliKutuFiyati(string kod, int varsayilan)
        {
            try
            {
                int f = Veritabani.KutuFiyatiGetir(kod);
                return f > 0 ? f : varsayilan;
            }
            catch
            {
                return varsayilan;
            }
        }

        private static int GuvenliJokerFiyati(string kod, int varsayilan)
        {
            try
            {
                int f = Veritabani.JokerFiyatiGetir(kod);
                return f > 0 ? f : varsayilan;
            }
            catch
            {
                return varsayilan;
            }
        }

        private static void KartNadirlikRenkleri(string nadirlik, out Color r1, out Color r2)
        {
            string s = string.IsNullOrWhiteSpace(nadirlik) ? "" : nadirlik.ToLower(new CultureInfo("tr-TR"));
            if (s.Contains("efsan"))
            {
                r1 = AltinSim;
                r2 = UstFusya;
            }
            else if (s.Contains("destan"))
            {
                r1 = CtaOrkide;
                r2 = UstMor;
            }
            else if (s.Contains("nadir"))
            {
                r1 = CtaPembe;
                r2 = CtaOrkide;
            }
            else
            {
                r1 = Color.FromArgb(244, 114, 182);
                r2 = Color.FromArgb(219, 39, 119);
            }
        }

        private static void HediyeKutusuCiz(Graphics g, float cx, float cy, float boyut, Color c1, Color c2, Color kurdele)
        {
            float w = boyut;
            float h = boyut * 0.68f;
            RectangleF govde = new RectangleF(cx - w / 2f, cy - h * 0.35f, w, h);
            RectangleF kapak = new RectangleF(cx - w * 0.56f, cy - h * 0.62f, w * 1.12f, h * 0.32f);

            using (GraphicsPath gp = YuvarlakYol(Rectangle.Round(govde), 8))
            using (LinearGradientBrush gb = new LinearGradientBrush(govde, c1, c2, LinearGradientMode.Vertical))
            {
                g.FillPath(gb, gp);
            }
            using (GraphicsPath kp = YuvarlakYol(Rectangle.Round(kapak), 6))
            using (LinearGradientBrush kb = new LinearGradientBrush(kapak, ControlPaint.Light(c1, 0.2f), c1, LinearGradientMode.Horizontal))
            {
                g.FillPath(kb, kp);
            }
            using (SolidBrush rb = new SolidBrush(kurdele))
            {
                g.FillRectangle(rb, cx - 4.5f, kapak.Y, 9f, govde.Bottom - kapak.Y);
            }
            using (Pen bp = new Pen(kurdele, 2.6f))
            {
                g.DrawEllipse(bp, cx - 14f, kapak.Y - 11f, 14f, 11f);
                g.DrawEllipse(bp, cx, kapak.Y - 11f, 14f, 11f);
            }
            YildizCiz(g, cx - w * 0.62f, cy - h * 0.5f, 4.6f, AltinSim, true);
            YildizCiz(g, cx + w * 0.62f, cy - h * 0.1f, 4f, SimBeyaz, false);
        }

        private static void JokerSembolCiz(Graphics g, string sembol, float cx, float cy, Color renk)
        {
            switch (sembol)
            {
                case "saat":
                    using (Pen p = new Pen(renk, 2.2f))
                    {
                        g.DrawEllipse(p, cx - 9, cy - 9, 18, 18);
                        g.DrawLine(p, cx, cy, cx, cy - 5);
                        g.DrawLine(p, cx, cy, cx + 4, cy + 2);
                    }
                    break;
                case "kalkan":
                    PointF[] noktalar = new PointF[]
                    {
                        new PointF(cx, cy - 10),
                        new PointF(cx + 9, cy - 6),
                        new PointF(cx + 7, cy + 4),
                        new PointF(cx, cy + 10),
                        new PointF(cx - 7, cy + 4),
                        new PointF(cx - 9, cy - 6)
                    };
                    using (SolidBrush b = new SolidBrush(renk)) g.FillPolygon(b, noktalar);
                    break;
                default:
                    YildizCiz(g, cx, cy, 10.5f, renk, false);
                    break;
            }
        }

        private static void KartGolgesiCiz(Graphics g, Control ctrl, int yaricap)
        {
            Rectangle gr = new Rectangle(ctrl.Left + 2, ctrl.Top + 6, ctrl.Width, ctrl.Height);
            using (GraphicsPath gp = YuvarlakYol(gr, yaricap))
            using (SolidBrush sb = new SolidBrush(Color.FromArgb(26, 91, 10, 145)))
            {
                g.FillPath(sb, gp);
            }
        }

        private static void YildizCiz(Graphics g, float cx, float cy, float r, Color renk, bool hale)
        {
            if (r <= 0.6f) return;
            if (hale)
            {
                using (SolidBrush h = new SolidBrush(Color.FromArgb(Math.Max(14, renk.A / 4), renk.R, renk.G, renk.B)))
                {
                    g.FillEllipse(h, cx - r * 0.9f, cy - r * 0.9f, r * 1.8f, r * 1.8f);
                }
            }

            float k = r * 0.24f;
            using (GraphicsPath gp = new GraphicsPath())
            {
                gp.AddBezier(cx, cy - r, cx + k * 0.35f, cy - k, cx + k, cy - k * 0.35f, cx + r, cy);
                gp.AddBezier(cx + r, cy, cx + k, cy + k * 0.35f, cx + k * 0.35f, cy + k, cx, cy + r);
                gp.AddBezier(cx, cy + r, cx - k * 0.35f, cy + k, cx - k, cy + k * 0.35f, cx - r, cy);
                gp.AddBezier(cx - r, cy, cx - k, cy - k * 0.35f, cx - k * 0.35f, cy - k, cx, cy - r);
                gp.CloseFigure();

                using (SolidBrush b = new SolidBrush(renk)) g.FillPath(b, gp);
            }

            if (r >= 4.5f)
            {
                float c = r * 0.22f;
                using (SolidBrush cekirdek = new SolidBrush(Color.FromArgb(Math.Min(255, renk.A + 25), 255, 255, 255)))
                {
                    g.FillEllipse(cekirdek, cx - c, cy - c, c * 2, c * 2);
                }
            }
        }

        private static GraphicsPath YuvarlakYol(Rectangle rect, int yaricap)
        {
            GraphicsPath gp = new GraphicsPath();
            if (rect.Width <= 1 || rect.Height <= 1)
            {
                gp.AddRectangle(rect);
                return gp;
            }
            int cap = Math.Min(yaricap * 2, Math.Min(rect.Width, rect.Height));
            if (cap <= 1)
            {
                gp.AddRectangle(rect);
                return gp;
            }
            Rectangle yay = new Rectangle(rect.Location, new Size(cap, cap));
            gp.AddArc(yay, 180, 90);
            yay.X = rect.Right - cap;
            gp.AddArc(yay, 270, 90);
            yay.Y = rect.Bottom - cap;
            gp.AddArc(yay, 0, 90);
            yay.X = rect.Left;
            gp.AddArc(yay, 90, 90);
            gp.CloseFigure();
            return gp;
        }

        private static LinearGradientBrush UcRenkFirca(Rectangle rect, Color c1, Color c2, Color c3, float aci)
        {
            LinearGradientBrush b = new LinearGradientBrush(rect, c1, c3, aci);
            ColorBlend cb = new ColorBlend(3);
            cb.Colors = new Color[] { c1, c2, c3 };
            cb.Positions = new float[] { 0f, 0.5f, 1f };
            b.InterpolationColors = cb;
            return b;
        }

        private static void GradyanDoldur(Graphics g, Rectangle rect, Color c1, Color c2, Color c3, float aci)
        {
            if (rect.Width <= 1 || rect.Height <= 1) return;
            using (LinearGradientBrush b = UcRenkFirca(rect, c1, c2, c3, aci))
            {
                g.FillRectangle(b, rect);
            }
        }

        private static void KaliteAyarla(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.CompositingQuality = CompositingQuality.HighQuality;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        }

        private static void CiftTamponAc(Control ctrl)
        {
            if (ctrl == null) return;
            PropertyInfo pi = typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
            if (pi != null) pi.SetValue(ctrl, true, null);
        }
    }
}