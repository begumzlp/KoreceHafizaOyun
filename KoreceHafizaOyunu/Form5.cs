using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Windows.Forms;

namespace KoreceHafizaOyunu
{
    public partial class Form5 : Form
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

        // ==================== OKUNUŞ & GÖRSEL SÖZLÜĞÜ (FORM3 İLE UYUMLU) ====================
        private static readonly string[] HangulCho = { "g", "kk", "n", "d", "tt", "r", "m", "b", "pp", "s", "ss", "", "j", "jj", "ch", "k", "t", "p", "h" };
        private static readonly string[] HangulJung = { "a", "ae", "ya", "yae", "eo", "e", "yeo", "ye", "o", "wa", "wae", "oe", "yo", "u", "wo", "we", "wi", "yu", "eu", "ui", "i" };
        private static readonly string[] HangulJong = { "", "k", "k", "k", "n", "n", "n", "t", "l", "k", "m", "l", "l", "l", "p", "l", "m", "p", "p", "t", "t", "ng", "t", "t", "k", "t", "p", "t" };

        private sealed class SkorKaydi
        {
            public string KullaniciAdi { get; set; }
            public string Seviye { get; set; }
            public int SeviyeNo { get; set; }
            public int Puan { get; set; }
            public int HamleSayisi { get; set; }
            public int SureSaniye { get; set; }
            public string TarihMetni { get; set; }
        }

        private sealed class LiderKaydi
        {
            public int Sira { get; set; }
            public string KullaniciAdi { get; set; }
            public string EnIyiSeviye { get; set; }
            public int EnIyiPuan { get; set; }
            public int OyunSayisi { get; set; }
            public int HamleSayisi { get; set; }
            public int SureSaniye { get; set; }
            public string TarihMetni { get; set; }
        }

        private sealed class RozetBilgisi
        {
            public string Baslik { get; set; }
            public string Kosul { get; set; }
            public string IlerlemeMetni { get; set; }
            public float IlerlemeOrani { get; set; }
            public bool Acildi { get; set; }
            public string Sembol { get; set; }
            public Color Renk1 { get; set; }
            public Color Renk2 { get; set; }
        }

        private sealed class KelimeKaydi
        {
            public long RowId { get; set; }
            public string Korece { get; set; }
            public string Turkce { get; set; }
            public string Okunus { get; set; }
            public string Kategori { get; set; }
        }

        private readonly string _kullaniciAdi;
        private readonly List<SkorKaydi> _tumSkorlar = new List<SkorKaydi>();
        private readonly List<LiderKaydi> _liderler = new List<LiderKaydi>();
        private readonly List<RozetBilgisi> _rozetler = new List<RozetBilgisi>();
        private readonly List<KelimeKaydi> _tumKelimeler = new List<KelimeKaydi>();
        private readonly List<KelimeKaydi> _filtreliKelimeler = new List<KelimeKaydi>();

        private bool _okunusSutunuVar = false;
        private bool _kategoriSutunuVar = false;
        private int _toplamKelimeVeritabani = 0;
        private int _acilanRozetSayisi = 0;
        private int _aktifSekme = 0;
        private int _hoverRozetIndex = -1;
        private int _oyuncuOyunSayisi = 0;
        private long _oyuncuToplamPuan = 0;
        private int _oyuncuGenelSira = 0;

        private bool _yukleniyor = true;
        private Timer _pariltiTimer;
        private float _pariltiFaz = 0f;

        public Form5() : this(null)
        {
        }

        public Form5(string kullaniciAdi)
        {
            _kullaniciAdi = string.IsNullOrWhiteSpace(kullaniciAdi) ? "Misafir" : kullaniciAdi.Trim();
            InitializeComponent();
            StilVeOlaylariBagla();

            this.Load += Form5_Load;
            this.FormClosed += Form5_FormClosed;
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            if (this.DesignMode) return;

            _yukleniyor = true;
            lblAltBaslik.Text = $"{_kullaniciAdi} • Liderlik sıralaması, başarımlar, kelime yönetimi ve oyun kuralları";

            KelimeSemasiniKontrolEt();
            SozlukGirisYerlesiminiAyarla();
            KursuTabloKur();
            SozlukTabloKur();
            SeviyeFiltresiDoldur();

            TumVerileriYenile();
            _yukleniyor = false;

            SekmeSec(0);

            _pariltiTimer = new Timer();
            _pariltiTimer.Interval = 110;
            _pariltiTimer.Tick += delegate
            {
                if (this.IsDisposed || !this.Visible) return;
                _pariltiFaz += 0.16f;
                pnlUst.Invalidate();
                if (_aktifSekme == 0) pnlPodyum.Invalidate();
            };
            _pariltiTimer.Start();
        }

        private void Form5_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (_pariltiTimer != null)
            {
                _pariltiTimer.Stop();
                _pariltiTimer.Dispose();
                _pariltiTimer = null;
            }
        }

        // ==================== VERİ YÜKLEME & HESAPLAMALAR ====================
        private void TumVerileriYenile()
        {
            SkorlariYukle();
            KursuHesapla();
            RozetleriHesapla();
            SozluguYukle();
            UstOzetGuncelle();

            pnlPodyum.Invalidate();
            pnlRozetUst.Invalidate();
            pnlRozetIzgara.Invalidate();
            pnlKurallarIcerik.Invalidate();
        }

        private void UstOzetGuncelle()
        {
            lblOzetRozet.Text = $"Rozet: {_acilanRozetSayisi}/8  •  Kelime: {_toplamKelimeVeritabani}";
            lblOzetRozet.Invalidate();
        }

        private void SeviyeFiltresiDoldur()
        {
            cmbKursuSeviye.Items.Clear();
            cmbKursuSeviye.Items.Add("Tüm Seviyeler");
            try
            {
                if (Veritabani.TumSeviyeler != null)
                {
                    foreach (string s in Veritabani.TumSeviyeler)
                    {
                        if (!string.IsNullOrWhiteSpace(s)) cmbKursuSeviye.Items.Add(s);
                    }
                }
            }
            catch
            {
                // Yedek değerler aşağıda eklenir
            }

            if (cmbKursuSeviye.Items.Count == 1)
            {
                cmbKursuSeviye.Items.Add("Seviye 1 - Kolay (3x2)");
                cmbKursuSeviye.Items.Add("Seviye 2 - Orta (3x4)");
                cmbKursuSeviye.Items.Add("Seviye 3 - Zor (4x4)");
                cmbKursuSeviye.Items.Add("Seviye 4 - Uzman (6x4)");
            }
            cmbKursuSeviye.SelectedIndex = 0;
        }

        private void SkorlariYukle()
        {
            _tumSkorlar.Clear();
            try
            {
                using (SQLiteConnection baglanti = new SQLiteConnection(Veritabani.dbYolu))
                {
                    baglanti.Open();
                    using (SQLiteCommand cmd = new SQLiteCommand(
                        "SELECT KullaniciAdi, Seviye, Puan, HamleSayisi, SureSaniye, Tarih FROM Skorlar ORDER BY rowid ASC",
                        baglanti))
                    using (SQLiteDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            string kadi = dr.IsDBNull(0) ? "Misafir" : Convert.ToString(dr.GetValue(0)).Trim();
                            string seviye = dr.IsDBNull(1) ? "Seviye 1 - Kolay (3x2)" : Convert.ToString(dr.GetValue(1)).Trim();
                            int puan = GuvenliInt(dr, 2);
                            int hamle = GuvenliInt(dr, 3);
                            int sure = GuvenliInt(dr, 4);
                            string tarihStr = dr.IsDBNull(5) ? string.Empty : Convert.ToString(dr.GetValue(5)).Trim();

                            DateTime dt;
                            if (DateTime.TryParse(tarihStr, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out dt) ||
                                DateTime.TryParse(tarihStr, new CultureInfo("tr-TR"), DateTimeStyles.AssumeLocal, out dt))
                            {
                                tarihStr = dt.ToString("dd.MM.yyyy HH:mm");
                            }

                            _tumSkorlar.Add(new SkorKaydi
                            {
                                KullaniciAdi = kadi,
                                Seviye = seviye,
                                SeviyeNo = SeviyeNoCoz(seviye),
                                Puan = puan,
                                HamleSayisi = hamle,
                                SureSaniye = sure,
                                TarihMetni = string.IsNullOrEmpty(tarihStr) ? "—" : tarihStr
                            });
                        }
                    }
                }
            }
            catch
            {
                // Skorlar tablosu henüz boş olabilir
            }
        }

        private void KursuHesapla()
        {
            _liderler.Clear();
            int filtreSeviye = cmbKursuSeviye.SelectedIndex; // 0 = Tümü, 1..4

            Dictionary<string, LiderKaydi> oyuncuMap = new Dictionary<string, LiderKaydi>(StringComparer.OrdinalIgnoreCase);

            foreach (SkorKaydi s in _tumSkorlar)
            {
                if (filtreSeviye > 0 && s.SeviyeNo != filtreSeviye) continue;

                LiderKaydi mevcut;
                if (!oyuncuMap.TryGetValue(s.KullaniciAdi, out mevcut))
                {
                    oyuncuMap[s.KullaniciAdi] = new LiderKaydi
                    {
                        KullaniciAdi = s.KullaniciAdi,
                        EnIyiSeviye = s.Seviye,
                        EnIyiPuan = s.Puan,
                        OyunSayisi = 1,
                        HamleSayisi = s.HamleSayisi,
                        SureSaniye = s.SureSaniye,
                        TarihMetni = s.TarihMetni
                    };
                }
                else
                {
                    mevcut.OyunSayisi++;
                    bool dahaIyi = s.Puan > mevcut.EnIyiPuan ||
                        (s.Puan == mevcut.EnIyiPuan && s.SureSaniye > 0 && (mevcut.SureSaniye == 0 || s.SureSaniye < mevcut.SureSaniye));
                    if (dahaIyi)
                    {
                        mevcut.EnIyiPuan = s.Puan;
                        mevcut.EnIyiSeviye = s.Seviye;
                        mevcut.HamleSayisi = s.HamleSayisi;
                        mevcut.SureSaniye = s.SureSaniye;
                        mevcut.TarihMetni = s.TarihMetni;
                    }
                }
            }

            foreach (LiderKaydi l in oyuncuMap.Values)
            {
                _liderler.Add(l);
            }

            _liderler.Sort(delegate (LiderKaydi a, LiderKaydi b)
            {
                int cmp = b.EnIyiPuan.CompareTo(a.EnIyiPuan);
                if (cmp != 0) return cmp;
                cmp = a.SureSaniye.CompareTo(b.SureSaniye);
                if (cmp != 0) return cmp;
                return a.HamleSayisi.CompareTo(b.HamleSayisi);
            });

            int seninSiran = 0;
            for (int i = 0; i < _liderler.Count; i++)
            {
                _liderler[i].Sira = i + 1;
                if (string.Equals(_liderler[i].KullaniciAdi, _kullaniciAdi, StringComparison.OrdinalIgnoreCase))
                {
                    seninSiran = i + 1;
                }
            }

            dgvKursu.SuspendLayout();
            dgvKursu.Rows.Clear();
            foreach (LiderKaydi l in _liderler)
            {
                int rowIdx = dgvKursu.Rows.Add(
                    "#" + l.Sira,
                    l.KullaniciAdi,
                    l.EnIyiSeviye,
                    l.EnIyiPuan,
                    l.OyunSayisi,
                    l.HamleSayisi,
                    SureMetni(l.SureSaniye),
                    l.TarihMetni
                );

                if (string.Equals(l.KullaniciAdi, _kullaniciAdi, StringComparison.OrdinalIgnoreCase))
                {
                    DataGridViewRow row = dgvKursu.Rows[rowIdx];
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 224, 244);
                    row.DefaultCellStyle.Font = new Font("Segoe UI", 9.1F, FontStyle.Bold);
                    row.DefaultCellStyle.ForeColor = UstMor;
                }
            }
            dgvKursu.ClearSelection();
            dgvKursu.ResumeLayout(true);

            lblKursuBilgi.Text = _liderler.Count == 0
                ? "Bu seviyede henüz skor kaydı bulunmuyor."
                : $"Toplam {_liderler.Count} oyuncu  •  Senin Sıran: {(seninSiran > 0 ? "#" + seninSiran : "—")}";
            pnlPodyum.Invalidate();
        }

        private void RozetleriHesapla()
        {
            _rozetler.Clear();
            _acilanRozetSayisi = 0;
            _oyuncuOyunSayisi = 0;
            _oyuncuToplamPuan = 0;

            HashSet<int> bitirilenSeviyeler = new HashSet<int>();
            bool hatasizOyun = false;
            bool hizliOyun = false;
            int s4EnIyiPuan = 0;

            // Genel sıralama hesabı (tüm seviyeler)
            Dictionary<string, int> enIyiGenel = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (SkorKaydi s in _tumSkorlar)
            {
                int prev;
                if (!enIyiGenel.TryGetValue(s.KullaniciAdi, out prev) || s.Puan > prev)
                {
                    enIyiGenel[s.KullaniciAdi] = s.Puan;
                }

                if (string.Equals(s.KullaniciAdi, _kullaniciAdi, StringComparison.OrdinalIgnoreCase))
                {
                    _oyuncuOyunSayisi++;
                    _oyuncuToplamPuan += s.Puan;
                    bitirilenSeviyeler.Add(s.SeviyeNo);

                    int gerekenCift = SeviyeCiftSayisi(s.SeviyeNo);
                    if (s.HamleSayisi > 0 && s.HamleSayisi <= gerekenCift)
                    {
                        hatasizOyun = true;
                    }

                    int hizSiniri = SeviyeHizSiniri(s.SeviyeNo);
                    if (s.SureSaniye > 0 && s.SureSaniye <= hizSiniri)
                    {
                        hizliOyun = true;
                    }

                    if (s.SeviyeNo == 4 && s.Puan > s4EnIyiPuan)
                    {
                        s4EnIyiPuan = s.Puan;
                    }
                }
            }

            List<KeyValuePair<string, int>> siraliGenel = new List<KeyValuePair<string, int>>(enIyiGenel);
            siraliGenel.Sort(delegate (KeyValuePair<string, int> a, KeyValuePair<string, int> b)
            {
                return b.Value.CompareTo(a.Value);
            });

            _oyuncuGenelSira = 0;
            for (int i = 0; i < siraliGenel.Count; i++)
            {
                if (string.Equals(siraliGenel[i].Key, _kullaniciAdi, StringComparison.OrdinalIgnoreCase))
                {
                    _oyuncuGenelSira = i + 1;
                    break;
                }
            }

            bool birinci = (_oyuncuGenelSira == 1 && _oyuncuOyunSayisi > 0);

            _rozetler.Add(new RozetBilgisi
            {
                Baslik = "İlk Adım",
                Kosul = "Herhangi bir seviyede ilk oyununu tamamla.",
                Acildi = _oyuncuOyunSayisi >= 1,
                IlerlemeOrani = Math.Min(1f, _oyuncuOyunSayisi / 1f),
                IlerlemeMetni = $"{Math.Min(1, _oyuncuOyunSayisi)} / 1 oyun",
                Sembol = "yildiz",
                Renk1 = CtaPembe,
                Renk2 = CtaOrkide
            });

            _rozetler.Add(new RozetBilgisi
            {
                Baslik = "Düzenli Öğrenci",
                Kosul = "Toplam 5 veya daha fazla oyun tamamla.",
                Acildi = _oyuncuOyunSayisi >= 5,
                IlerlemeOrani = Math.Min(1f, _oyuncuOyunSayisi / 5f),
                IlerlemeMetni = $"{Math.Min(5, _oyuncuOyunSayisi)} / 5 oyun",
                Sembol = "kitap",
                Renk1 = Color.FromArgb(236, 72, 153),
                Renk2 = UstMor
            });

            _rozetler.Add(new RozetBilgisi
            {
                Baslik = "Seviye Kaşifi",
                Kosul = "4 farklı seviyeyi de (S1–S4) en az birer kez bitir.",
                Acildi = bitirilenSeviyeler.Count >= 4,
                IlerlemeOrani = Math.Min(1f, bitirilenSeviyeler.Count / 4f),
                IlerlemeMetni = $"{bitirilenSeviyeler.Count} / 4 seviye",
                Sembol = "elmas",
                Renk1 = UstOrkide,
                Renk2 = CtaPembe
            });

            _rozetler.Add(new RozetBilgisi
            {
                Baslik = "Keskin Hafıza",
                Kosul = "Bir oyunu hiç yanlış eşleşme yapmadan tamamla.",
                Acildi = hatasizOyun,
                IlerlemeOrani = hatasizOyun ? 1f : 0f,
                IlerlemeMetni = hatasizOyun ? "Başarıldı!" : "0 hata hedefi",
                Sembol = "kalp",
                Renk1 = UstFusya,
                Renk2 = Color.FromArgb(244, 114, 182)
            });

            _rozetler.Add(new RozetBilgisi
            {
                Baslik = "Hız Şampiyonu",
                Kosul = "Süre hedefinde bitir (S1≤20s, S2≤45s, S3≤70s, S4≤120s).",
                Acildi = hizliOyun,
                IlerlemeOrani = hizliOyun ? 1f : 0f,
                IlerlemeMetni = hizliOyun ? "Başarıldı!" : "Hız hedefi bekleniyor",
                Sembol = "simsek",
                Renk1 = Color.FromArgb(168, 36, 230),
                Renk2 = UstMor
            });

            _rozetler.Add(new RozetBilgisi
            {
                Baslik = "Puan Koleksiyoneri",
                Kosul = "Tüm oyunlarında toplam 500 puana ulaş.",
                Acildi = _oyuncuToplamPuan >= 500,
                IlerlemeOrani = Math.Min(1f, _oyuncuToplamPuan / 500f),
                IlerlemeMetni = $"{Math.Min(500, _oyuncuToplamPuan)} / 500 puan",
                Sembol = "madalya",
                Renk1 = CtaPembe,
                Renk2 = AltinSim
            });

            _rozetler.Add(new RozetBilgisi
            {
                Baslik = "Uzman Ustası",
                Kosul = "Seviye 4 (6x4) modunda 300 veya üzeri puan al.",
                Acildi = s4EnIyiPuan >= 300,
                IlerlemeOrani = Math.Min(1f, s4EnIyiPuan / 300f),
                IlerlemeMetni = $"{Math.Min(300, s4EnIyiPuan)} / 300 puan",
                Sembol = "kupa",
                Renk1 = UstMor,
                Renk2 = CtaPembe
            });

            _rozetler.Add(new RozetBilgisi
            {
                Baslik = "Korece Şampiyonu",
                Kosul = "Genel liderlik tablosunda 1. sıraya yerleş.",
                Acildi = birinci,
                IlerlemeOrani = birinci ? 1f : (_oyuncuGenelSira > 0 ? Math.Max(0.2f, 1f / _oyuncuGenelSira) : 0f),
                IlerlemeMetni = birinci ? "Lider: #1!" : (_oyuncuGenelSira > 0 ? $"Güncel sıran: #{_oyuncuGenelSira}" : "Sıralama dışı"),
                Sembol = "tac",
                Renk1 = AltinSim,
                Renk2 = UstFusya
            });

            foreach (RozetBilgisi r in _rozetler)
            {
                if (r.Acildi) _acilanRozetSayisi++;
            }
        }

        // ==================== KELİME SÖZLÜĞÜ (OTOMATİK OKUNUŞ & ŞEMA UYUMLU) ====================
        private static string HangulOkunusUret(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin)) return string.Empty;
            StringBuilder sb = new StringBuilder();
            foreach (char ch in metin.Trim())
            {
                if (ch >= 0xAC00 && ch <= 0xD7A3)
                {
                    int idx = ch - 0xAC00;
                    sb.Append(HangulCho[idx / 588]);
                    sb.Append(HangulJung[(idx % 588) / 28]);
                    sb.Append(HangulJong[idx % 28]);
                }
                else if (ch == ' ' || char.IsLetterOrDigit(ch))
                {
                    sb.Append(ch);
                }
            }
            return sb.ToString();
        }

        private void KelimeSemasiniKontrolEt()
        {
            _okunusSutunuVar = false;
            _kategoriSutunuVar = false;

            try
            {
                using (SQLiteConnection baglanti = new SQLiteConnection(Veritabani.dbYolu))
                {
                    baglanti.Open();
                    using (SQLiteCommand cmd = new SQLiteCommand("PRAGMA table_info(Kelimeler)", baglanti))
                    using (SQLiteDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            string col = dr.IsDBNull(1) ? string.Empty : Convert.ToString(dr.GetValue(1)).Trim();
                            if (string.Equals(col, "Okunus", StringComparison.OrdinalIgnoreCase)) _okunusSutunuVar = true;
                            if (string.Equals(col, "Kategori", StringComparison.OrdinalIgnoreCase)) _kategoriSutunuVar = true;
                        }
                    }
                }
            }
            catch
            {
                // Tablo okunamazsa yalnızca Korece ve Türkçe kabul edilir
            }
        }

        private void SozlukGirisYerlesiminiAyarla()
        {
            bool ekSutunVar = _okunusSutunuVar || _kategoriSutunuVar;

            if (_okunusSutunuVar && _kategoriSutunuVar)
            {
                txtKorece.Location = new Point(24, 106); txtKorece.Size = new Size(198, 18);
                txtTurkce.Location = new Point(242, 106); txtTurkce.Size = new Size(218, 18);
                txtOkunus.Visible = true; txtOkunus.Location = new Point(480, 106); txtOkunus.Size = new Size(172, 18);
                txtKategori.Visible = true; txtKategori.Location = new Point(672, 106); txtKategori.Size = new Size(148, 18);
            }
            else if (_okunusSutunuVar)
            {
                txtKorece.Location = new Point(24, 106); txtKorece.Size = new Size(256, 18);
                txtTurkce.Location = new Point(302, 106); txtTurkce.Size = new Size(268, 18);
                txtOkunus.Visible = true; txtOkunus.Location = new Point(592, 106); txtOkunus.Size = new Size(228, 18);
                txtKategori.Visible = false;
            }
            else if (_kategoriSutunuVar)
            {
                txtKorece.Location = new Point(24, 106); txtKorece.Size = new Size(256, 18);
                txtTurkce.Location = new Point(302, 106); txtTurkce.Size = new Size(268, 18);
                txtOkunus.Visible = false;
                txtKategori.Visible = true; txtKategori.Location = new Point(592, 106); txtKategori.Size = new Size(228, 18);
            }
            else if (!ekSutunVar)
            {
                txtKorece.Location = new Point(24, 106); txtKorece.Size = new Size(376, 18);
                txtTurkce.Location = new Point(424, 106); txtTurkce.Size = new Size(396, 18);
                txtOkunus.Visible = false;
                txtKategori.Visible = false;
            }
        }

        private void SozluguYukle()
        {
            _tumKelimeler.Clear();

            string secim = "rowid, Korece, Turkce" +
                (_okunusSutunuVar ? ", Okunus" : "") +
                (_kategoriSutunuVar ? ", Kategori" : "");

            try
            {
                using (SQLiteConnection baglanti = new SQLiteConnection(Veritabani.dbYolu))
                {
                    baglanti.Open();
                    using (SQLiteCommand cmd = new SQLiteCommand(
                        $"SELECT {secim} FROM Kelimeler ORDER BY rowid DESC", baglanti))
                    using (SQLiteDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            string ko = dr.IsDBNull(1) ? string.Empty : Convert.ToString(dr.GetValue(1)).Trim();
                            string tr = dr.IsDBNull(2) ? string.Empty : Convert.ToString(dr.GetValue(2)).Trim();

                            int idx = 3;
                            string okunus = string.Empty;
                            string kategori = string.Empty;
                            if (_okunusSutunuVar)
                            {
                                okunus = dr.IsDBNull(idx) ? string.Empty : Convert.ToString(dr.GetValue(idx)).Trim();
                                idx++;
                            }
                            if (_kategoriSutunuVar)
                            {
                                kategori = dr.IsDBNull(idx) ? string.Empty : Convert.ToString(dr.GetValue(idx)).Trim();
                            }

                            if (string.IsNullOrWhiteSpace(okunus))
                            {
                                okunus = HangulOkunusUret(ko);
                            }

                            _tumKelimeler.Add(new KelimeKaydi
                            {
                                RowId = dr.IsDBNull(0) ? 0 : Convert.ToInt64(dr.GetValue(0)),
                                Korece = ko,
                                Turkce = tr,
                                Okunus = okunus,
                                Kategori = kategori
                            });
                        }
                    }
                }
            }
            catch
            {
                // Tablo boş veya erişilemez durumda
            }

            try
            {
                _toplamKelimeVeritabani = Veritabani.KelimeSayisiGetir();
            }
            catch
            {
                _toplamKelimeVeritabani = _tumKelimeler.Count;
            }
            if (_toplamKelimeVeritabani == 0 && _tumKelimeler.Count > 0)
            {
                _toplamKelimeVeritabani = _tumKelimeler.Count;
            }

            SozlukFiltreUygula();
            UstOzetGuncelle();
        }

        private void SozlukFiltreUygula()
        {
            _filtreliKelimeler.Clear();
            string aranan = txtAra.Text.Trim().ToLower(new CultureInfo("tr-TR"));

            foreach (KelimeKaydi k in _tumKelimeler)
            {
                if (string.IsNullOrEmpty(aranan) ||
                    k.Korece.ToLowerInvariant().Contains(aranan) ||
                    k.Turkce.ToLower(new CultureInfo("tr-TR")).Contains(aranan) ||
                    k.Okunus.ToLower(new CultureInfo("tr-TR")).Contains(aranan) ||
                    k.Kategori.ToLower(new CultureInfo("tr-TR")).Contains(aranan))
                {
                    _filtreliKelimeler.Add(k);
                }
            }

            dgvSozluk.SuspendLayout();
            dgvSozluk.Rows.Clear();

            int sira = 1;
            foreach (KelimeKaydi k in _filtreliKelimeler)
            {
                int idx;
                if (_kategoriSutunuVar)
                {
                    idx = dgvSozluk.Rows.Add(k.RowId, sira++, k.Korece, k.Turkce, k.Okunus, k.Kategori);
                }
                else
                {
                    idx = dgvSozluk.Rows.Add(k.RowId, sira++, k.Korece, k.Turkce, k.Okunus);
                }
                dgvSozluk.Rows[idx].Tag = k;
            }

            dgvSozluk.ClearSelection();
            dgvSozluk.ResumeLayout(true);

            lblKelimeSayisi.Text = string.IsNullOrEmpty(aranan)
                ? $"Toplam: {_toplamKelimeVeritabani} kelime"
                : $"Bulunan: {_filtreliKelimeler.Count} / {_toplamKelimeVeritabani} kelime";
        }

        private void BtnKelimeEkle_Click(object sender, EventArgs e)
        {
            string ko = txtKorece.Text.Trim();
            string tr = txtTurkce.Text.Trim();
            string okunus = txtOkunus.Text.Trim();
            string kategori = txtKategori.Text.Trim();

            if (string.IsNullOrWhiteSpace(ko) || string.IsNullOrWhiteSpace(tr))
            {
                MesajFormu.Uyari("Eksik Bilgi", "Lütfen hem Korece kelimeyi hem de Türkçe anlamını gir.");
                return;
            }

            if (string.IsNullOrWhiteSpace(okunus))
            {
                okunus = HangulOkunusUret(ko);
            }

            try
            {
                using (SQLiteConnection baglanti = new SQLiteConnection(Veritabani.dbYolu))
                {
                    baglanti.Open();

                    using (SQLiteCommand kontrol = new SQLiteCommand(
                        "SELECT COUNT(*) FROM Kelimeler WHERE Korece = @k", baglanti))
                    {
                        kontrol.Parameters.AddWithValue("@k", ko);
                        long varMi = Convert.ToInt64(kontrol.ExecuteScalar());
                        if (varMi > 0)
                        {
                            MesajFormu.Uyari("Kayıt Mevcut", $"\"{ko}\" kelimesi sözlükte zaten bulunuyor.");
                            return;
                        }
                    }

                    List<string> cols = new List<string> { "Korece", "Turkce" };
                    List<string> prms = new List<string> { "@ko", "@tr" };
                    if (_okunusSutunuVar) { cols.Add("Okunus"); prms.Add("@ok"); }
                    if (_kategoriSutunuVar) { cols.Add("Kategori"); prms.Add("@kat"); }

                    string sql = $"INSERT INTO Kelimeler ({string.Join(", ", cols)}) VALUES ({string.Join(", ", prms)})";
                    using (SQLiteCommand cmd = new SQLiteCommand(sql, baglanti))
                    {
                        cmd.Parameters.AddWithValue("@ko", ko);
                        cmd.Parameters.AddWithValue("@tr", tr);
                        if (_okunusSutunuVar) cmd.Parameters.AddWithValue("@ok", okunus);
                        if (_kategoriSutunuVar) cmd.Parameters.AddWithValue("@kat", kategori);
                        cmd.ExecuteNonQuery();
                    }
                }

                txtKorece.Clear();
                txtTurkce.Clear();
                txtOkunus.Clear();
                txtKategori.Clear();
                txtKorece.Focus();

                SozluguYukle();
                MesajFormu.Basari("Kelime Eklendi", $"\"{ko}\" ({okunus}) — \"{tr}\" sözlüğe eklendi!");
            }
            catch (Exception ex)
            {
                MesajFormu.Hata("Ekleme Hatası", "Kelime eklenirken bir sorun oluştu:\n" + ex.Message);
            }
        }

        private void BtnKelimeSil_Click(object sender, EventArgs e)
        {
            if (dgvSozluk.SelectedRows.Count == 0)
            {
                MesajFormu.Bilgi("Seçim Yap", "Silmek istediğin kelime satırını tablodan seç.");
                return;
            }

            KelimeKaydi secili = dgvSozluk.SelectedRows[0].Tag as KelimeKaydi;
            if (secili == null) return;

            string ekUyari = _toplamKelimeVeritabani <= 12
                ? "\n\nNot: Kelime sayısı 12'nin altına düşerse Uzman (6x4) modunda yedek kelimeler de kullanılır."
                : string.Empty;

            if (MesajFormu.Onay("Kelimeyi Sil",
                $"\"{secili.Korece}\" ({secili.Turkce}) kaydını sözlükten silmek istiyor musun?{ekUyari}") != DialogResult.Yes)
                return;

            try
            {
                using (SQLiteConnection baglanti = new SQLiteConnection(Veritabani.dbYolu))
                {
                    baglanti.Open();
                    using (SQLiteCommand cmd = new SQLiteCommand("DELETE FROM Kelimeler WHERE rowid = @id", baglanti))
                    {
                        cmd.Parameters.AddWithValue("@id", secili.RowId);
                        cmd.ExecuteNonQuery();
                    }
                }

                SozluguYukle();
                MesajFormu.Basari("Kelime Silindi", $"\"{secili.Korece}\" sözlükten kaldırıldı.");
            }
            catch (Exception ex)
            {
                MesajFormu.Hata("Silme Hatası", "Kelime silinirken bir sorun oluştu:\n" + ex.Message);
            }
        }

        private void BtnSozlukDisaAktar_Click(object sender, EventArgs e)
        {
            if (_filtreliKelimeler.Count == 0)
            {
                MesajFormu.Bilgi("Sözlük Boş", "Dışa aktarılacak kelime bulunmuyor.");
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = "Kelime Sözlüğünü TXT Olarak Kaydet";
                sfd.Filter = "Metin Dosyası (*.txt)|*.txt";
                sfd.FileName = $"KoreceHafiza_Sozluk_{DateTime.Now:yyyyMMdd_HHmm}.txt";
                if (sfd.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine("=================================================================");
                    sb.AppendLine("             KORECE HAFIZA OYUNU - KELİME SÖZLÜĞÜ");
                    sb.AppendLine("=================================================================");
                    sb.AppendLine($"Tarih         : {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
                    sb.AppendLine($"Kelime Sayısı : {_filtreliKelimeler.Count}");
                    sb.AppendLine("-----------------------------------------------------------------");

                    int sira = 1;
                    foreach (KelimeKaydi k in _filtreliKelimeler)
                    {
                        string satir = $"{sira++,3}. {k.Korece}  —  {k.Turkce}";
                        if (!string.IsNullOrWhiteSpace(k.Okunus)) satir += $"  [{k.Okunus}]";
                        if (!string.IsNullOrWhiteSpace(k.Kategori)) satir += $"  ({k.Kategori})";
                        sb.AppendLine(satir);
                    }

                    File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                    MesajFormu.Basari("Sözlük Kaydedildi", $"Toplam {_filtreliKelimeler.Count} kelime dışa aktarıldı:\n{sfd.FileName}");
                }
                catch (Exception ex)
                {
                    MesajFormu.Hata("Dışa Aktarma Hatası", "Sözlük dosyası kaydedilemedi:\n" + ex.Message);
                }
            }
        }

        // ==================== TABLO KURULUMLARI ====================
        private void KursuTabloKur()
        {
            TabloStilUygula(dgvKursu);
            dgvKursu.Columns.Clear();
            dgvKursu.AutoGenerateColumns = false;

            dgvKursu.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "cSira",
                HeaderText = "Sıra",
                FillWeight = 8,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = UstMor }
            });
            dgvKursu.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "cOyuncu",
                HeaderText = "Oyuncu",
                FillWeight = 17,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleLeft }
            });
            dgvKursu.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "cSeviye",
                HeaderText = "En İyi Seviye",
                FillWeight = 23,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleLeft }
            });
            dgvKursu.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "cPuan",
                HeaderText = "En İyi Puan",
                FillWeight = 12,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 9.2F, FontStyle.Bold), ForeColor = UstFusya }
            });
            dgvKursu.Columns.Add(new DataGridViewTextBoxColumn { Name = "cOyun", HeaderText = "Oyun", FillWeight = 8 });
            dgvKursu.Columns.Add(new DataGridViewTextBoxColumn { Name = "cHamle", HeaderText = "Hamle", FillWeight = 8 });
            dgvKursu.Columns.Add(new DataGridViewTextBoxColumn { Name = "cSure", HeaderText = "Süre", FillWeight = 8 });
            dgvKursu.Columns.Add(new DataGridViewTextBoxColumn { Name = "cTarih", HeaderText = "Tarih", FillWeight = 16 });
        }

        private void SozlukTabloKur()
        {
            TabloStilUygula(dgvSozluk);
            dgvSozluk.Columns.Clear();
            dgvSozluk.AutoGenerateColumns = false;

            dgvSozluk.Columns.Add(new DataGridViewTextBoxColumn { Name = "cId", HeaderText = "ID", Visible = false });
            dgvSozluk.Columns.Add(new DataGridViewTextBoxColumn { Name = "cNo", HeaderText = "#", FillWeight = 8 });
            dgvSozluk.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "cKo",
                HeaderText = "Korece",
                FillWeight = _kategoriSutunuVar ? 26 : 30,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleLeft, Font = new Font("Malgun Gothic", 10.5F, FontStyle.Bold), ForeColor = UstMor }
            });
            dgvSozluk.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "cTr",
                HeaderText = "Türkçe Karşılığı",
                FillWeight = _kategoriSutunuVar ? 28 : 34,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleLeft }
            });
            dgvSozluk.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "cOk",
                HeaderText = "Okunuş",
                FillWeight = _kategoriSutunuVar ? 22 : 28,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 9.1F, FontStyle.Italic), ForeColor = UstFusya }
            });
            if (_kategoriSutunuVar)
            {
                dgvSozluk.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "cKat",
                    HeaderText = "Kategori",
                    FillWeight = 16,
                    DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
                });
            }
        }

        private void TabloStilUygula(DataGridView dgv)
        {
            dgv.ColumnHeadersHeight = 32;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = UstOrkide,
                ForeColor = Color.White,
                SelectionBackColor = UstOrkide,
                SelectionForeColor = Color.White,
                Font = new Font("Segoe UI", 9.1F, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleCenter,
                Padding = new Padding(6, 0, 6, 0)
            };
            dgv.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                ForeColor = YaziMurdum,
                SelectionBackColor = Color.FromArgb(243, 214, 255),
                SelectionForeColor = YaziMurdum,
                Font = new Font("Segoe UI", 9.1F, FontStyle.Regular),
                Alignment = DataGridViewContentAlignment.MiddleCenter,
                Padding = new Padding(6, 0, 6, 0)
            };
            dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(255, 245, 252),
                ForeColor = YaziMurdum,
                SelectionBackColor = Color.FromArgb(243, 214, 255),
                SelectionForeColor = YaziMurdum
            };
            dgv.GridColor = Color.FromArgb(242, 214, 248);
            dgv.RowTemplate.Height = 30;
        }

        // ==================== SEKME & OLAY BAĞLANTILARI ====================
        private void SekmeSec(int index)
        {
            _aktifSekme = index;
            pnlKursu.Visible = (index == 0);
            pnlRozetler.Visible = (index == 1);
            pnlSozluk.Visible = (index == 2);
            pnlKurallar.Visible = (index == 3);

            btnTabKursu.Invalidate();
            btnTabRozet.Invalidate();
            btnTabSozluk.Invalidate();
            btnTabKurallar.Invalidate();

            if (index == 0) pnlPodyum.Invalidate();
            if (index == 1) { pnlRozetUst.Invalidate(); pnlRozetIzgara.Invalidate(); }
            if (index == 3) pnlKurallarIcerik.Invalidate();
        }

        private void StilVeOlaylariBagla()
        {
            CiftTamponAc(this);
            CiftTamponAc(pnlUst);
            CiftTamponAc(lblBaslik);
            CiftTamponAc(lblAltBaslik);
            CiftTamponAc(lblOzetRozet);
            CiftTamponAc(pnlGovde);
            CiftTamponAc(pnlSekmeler);
            CiftTamponAc(pnlKursu);
            CiftTamponAc(pnlPodyum);
            CiftTamponAc(dgvKursu);
            CiftTamponAc(pnlRozetler);
            CiftTamponAc(pnlRozetUst);
            CiftTamponAc(pnlRozetIzgara);
            CiftTamponAc(pnlSozluk);
            CiftTamponAc(dgvSozluk);
            CiftTamponAc(pnlKurallar);
            CiftTamponAc(pnlKurallarIcerik);

            pnlUst.Paint += PnlUst_Paint;
            lblBaslik.Paint += delegate (object s, PaintEventArgs e) { UstBarLabelCiz(e.Graphics, lblBaslik, true); };
            lblAltBaslik.Paint += delegate (object s, PaintEventArgs e) { UstBarLabelCiz(e.Graphics, lblAltBaslik, false); };
            lblOzetRozet.Paint += LblOzetRozet_Paint;

            UstCamButonStilVer(btnYenile);
            UstBeyazButonStilVer(btnKapat);
            btnYenile.Click += delegate { TumVerileriYenile(); };
            btnKapat.Click += delegate { this.Close(); };

            pnlGovde.Paint += PnlGovde_Paint;
            pnlSekmeler.Paint += PnlSekmeler_Paint;

            SekmeButonStilVer(btnTabKursu, 0);
            SekmeButonStilVer(btnTabRozet, 1);
            SekmeButonStilVer(btnTabSozluk, 2);
            SekmeButonStilVer(btnTabKurallar, 3);

            btnTabKursu.Click += delegate { SekmeSec(0); };
            btnTabRozet.Click += delegate { SekmeSec(1); };
            btnTabSozluk.Click += delegate { SekmeSec(2); };
            btnTabKurallar.Click += delegate { SekmeSec(3); };

            // Sekme 1: Kürsü
            pnlKursu.Paint += PnlKursu_Paint;
            pnlPodyum.Paint += PnlPodyum_Paint;
            cmbKursuSeviye.DrawItem += ComboRenkli_DrawItem;
            cmbKursuSeviye.SelectedIndexChanged += delegate { if (!_yukleniyor) KursuHesapla(); };

            // Sekme 2: Rozetler
            pnlRozetler.Paint += delegate (object s, PaintEventArgs e) { BeyazKartKabiCiz(e.Graphics, pnlRozetler.ClientRectangle, 18); };
            pnlRozetUst.Paint += PnlRozetUst_Paint;
            pnlRozetIzgara.Paint += PnlRozetIzgara_Paint;
            pnlRozetIzgara.MouseMove += PnlRozetIzgara_MouseMove;
            pnlRozetIzgara.MouseLeave += delegate { if (_hoverRozetIndex != -1) { _hoverRozetIndex = -1; pnlRozetIzgara.Invalidate(); } };

            // Sekme 3: Sözlük
            pnlSozluk.Paint += PnlSozluk_Paint;
            txtAra.TextChanged += delegate { if (!_yukleniyor) SozlukFiltreUygula(); };
            txtTurkce.KeyDown += delegate (object s, KeyEventArgs e) { if (e.KeyCode == Keys.Enter && !_okunusSutunuVar && !_kategoriSutunuVar) { e.SuppressKeyPress = true; BtnKelimeEkle_Click(s, e); } };

            AcikButonStilVer(btnSozlukDisaAktar, UstOrkide, Color.FromArgb(255, 244, 252), Color.FromArgb(245, 224, 255));
            AcikButonStilVer(btnKelimeSil, UstFusya, Color.FromArgb(255, 240, 247), Color.FromArgb(255, 214, 234));
            AnaCtaButonStilVer(btnKelimeEkle);

            btnSozlukDisaAktar.Click += BtnSozlukDisaAktar_Click;
            btnKelimeSil.Click += BtnKelimeSil_Click;
            btnKelimeEkle.Click += BtnKelimeEkle_Click;

            // Sekme 4: Kurallar
            pnlKurallar.Paint += delegate (object s, PaintEventArgs e) { BeyazKartKabiCiz(e.Graphics, pnlKurallar.ClientRectangle, 18); };
            pnlKurallarIcerik.Paint += PnlKurallarIcerik_Paint;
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
            YildizCiz(g, 382, 20, 5.4f * p1, Color.FromArgb(235, SimBeyaz), true);
            YildizCiz(g, 488, 52, 4.4f * p2, Color.FromArgb(220, SimLila), false);
            YildizCiz(g, 540, 20, 4.6f * p1, Color.FromArgb(225, SimBuz), false);
            YildizCiz(g, r.Width - 20, 18, 4.8f * p2, Color.FromArgb(225, SimLila), false);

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

        private void LblOzetRozet_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            KaliteAyarla(g);
            Rectangle pr = new Rectangle(-lblOzetRozet.Left, -lblOzetRozet.Top, pnlUst.Width, pnlUst.Height);
            using (LinearGradientBrush bg = UcRenkFirca(pr, UstMor, UstOrkide, UstFusya, 0f))
            {
                g.FillRectangle(bg, lblOzetRozet.ClientRectangle);
            }

            Rectangle hap = new Rectangle(0, 0, lblOzetRozet.Width - 1, lblOzetRozet.Height - 1);
            using (GraphicsPath gp = YuvarlakYol(hap, 17))
            using (SolidBrush sb = new SolidBrush(Color.FromArgb(58, 255, 255, 255)))
            using (Pen p = new Pen(Color.FromArgb(182, 255, 255, 255), 1.2f))
            {
                g.FillPath(sb, gp);
                g.DrawPath(p, gp);
            }

            YildizCiz(g, 16, hap.Height / 2f, 5f, AltinSim, true);
            TextRenderer.DrawText(g, lblOzetRozet.Text, lblOzetRozet.Font,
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
            KartGolgesiCiz(g, pnlKursu, 18);
        }

        private void PnlSekmeler_Paint(object sender, PaintEventArgs e)
        {
            BeyazKartKabiCiz(e.Graphics, pnlSekmeler.ClientRectangle, 16);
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

        // --- SEKME 1 ÇİZİMLERİ (KÜRSÜ) ---
        private void PnlKursu_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            BeyazKartKabiCiz(g, pnlKursu.ClientRectangle, 18);

            using (Font fl = new Font("Segoe UI", 9.2F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, "Seviye Filtresi:", fl, new Rectangle(18, 17, 102, 26), YaziMurdum,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }

            Rectangle cr = Rectangle.Inflate(cmbKursuSeviye.Bounds, 2, 2);
            using (GraphicsPath cp = YuvarlakYol(cr, 8))
            using (Pen p = new Pen(CtaOrkide, 1.3f))
            {
                g.DrawPath(p, cp);
            }
        }

        private void PnlPodyum_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            KaliteAyarla(g);
            Rectangle r = pnlPodyum.ClientRectangle;
            if (r.Width <= 4 || r.Height <= 4) return;

            using (SolidBrush dis = new SolidBrush(InciBeyaz)) g.FillRectangle(dis, r);

            Rectangle pr = new Rectangle(0, 0, r.Width - 1, r.Height - 1);
            using (GraphicsPath gp = YuvarlakYol(pr, 16))
            {
                using (LinearGradientBrush bg = UcRenkFirca(pr,
                    Color.FromArgb(255, 236, 248), Color.FromArgb(248, 230, 255), Color.FromArgb(255, 232, 246), 15f))
                {
                    g.FillPath(bg, gp);
                }
                using (Pen bp = new Pen(KenarOrkide, 1.3f)) g.DrawPath(bp, gp);
            }

            float p1 = 0.65f + 0.35f * (float)Math.Sin(_pariltiFaz);
            float p2 = 0.65f + 0.35f * (float)Math.Sin(_pariltiFaz + 2.2f);
            YildizCiz(g, 38, 30, 6f * p1, CtaPembe, true);
            YildizCiz(g, 82, 54, 4.2f * p2, CtaOrkide, false);
            YildizCiz(g, r.Width - 40, 32, 6f * p2, CtaOrkide, true);
            YildizCiz(g, r.Width - 88, 56, 4.2f * p1, CtaPembe, false);

            LiderKaydi birinci = _liderler.Count >= 1 ? _liderler[0] : null;
            LiderKaydi ikinci = _liderler.Count >= 2 ? _liderler[1] : null;
            LiderKaydi ucuncu = _liderler.Count >= 3 ? _liderler[2] : null;

            int tabanY = r.Height - 6;
            int startX = (r.Width - (248 + 20 + 278 + 20 + 248)) / 2;

            // 2. Sıra (Sol)
            KürsüBlokCiz(g, startX, tabanY, 248, 80, "2", ikinci,
                Color.FromArgb(168, 85, 247), UstOrkide, GumusSim);

            // 1. Sıra (Orta)
            KürsüBlokCiz(g, startX + 268, tabanY, 278, 108, "1", birinci,
                CtaPembe, UstFusya, AltinSim);

            // 3. Sıra (Sağ)
            KürsüBlokCiz(g, startX + 566, tabanY, 248, 62, "3", ucuncu,
                Color.FromArgb(244, 114, 182), UstMor, Color.FromArgb(255, 224, 244));
        }

        private void KürsüBlokCiz(Graphics g, int x, int tabanY, int w, int h, string sira, LiderKaydi kayit, Color c1, Color c2, Color rozetRenk)
        {
            Rectangle br = new Rectangle(x, tabanY - h, w, h);
            using (GraphicsPath gp = YuvarlakYol(br, 14))
            using (LinearGradientBrush gb = new LinearGradientBrush(br, c1, c2, LinearGradientMode.Vertical))
            {
                g.FillPath(gb, gp);
                using (Pen p = new Pen(Color.FromArgb(220, 255, 255, 255), 1.6f)) g.DrawPath(p, gp);
            }

            // Üst parlak cam
            Rectangle cam = new Rectangle(br.X + 4, br.Y + 3, br.Width - 8, br.Height / 3);
            using (GraphicsPath cp = YuvarlakYol(cam, 10))
            using (SolidBrush cb = new SolidBrush(Color.FromArgb(46, 255, 255, 255)))
            {
                g.FillPath(cb, cp);
            }

            // Sıra numarası rozeti
            using (Font fs = new Font("Segoe UI", sira == "1" ? 26F : 20F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, sira + ".", fs, new Rectangle(br.X, br.Y + 4, br.Width, br.Height - 28),
                    Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }

            // Alt puan etiketi
            using (Font fp = new Font("Segoe UI", sira == "1" ? 10.5F : 9.4F, FontStyle.Bold))
            {
                string puanStr = kayit != null ? $"{kayit.EnIyiPuan} Puan  •  {SureMetni(kayit.SureSaniye)}" : "—";
                TextRenderer.DrawText(g, puanStr, fp, new Rectangle(br.X + 6, br.Bottom - 26, br.Width - 12, 22),
                    Color.FromArgb(255, 240, 250), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }

            // Oyuncu adı & yıldız / taç kürsünün üstünde
            string oyuncu = kayit != null ? kayit.KullaniciAdi : "Henüz Boş";
            int yUst = br.Y - 34;

            if (sira == "1")
            {
                TacCiz(g, br.X + br.Width / 2f, yUst - 10, 20f, rozetRenk);
            }
            else
            {
                YildizCiz(g, br.X + br.Width / 2f, yUst - 6, 7.5f, rozetRenk, true);
            }

            using (Font fo = new Font("Segoe UI", sira == "1" ? 11.2F : 9.8F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, oyuncu, fo, new Rectangle(x - 4, yUst + 6, w + 8, 24),
                    kayit != null ? YaziMurdum : YaziSoluk,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            }
        }

        // --- SEKME 2 ÇİZİMLERİ (ROZETLER) ---
        private void PnlRozetUst_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            KaliteAyarla(g);
            Rectangle r = pnlRozetUst.ClientRectangle;
            using (SolidBrush dis = new SolidBrush(InciBeyaz)) g.FillRectangle(dis, r);

            Rectangle kr = new Rectangle(0, 0, r.Width - 1, r.Height - 1);
            using (GraphicsPath gp = YuvarlakYol(kr, 15))
            {
                using (LinearGradientBrush gb = UcRenkFirca(kr,
                    Color.FromArgb(255, 236, 248), Color.FromArgb(247, 228, 255), Color.FromArgb(255, 236, 248), 0f))
                {
                    g.FillPath(gb, gp);
                }
                using (Pen p = new Pen(KenarOrkide, 1.3f)) g.DrawPath(p, gp);
            }

            using (Font fb = new Font("Segoe UI", 12F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, $"{_kullaniciAdi} — Başarım Koleksiyonu: {_acilanRozetSayisi} / 8 Rozet",
                    fb, new Rectangle(22, 12, 620, 26), YaziMurdum,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            }

            using (Font fs = new Font("Segoe UI", 9.2F, FontStyle.Bold))
            {
                string sag = $"Toplam Oyun: {_oyuncuOyunSayisi}  •  Birikimli Puan: {_oyuncuToplamPuan}";
                TextRenderer.DrawText(g, sag, fs, new Rectangle(620, 14, 326, 22), UstOrkide,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }

            // İlerleme çubuğu
            Rectangle bar = new Rectangle(22, 46, r.Width - 44, 16);
            using (GraphicsPath bp = YuvarlakYol(bar, 8))
            using (SolidBrush bbg = new SolidBrush(Color.FromArgb(236, 206, 246)))
            {
                g.FillPath(bbg, bp);
            }

            float oran = _rozetler.Count > 0 ? (float)_acilanRozetSayisi / _rozetler.Count : 0f;
            if (oran > 0f)
            {
                int fw = Math.Max(18, (int)(bar.Width * oran));
                Rectangle dolu = new Rectangle(bar.X, bar.Y, fw, bar.Height);
                using (GraphicsPath dp = YuvarlakYol(dolu, 8))
                using (LinearGradientBrush gb = UcRenkFirca(dolu, CtaPembe, CtaOrkide, UstMor, 0f))
                {
                    g.FillPath(gb, dp);
                }
            }
        }

        private Rectangle RozetKartAlani(int i)
        {
            int cols = 4;
            int gap = 14;
            int w = (pnlRozetIzgara.Width - gap * (cols - 1)) / cols;
            int h = (pnlRozetIzgara.Height - gap) / 2;
            int col = i % cols;
            int row = i / cols;
            return new Rectangle(col * (w + gap), row * (h + gap), w, h);
        }

        private void PnlRozetIzgara_MouseMove(object sender, MouseEventArgs e)
        {
            int yeniHover = -1;
            for (int i = 0; i < _rozetler.Count; i++)
            {
                if (RozetKartAlani(i).Contains(e.Location))
                {
                    yeniHover = i;
                    break;
                }
            }
            if (yeniHover != _hoverRozetIndex)
            {
                _hoverRozetIndex = yeniHover;
                pnlRozetIzgara.Invalidate();
            }
        }

        private void PnlRozetIzgara_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            KaliteAyarla(g);
            using (SolidBrush dis = new SolidBrush(InciBeyaz)) g.FillRectangle(dis, pnlRozetIzgara.ClientRectangle);

            for (int i = 0; i < _rozetler.Count; i++)
            {
                RozetBilgisi rozet = _rozetler[i];
                Rectangle r = RozetKartAlani(i);
                Rectangle kr = new Rectangle(r.X, r.Y, r.Width - 1, r.Height - 1);
                bool hover = (_hoverRozetIndex == i);

                using (GraphicsPath gp = YuvarlakYol(kr, 16))
                {
                    if (rozet.Acildi)
                    {
                        using (LinearGradientBrush gb = UcRenkFirca(kr,
                            Color.FromArgb(255, 240, 250), Color.FromArgb(250, 236, 255), Color.White, 90f))
                        {
                            g.FillPath(gb, gp);
                        }
                    }
                    else
                    {
                        using (SolidBrush sb = new SolidBrush(hover ? Color.FromArgb(252, 246, 255) : Color.FromArgb(248, 244, 252)))
                        {
                            g.FillPath(sb, gp);
                        }
                    }

                    g.SetClip(gp);
                    using (LinearGradientBrush ust = new LinearGradientBrush(
                        new Rectangle(kr.X, kr.Y, kr.Width, 5),
                        rozet.Acildi ? rozet.Renk1 : Color.FromArgb(216, 198, 226),
                        rozet.Acildi ? rozet.Renk2 : Color.FromArgb(202, 184, 214),
                        LinearGradientMode.Horizontal))
                    {
                        g.FillRectangle(ust, kr.X, kr.Y, kr.Width, 5);
                    }
                    g.ResetClip();

                    using (Pen pen = new Pen(rozet.Acildi ? (hover ? UstFusya : CtaOrkide) : Color.FromArgb(224, 204, 234),
                        hover ? 2f : 1.3f))
                    {
                        g.DrawPath(pen, gp);
                    }
                }

                // Durum rozeti (sağ üst)
                Rectangle pill = new Rectangle(kr.Right - 66, kr.Y + 12, 56, 18);
                using (GraphicsPath pp = YuvarlakYol(pill, 9))
                using (SolidBrush pb = new SolidBrush(rozet.Acildi ? CtaPembe : Color.FromArgb(214, 196, 226)))
                {
                    g.FillPath(pb, pp);
                }
                using (Font fp = new Font("Segoe UI", 6.5F, FontStyle.Bold))
                {
                    TextRenderer.DrawText(g, rozet.Acildi ? "AÇILDI" : "KİLİTLİ", fp, pill,
                        rozet.Acildi ? Color.White : Color.FromArgb(118, 86, 134),
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                }

                // Emblem dairesi
                float cx = kr.X + kr.Width / 2f;
                float cy = kr.Y + 58f;
                float er = 26f;
                RectangleF disc = new RectangleF(cx - er, cy - er, er * 2, er * 2);
                using (LinearGradientBrush db = new LinearGradientBrush(disc,
                    rozet.Acildi ? rozet.Renk1 : Color.FromArgb(222, 208, 230),
                    rozet.Acildi ? rozet.Renk2 : Color.FromArgb(198, 182, 208),
                    LinearGradientMode.ForwardDiagonal))
                {
                    g.FillEllipse(db, disc);
                }
                using (Pen dp = new Pen(rozet.Acildi ? Color.White : Color.FromArgb(240, 232, 245), 2f))
                {
                    g.DrawEllipse(dp, disc);
                }

                RozetSembolCiz(g, rozet.Sembol, cx, cy, rozet.Acildi ? Color.White : Color.FromArgb(245, 240, 248));
                if (rozet.Acildi)
                {
                    YildizCiz(g, cx + 22, cy - 18, 4.6f, AltinSim, false);
                }

                using (Font ft = new Font("Segoe UI", 10.2F, FontStyle.Bold))
                {
                    TextRenderer.DrawText(g, rozet.Baslik, ft, new Rectangle(kr.X + 8, kr.Y + 94, kr.Width - 16, 24),
                        rozet.Acildi ? YaziMurdum : Color.FromArgb(128, 96, 142),
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
                }

                using (Font fc = new Font("Segoe UI", 8.1F, FontStyle.Regular))
                {
                    TextRenderer.DrawText(g, rozet.Kosul, fc, new Rectangle(kr.X + 12, kr.Y + 120, kr.Width - 24, 38),
                        YaziSoluk,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl);
                }

                // Alt ilerleme çubuğu
                Rectangle bar = new Rectangle(kr.X + 18, kr.Bottom - 36, kr.Width - 36, 8);
                using (GraphicsPath bp = YuvarlakYol(bar, 4))
                using (SolidBrush bbg = new SolidBrush(Color.FromArgb(234, 212, 242)))
                {
                    g.FillPath(bbg, bp);
                }
                if (rozet.IlerlemeOrani > 0f)
                {
                    int fw = Math.Max(8, (int)(bar.Width * rozet.IlerlemeOrani));
                    Rectangle dolu = new Rectangle(bar.X, bar.Y, fw, bar.Height);
                    using (GraphicsPath dp = YuvarlakYol(dolu, 4))
                    using (LinearGradientBrush gb = new LinearGradientBrush(dolu, rozet.Renk1, rozet.Renk2, LinearGradientMode.Horizontal))
                    {
                        g.FillPath(gb, dp);
                    }
                }

                using (Font fi = new Font("Segoe UI", 7.8F, FontStyle.Bold))
                {
                    TextRenderer.DrawText(g, rozet.IlerlemeMetni, fi, new Rectangle(kr.X + 10, kr.Bottom - 24, kr.Width - 20, 18),
                        rozet.Acildi ? UstFusya : YaziSoluk,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                }
            }
        }

        private static void RozetSembolCiz(Graphics g, string sembol, float cx, float cy, Color renk)
        {
            switch (sembol)
            {
                case "tac":
                    TacCiz(g, cx, cy + 2, 13f, renk);
                    break;
                case "elmas":
                    PointF[] elmas = new PointF[]
                    {
                        new PointF(cx, cy - 12),
                        new PointF(cx + 11, cy),
                        new PointF(cx, cy + 12),
                        new PointF(cx - 11, cy)
                    };
                    using (SolidBrush b = new SolidBrush(renk)) g.FillPolygon(b, elmas);
                    break;
                case "simsek":
                    PointF[] simsek = new PointF[]
                    {
                        new PointF(cx + 2, cy - 12),
                        new PointF(cx - 7, cy + 1),
                        new PointF(cx - 1, cy + 1),
                        new PointF(cx - 3, cy + 12),
                        new PointF(cx + 7, cy - 1),
                        new PointF(cx + 1, cy - 1)
                    };
                    using (SolidBrush b = new SolidBrush(renk)) g.FillPolygon(b, simsek);
                    break;
                case "kalp":
                    using (GraphicsPath kp = new GraphicsPath())
                    {
                        kp.AddBezier(cx, cy + 10, cx - 15, cy + 1, cx - 14, cy - 12, cx, cy - 5);
                        kp.AddBezier(cx, cy - 5, cx + 14, cy - 12, cx + 15, cy + 1, cx, cy + 10);
                        kp.CloseFigure();
                        using (SolidBrush b = new SolidBrush(renk)) g.FillPath(b, kp);
                    }
                    break;
                default:
                    YildizCiz(g, cx, cy, 12.5f, renk, false);
                    break;
            }
        }

        // --- SEKME 3 ÇİZİMLERİ (SÖZLÜK) ---
        private void PnlSozluk_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            BeyazKartKabiCiz(g, pnlSozluk.ClientRectangle, 18);

            // Ekleme bandı arka planı
            Rectangle ekleKutusu = new Rectangle(16, 72, 968, 68);
            using (GraphicsPath ep = YuvarlakYol(ekleKutusu, 14))
            using (SolidBrush eb = new SolidBrush(Color.FromArgb(255, 240, 250)))
            using (Pen epen = new Pen(KenarOrkide, 1.2f))
            {
                g.FillPath(eb, ep);
                g.DrawPath(epen, ep);
            }

            using (Font fe = new Font("Segoe UI", 7.8F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, "Sözlükte Ara (Korece / Türkçe / Okunuş)", fe, new Rectangle(18, 12, 280, 16), YaziSoluk,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

                TextRenderer.DrawText(g, "Korece Kelime *", fe, new Rectangle(txtKorece.Left, 80, txtKorece.Width, 16), YaziSoluk,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                TextRenderer.DrawText(g, "Türkçe Anlamı *", fe, new Rectangle(txtTurkce.Left, 80, txtTurkce.Width, 16), YaziSoluk,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

                if (txtOkunus.Visible)
                {
                    TextRenderer.DrawText(g, "Okunuş (İsteğe bağlı)", fe, new Rectangle(txtOkunus.Left, 80, txtOkunus.Width, 16), YaziSoluk,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                }
                if (txtKategori.Visible)
                {
                    TextRenderer.DrawText(g, "Kategori (İsteğe bağlı)", fe, new Rectangle(txtKategori.Left, 80, txtKategori.Width, 16), YaziSoluk,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                }
            }

            GirisKutusuCiz(g, txtAra);
            GirisKutusuCiz(g, txtKorece);
            GirisKutusuCiz(g, txtTurkce);
            if (txtOkunus.Visible) GirisKutusuCiz(g, txtOkunus);
            if (txtKategori.Visible) GirisKutusuCiz(g, txtKategori);
        }

        private static void GirisKutusuCiz(Graphics g, TextBox txt)
        {
            Rectangle cr = new Rectangle(txt.Left - 8, txt.Top - 6, txt.Width + 16, txt.Height + 12);
            using (GraphicsPath gp = YuvarlakYol(cr, 9))
            using (SolidBrush sb = new SolidBrush(Color.FromArgb(255, 247, 253)))
            using (Pen pen = new Pen(CtaOrkide, 1.3f))
            {
                g.FillPath(sb, gp);
                g.DrawPath(pen, gp);
            }
        }

        // --- SEKME 4 ÇİZİMLERİ (KURALLAR & REHBER) ---
        private void PnlKurallarIcerik_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            KaliteAyarla(g);
            using (SolidBrush dis = new SolidBrush(InciBeyaz)) g.FillRectangle(dis, pnlKurallarIcerik.ClientRectangle);

            int w = 476;
            int hTop = 248;
            int hBot = 250;
            int gap = 16;

            Rectangle k1 = new Rectangle(0, 0, w, hTop);
            Rectangle k2 = new Rectangle(w + gap, 0, w, hTop);
            Rectangle k3 = new Rectangle(0, hTop + gap, w, hBot);
            Rectangle k4 = new Rectangle(w + gap, hTop + gap, w, hBot);

            // Kart 1: Seviyeler & Puanlama
            RehberKartKabi(g, k1, "Oyun Seviyeleri & Puanlama", CtaPembe, CtaOrkide);
            string[,] seviyeler = {
                { "Seviye 1 - Kolay", "3x2 (3 çift)", "+10 Puan", "-1 Puan" },
                { "Seviye 2 - Orta", "3x4 (6 çift)", "+15 Puan", "-2 Puan" },
                { "Seviye 3 - Zor", "4x4 (8 çift)", "+20 Puan", "-2 Puan" },
                { "Seviye 4 - Uzman", "6x4 (12 çift)", "+30 Puan", "-3 Puan" }
            };
            int ry = k1.Y + 52;
            for (int i = 0; i < 4; i++)
            {
                Rectangle satir = new Rectangle(k1.X + 16, ry, k1.Width - 32, 32);
                using (GraphicsPath sp = YuvarlakYol(satir, 8))
                using (SolidBrush sb = new SolidBrush(i % 2 == 0 ? Color.FromArgb(255, 240, 250) : Color.FromArgb(248, 238, 255)))
                {
                    g.FillPath(sb, sp);
                }
                using (Font f = new Font("Segoe UI", 8.9F, FontStyle.Bold))
                {
                    TextRenderer.DrawText(g, seviyeler[i, 0], f, new Rectangle(satir.X + 10, satir.Y, 152, satir.Height), YaziMurdum, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
                    TextRenderer.DrawText(g, seviyeler[i, 1], f, new Rectangle(satir.X + 164, satir.Y, 96, satir.Height), YaziSoluk, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
                    TextRenderer.DrawText(g, seviyeler[i, 2], f, new Rectangle(satir.X + 266, satir.Y, 84, satir.Height), UstOrkide, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                    TextRenderer.DrawText(g, seviyeler[i, 3], f, new Rectangle(satir.X + 354, satir.Y, 80, satir.Height), UstFusya, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
                ry += 38;
            }
            Rectangle komboBox = new Rectangle(k1.X + 16, k1.Bottom - 40, k1.Width - 32, 26);
            using (GraphicsPath kp = YuvarlakYol(komboBox, 8))
            using (SolidBrush kb = new SolidBrush(Color.FromArgb(243, 214, 255)))
            {
                g.FillPath(kb, kp);
            }
            using (Font fk = new Font("Segoe UI", 8.4F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, "Kombo Bonusu: Ardışık her ek doğru eşleşmede +5 bonus puan!", fk, komboBox, UstMor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }

            // Kart 2: Jokerler
            RehberKartKabi(g, k2, "Oyun İçi Jokerler (Mağaza)", UstOrkide, UstMor);
            RehberMaddesi(g, k2.X + 16, k2.Y + 56, k2.Width - 32, 54, "Süre Dondurucu", "80 Puan", "Oyun süresini 10 saniye boyunca durdurur, rahatça eşleştirme yapmanı sağlar.", CtaPembe);
            RehberMaddesi(g, k2.X + 16, k2.Y + 118, k2.Width - 32, 54, "Simli Dikiz", "120 Puan", "Tüm kapalı kartları 2.5 saniye boyunca geçici olarak görünür hâle getirir.", CtaOrkide);
            RehberMaddesi(g, k2.X + 16, k2.Y + 180, k2.Width - 32, 54, "Hata Kalkanı", "150 Puan", "Bir sonraki yanlış eşleşmede puan cezasını ve kombo sıfırlamasını engeller.", UstMor);

            // Kart 3: Şans Kutuları & Koleksiyon
            RehberKartKabi(g, k3, "Şans Kutuları & Koleksiyon", CtaPembe, UstFusya);
            RehberMaddesi(g, k3.X + 16, k3.Y + 56, k3.Width - 32, 50, "Gül Kutusu", "50 Puan", "Başlangıç seviyesi şans kutusu; 16 Kore kültürü kartından biri çıkar.", Color.FromArgb(244, 114, 182));
            RehberMaddesi(g, k3.X + 16, k3.Y + 114, k3.Width - 32, 50, "Orkide Simli Kutu", "150 Puan", "Nadir ve destansı Kore kültürü koleksiyon kartları için artırılmış şans.", CtaOrkide);
            RehberMaddesi(g, k3.X + 16, k3.Y + 172, k3.Width - 32, 50, "Elmas Işıltılı Kutu", "350 Puan", "En yüksek nadirlik oranlarıyla efsanevi kart avı için özel simli kutu.", UstMor);

            // Kart 4: Kart Temaları & İpuçları
            RehberKartKabi(g, k4, "Kart Arkası Temaları & İpuçları", UstMor, CtaPembe);
            TemaOnizlemeSatiri(g, k4.X + 16, k4.Y + 54, k4.Width - 32, "orkide", "Canlı Orkide", "Ücretsiz", Color.FromArgb(255, 20, 147), Color.FromArgb(168, 36, 230));
            TemaOnizlemeSatiri(g, k4.X + 16, k4.Y + 96, k4.Width - 32, "galaksi", "Gece Galaksisi", "200 Puan", Color.FromArgb(59, 7, 100), Color.FromArgb(147, 51, 234));
            TemaOnizlemeSatiri(g, k4.X + 16, k4.Y + 138, k4.Width - 32, "fusya", "Şeker Fuşya", "250 Puan", Color.FromArgb(230, 0, 126), Color.FromArgb(244, 114, 182));
            TemaOnizlemeSatiri(g, k4.X + 16, k4.Y + 180, k4.Width - 32, "gulaltin", "Gül Altın Sim", "400 Puan", Color.FromArgb(251, 191, 36), Color.FromArgb(236, 72, 153));
            using (Font fi = new Font("Segoe UI", 8F, FontStyle.Italic))
            {
                TextRenderer.DrawText(g, "İpucu: Kelime Sözlüğü'ne kendi eklediğin kelimeler oyunda da otomatik çıkar.", fi,
                    new Rectangle(k4.X + 16, k4.Bottom - 26, k4.Width - 32, 20), YaziSoluk,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        private void RehberKartKabi(Graphics g, Rectangle r, string baslik, Color c1, Color c2)
        {
            using (GraphicsPath gp = YuvarlakYol(r, 16))
            {
                using (SolidBrush sb = new SolidBrush(Color.FromArgb(255, 250, 254))) g.FillPath(sb, gp);
                g.SetClip(gp);
                using (LinearGradientBrush ust = new LinearGradientBrush(new Rectangle(r.X, r.Y, r.Width, 5), c1, c2, LinearGradientMode.Horizontal))
                {
                    g.FillRectangle(ust, r.X, r.Y, r.Width, 5);
                }
                g.ResetClip();
                using (Pen p = new Pen(KenarOrkide, 1.3f)) g.DrawPath(p, gp);
            }

            YildizCiz(g, r.X + 22, r.Y + 28, 5.2f, c1, true);
            using (Font fb = new Font("Segoe UI", 11F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, baslik, fb, new Rectangle(r.X + 34, r.Y + 14, r.Width - 48, 28), YaziMurdum,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
        }

        private static void RehberMaddesi(Graphics g, int x, int y, int w, int h, string baslik, string fiyat, string aciklama, Color vurgu)
        {
            Rectangle r = new Rectangle(x, y, w, h);
            using (GraphicsPath gp = YuvarlakYol(r, 10))
            using (SolidBrush sb = new SolidBrush(Color.White))
            using (Pen p = new Pen(Color.FromArgb(236, 204, 246), 1.1f))
            {
                g.FillPath(sb, gp);
                g.DrawPath(p, gp);
            }

            using (Font fb = new Font("Segoe UI", 9.3F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, baslik, fb, new Rectangle(x + 12, y + 6, 250, 20), YaziMurdum, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            }

            Rectangle pill = new Rectangle(x + w - 92, y + 6, 80, 18);
            using (GraphicsPath pp = YuvarlakYol(pill, 9))
            using (SolidBrush pb = new SolidBrush(vurgu))
            {
                g.FillPath(pb, pp);
            }
            using (Font ff = new Font("Segoe UI", 7.4F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, fiyat, ff, pill, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }

            using (Font fa = new Font("Segoe UI", 7.9F, FontStyle.Regular))
            {
                TextRenderer.DrawText(g, aciklama, fa, new Rectangle(x + 12, y + 26, w - 24, h - 30), YaziSoluk,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl);
            }
        }

        private static void TemaOnizlemeSatiri(Graphics g, int x, int y, int w, string kod, string ad, string fiyat, Color fallback1, Color fallback2)
        {
            Color c1 = fallback1;
            Color c2 = fallback2;
            try
            {
                Veritabani.TemaTanimi t = Veritabani.TemaBilgisiGetir(kod);
                if (t != null)
                {
                    c1 = t.Renk1;
                    c2 = t.Renk2;
                }
            }
            catch
            {
                // Yedek renkler kullanılır
            }

            Rectangle r = new Rectangle(x, y, w, 34);
            using (GraphicsPath gp = YuvarlakYol(r, 9))
            using (SolidBrush sb = new SolidBrush(Color.White))
            using (Pen p = new Pen(Color.FromArgb(236, 204, 246), 1.1f))
            {
                g.FillPath(sb, gp);
                g.DrawPath(p, gp);
            }

            Rectangle sw = new Rectangle(x + 10, y + 7, 30, 20);
            using (GraphicsPath sp = YuvarlakYol(sw, 6))
            using (LinearGradientBrush sb = new LinearGradientBrush(sw, c1, c2, LinearGradientMode.ForwardDiagonal))
            {
                g.FillPath(sb, sp);
            }

            using (Font fa = new Font("Segoe UI", 9.1F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, ad, fa, new Rectangle(x + 50, y, 250, 34), YaziMurdum, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            }
            using (Font ff = new Font("Segoe UI", 8.5F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, fiyat, ff, new Rectangle(x + w - 110, y, 98, 34), UstOrkide, TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
            }
        }

        // ==================== BUTON & COMBO STİLLERİ ====================
        private void ComboRenkli_DrawItem(object sender, DrawItemEventArgs e)
        {
            ComboBox cmb = sender as ComboBox;
            if (cmb == null || e.Index < 0 || e.Index >= cmb.Items.Count) return;

            Graphics g = e.Graphics;
            KaliteAyarla(g);
            bool secili = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            if (secili)
            {
                using (LinearGradientBrush gb = UcRenkFirca(e.Bounds, CtaPembe, CtaOrkide, UstMor, 0f))
                {
                    g.FillRectangle(gb, e.Bounds);
                }
            }
            else
            {
                using (SolidBrush sb = new SolidBrush(Color.FromArgb(255, 247, 253)))
                {
                    g.FillRectangle(sb, e.Bounds);
                }
            }

            TextRenderer.DrawText(g, cmb.Items[e.Index].ToString(), cmb.Font,
                new Rectangle(e.Bounds.X + 8, e.Bounds.Y, e.Bounds.Width - 12, e.Bounds.Height),
                secili ? Color.White : YaziMurdum,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
        }

        private void AcikButonStilVer(Button btn, Color kenar, Color zemin1, Color zemin2)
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

                Rectangle br = new Rectangle(0, 0, cr.Width - 1, cr.Height - 1);
                using (GraphicsPath gp = YuvarlakYol(br, 11))
                using (SolidBrush sb = new SolidBrush(hover ? zemin2 : zemin1))
                using (Pen p = new Pen(kenar, hover ? 1.8f : 1.2f))
                {
                    g.FillPath(sb, gp);
                    g.DrawPath(p, gp);
                }

                TextRenderer.DrawText(g, btn.Text, btn.Font, br, btn.ForeColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            };
        }

        private void AnaCtaButonStilVer(Button btn)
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
                using (SolidBrush dis = new SolidBrush(Color.FromArgb(255, 240, 250))) g.FillRectangle(dis, cr);

                Rectangle br = new Rectangle(0, basili ? 1 : 0, cr.Width - 1, cr.Height - 2);
                using (GraphicsPath gp = YuvarlakYol(br, 12))
                {
                    using (LinearGradientBrush gb = UcRenkFirca(br,
                        hover ? Color.FromArgb(255, 77, 174) : CtaPembe,
                        hover ? Color.FromArgb(192, 68, 248) : CtaOrkide,
                        hover ? Color.FromArgb(139, 47, 201) : CtaMor, 0f))
                    {
                        g.FillPath(gb, gp);
                    }
                    using (Pen p = new Pen(hover ? Color.White : Color.FromArgb(245, 196, 250), 1.2f)) g.DrawPath(p, gp);
                }

                TextRenderer.DrawText(g, btn.Text, btn.Font, br, Color.White,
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

        // ==================== YARDIMCI METOTLAR ====================
        private static int GuvenliInt(SQLiteDataReader dr, int idx)
        {
            if (dr.IsDBNull(idx)) return 0;
            int val;
            return int.TryParse(Convert.ToString(dr.GetValue(idx)), out val) ? val : 0;
        }

        private static int SeviyeNoCoz(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin)) return 1;
            string s = metin.ToLowerInvariant();
            if (s.Contains("6x4") || s.Contains("4x6") || s.Contains("uzman") || s.Contains("seviye 4") || s == "4") return 4;
            if (s.Contains("4x4") || s.Contains("zor") || s.Contains("seviye 3") || s == "3") return 3;
            if (s.Contains("3x4") || s.Contains("4x3") || s.Contains("orta") || s.Contains("seviye 2") || s == "2") return 2;
            return 1;
        }

        private static int SeviyeCiftSayisi(int seviyeNo)
        {
            switch (seviyeNo)
            {
                case 2: return 6;
                case 3: return 8;
                case 4: return 12;
                default: return 3;
            }
        }

        private static int SeviyeHizSiniri(int seviyeNo)
        {
            switch (seviyeNo)
            {
                case 2: return 45;
                case 3: return 70;
                case 4: return 120;
                default: return 20;
            }
        }

        private static string SureMetni(int saniye)
        {
            TimeSpan ts = TimeSpan.FromSeconds(Math.Max(0, saniye));
            return $"{(int)ts.TotalMinutes:00}:{ts.Seconds:00}";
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

        private static void TacCiz(Graphics g, float cx, float cy, float genislik, Color renk)
        {
            float w = genislik;
            float h = genislik * 0.65f;
            PointF[] noktalar = new PointF[]
            {
                new PointF(cx - w, cy + h * 0.55f),
                new PointF(cx - w * 0.9f, cy - h * 0.45f),
                new PointF(cx - w * 0.35f, cy + h * 0.05f),
                new PointF(cx, cy - h * 0.72f),
                new PointF(cx + w * 0.35f, cy + h * 0.05f),
                new PointF(cx + w * 0.9f, cy - h * 0.45f),
                new PointF(cx + w, cy + h * 0.55f)
            };
            using (SolidBrush b = new SolidBrush(renk)) g.FillPolygon(b, noktalar);
            using (Pen p = new Pen(Color.FromArgb(190, UstMor), 1f)) g.DrawPolygon(p, noktalar);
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