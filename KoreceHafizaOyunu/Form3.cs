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
    public partial class Form3 : Form
    {
        // ==================== CANLI RENK PALETİ (Vivid Orchid & Hot Rose) ====================
        private static readonly Color UstMor = Color.FromArgb(91, 10, 145);          // #5B0A91
        private static readonly Color UstOrkide = Color.FromArgb(147, 51, 234);      // #9333EA
        private static readonly Color UstFusya = Color.FromArgb(230, 0, 126);        // #E6007E

        private static readonly Color CtaPembe = Color.FromArgb(255, 20, 147);       // #FF1493
        private static readonly Color CtaOrkide = Color.FromArgb(168, 36, 230);      // #A824E6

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

        // ==================== OYUN DURUM DEĞİŞKENLERİ ====================
        private readonly string _kullaniciAdi;
        private readonly int _seviyeNo;
        private string _seviyeAdi;
        private int _satir = 2;
        private int _sutun = 3;
        private int _toplamCift = 3;
        private int _dogruPuani = 10;
        private int _yanlisCezasi = 1;
        private float _kartFontKorece = 24f;
        private float _kartFontTurkce = 15f;

        private Veritabani.OyuncuEnvanterBilgisi _envanter = new Veritabani.OyuncuEnvanterBilgisi { SeciliTema = "orkide" };
        private Veritabani.TemaTanimi _aktifTema;

        private readonly List<KartBilgisi> _kartlar = new List<KartBilgisi>();
        private readonly Random _rnd = new Random();

        private KartBilgisi _ilkKart = null;
        private KartBilgisi _ikinciKart = null;

        private int _puan = 0;
        private int _hamleSayisi = 0;
        private int _gecenSaniye = 0;
        private int _eslesenCift = 0;
        private int _kombo = 0;
        private int _maxKombo = 0;

        private int _kalanDonmaSaniye = 0;
        private bool _kalkanAktif = false;
        private bool _dikizAktif = false;
        private bool _tiklamaKilitli = false;
        private bool _oyunBitti = false;
        private bool _onayliKapanis = false;
        private string _durumMesaji = "Eşleri bulmak için bir karta dokun!";

        // ==================== ÖN İZLEME & "OYUN BAŞLIYOR!" DURUMLARI ====================
        private Timer _onizlemeTimer;
        private Timer _basliyorTimer;
        private int _kalanOnizlemeSaniye = 0;
        private bool _onizlemeAktif = false;
        private bool _basliyorAktif = false;
        private Panel _pnlBasliyor;

        private Timer _pariltiTimer;
        private float _pariltiFaz = 0f;

        // ==================== OKUNUŞ & GÖRSEL SÖZLÜĞÜ ====================
        private static readonly CultureInfo TrKultur = new CultureInfo("tr-TR");
        private static readonly string[] HangulCho = { "g", "kk", "n", "d", "tt", "r", "m", "b", "pp", "s", "ss", "", "j", "jj", "ch", "k", "t", "p", "h" };
        private static readonly string[] HangulJung = { "a", "ae", "ya", "yae", "eo", "e", "yeo", "ye", "o", "wa", "wae", "oe", "yo", "u", "wo", "we", "wi", "yu", "eu", "ui", "i" };
        private static readonly string[] HangulJong = { "", "k", "k", "k", "n", "n", "n", "t", "l", "k", "m", "l", "l", "l", "p", "l", "m", "p", "p", "t", "t", "ng", "t", "t", "k", "t", "p", "t" };

        private sealed class KelimeGorselBilgi
        {
            public string Okunus { get; set; }
            public string Emoji { get; set; }
            public string IkonKodu { get; set; }
            public Color IkonRenk { get; set; }
        }

        private static Dictionary<string, KelimeGorselBilgi> _koreceSozluk;
        private static Dictionary<string, KelimeGorselBilgi> _turkceSozluk;
        private readonly Dictionary<string, Image> _resimOnbellek = new Dictionary<string, Image>(StringComparer.OrdinalIgnoreCase);

        private sealed class KartBilgisi
        {
            public int CiftId { get; set; }
            public string Metin { get; set; }
            public bool KoreceMi { get; set; }
            public string Okunus { get; set; }
            public string Emoji { get; set; }
            public string IkonKodu { get; set; }
            public Color IkonRenk { get; set; }
            public string TurkceAnahtar { get; set; }
            public bool OnizlemeAcik { get; set; }
            public bool Acik { get; set; }
            public bool Eslesti { get; set; }
            public bool Hatali { get; set; }
            public bool DikizAcik { get; set; }
            public bool Hover { get; set; }
            public Button Buton { get; set; }
        }

        private static readonly string[,] YedekKelimeler = new string[,]
        {
            { "안녕하세요", "Merhaba" },
            { "감사합니다", "Teşekkürler" },
            { "사랑", "Aşk" },
            { "친구", "Arkadaş" },
            { "학교", "Okul" },
            { "물", "Su" },
            { "밥", "Pilav" },
            { "고양이", "Kedi" },
            { "강아지", "Köpek" },
            { "하늘", "Gökyüzü" },
            { "별", "Yıldız" },
            { "꽃", "Çiçek" },
            { "책", "Kitap" },
            { "음악", "Müzik" },
            { "행복", "Mutluluk" },
            { "꿈", "Rüya" },
            { "바다", "Deniz" },
            { "커피", "Kahve" },
            { "우유", "Süt" },
            { "시간", "Zaman" }
        };

        public Form3() : this("Misafir", 1)
        {
        }

        public Form3(string kullaniciAdi, int secilenSeviye)
        {
            _kullaniciAdi = string.IsNullOrWhiteSpace(kullaniciAdi) ? "Misafir" : kullaniciAdi.Trim();
            _seviyeNo = Math.Max(1, Math.Min(4, secilenSeviye));

            InitializeComponent();
            SeviyeAyarla(_seviyeNo);
            StilVeOlaylariBagla();

            this.Load += Form3_Load;
            this.Resize += delegate { if (_basliyorAktif) BasliyorPaneliOrtala(); };
            this.FormClosing += Form3_FormClosing;
            this.FormClosed += Form3_FormClosed;
        }

        private void SeviyeAyarla(int seviye)
        {
            switch (seviye)
            {
                case 2:
                    _satir = 3; _sutun = 4;
                    _dogruPuani = 15; _yanlisCezasi = 2;
                    _kartFontKorece = 18f; _kartFontTurkce = 12.5f;
                    _seviyeAdi = "Seviye 2 - Orta (3x4)";
                    break;
                case 3:
                    _satir = 4; _sutun = 4;
                    _dogruPuani = 20; _yanlisCezasi = 2;
                    _kartFontKorece = 15.5f; _kartFontTurkce = 11f;
                    _seviyeAdi = "Seviye 3 - Zor (4x4)";
                    break;
                case 4:
                    _satir = 4; _sutun = 6;
                    _dogruPuani = 30; _yanlisCezasi = 3;
                    _kartFontKorece = 13f; _kartFontTurkce = 9.6f;
                    _seviyeAdi = "Seviye 4 - Uzman (6x4)";
                    break;
                default:
                    _satir = 2; _sutun = 3;
                    _dogruPuani = 10; _yanlisCezasi = 1;
                    _kartFontKorece = 24f; _kartFontTurkce = 14.5f;
                    _seviyeAdi = "Seviye 1 - Kolay (3x2)";
                    break;
            }

            try
            {
                if (Veritabani.TumSeviyeler != null && Veritabani.TumSeviyeler.Length >= seviye)
                {
                    string ad = Convert.ToString(Veritabani.TumSeviyeler[seviye - 1]);
                    if (!string.IsNullOrWhiteSpace(ad)) _seviyeAdi = ad;
                }
            }
            catch
            {
                // Varsayılan seviye adı kullanılır
            }

            _toplamCift = (_satir * _sutun) / 2;
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            if (this.DesignMode) return;

            this.Text = $"Korece Hafıza Oyunu - {_seviyeAdi}";
            YeniOyunBaslat();

            _pariltiTimer = new Timer();
            _pariltiTimer.Interval = 95;
            _pariltiTimer.Tick += delegate
            {
                if (this.IsDisposed || !this.Visible) return;
                _pariltiFaz += 0.16f;
                pnlUst.Invalidate(new Rectangle(0, 0, pnlUst.Width, pnlUst.Height));
                if (_kalanDonmaSaniye > 0) lblSure.Invalidate();
            };
            _pariltiTimer.Start();
        }

        private void Form3_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!_onayliKapanis && !_oyunBitti && _hamleSayisi > 0)
            {
                DialogResult yanit = MesajFormu.Onay("Oyundan Çık",
                    "Devam eden oyun kaydedilmeden kapatılacak.\nAna menüye dönmek istiyor musun?");
                if (yanit != DialogResult.Yes)
                {
                    e.Cancel = true;
                }
            }
        }

        private void Form3_FormClosed(object sender, FormClosedEventArgs e)
        {
            timerOyun.Stop();
            timerEslesme.Stop();
            timerDikiz.Stop();

            if (_onizlemeTimer != null)
            {
                _onizlemeTimer.Stop();
                _onizlemeTimer.Dispose();
                _onizlemeTimer = null;
            }
            if (_basliyorTimer != null)
            {
                _basliyorTimer.Stop();
                _basliyorTimer.Dispose();
                _basliyorTimer = null;
            }
            if (_pariltiTimer != null)
            {
                _pariltiTimer.Stop();
                _pariltiTimer.Dispose();
                _pariltiTimer = null;
            }

            foreach (KeyValuePair<string, Image> kv in _resimOnbellek)
            {
                if (kv.Value != null) kv.Value.Dispose();
            }
            _resimOnbellek.Clear();
        }

        // ==================== OYUN BAŞLATMA & TAHTA OLUŞTURMA ====================
        private void YeniOyunBaslat()
        {
            timerOyun.Stop();
            timerEslesme.Stop();
            timerDikiz.Stop();
            if (_onizlemeTimer != null) _onizlemeTimer.Stop();
            if (_basliyorTimer != null) _basliyorTimer.Stop();
            if (_pnlBasliyor != null) _pnlBasliyor.Visible = false;

            _ilkKart = null;
            _ikinciKart = null;
            _puan = 0;
            _hamleSayisi = 0;
            _gecenSaniye = 0;
            _eslesenCift = 0;
            _kombo = 0;
            _maxKombo = 0;
            _kalanDonmaSaniye = 0;
            _kalkanAktif = false;
            _dikizAktif = false;
            _tiklamaKilitli = false;
            _oyunBitti = false;
            _onizlemeAktif = false;
            _basliyorAktif = false;
            _durumMesaji = "Kartları ezberlemeye hazırlan!";

            EnvanterVeTemaYukle();
            TahtayiOlustur();
            HudGuncelle();
            JokerButonlariniGuncelle();
            pnlAraclar.Invalidate();

            OnizlemeyiBaslat();
        }

        private void OnizlemeyiBaslat()
        {
            BasliyorPaneliHazirla();

            int kartSayisi = _kartlar.Count;
            _kalanOnizlemeSaniye = kartSayisi <= 6 ? 4 : (kartSayisi <= 12 ? 6 : (kartSayisi <= 16 ? 8 : 12));
            _onizlemeAktif = true;
            _basliyorAktif = false;
            _pnlBasliyor.Visible = false;

            for (int i = 0; i < _kartlar.Count; i++)
            {
                _kartlar[i].OnizlemeAcik = true;
                _kartlar[i].Acik = false;
                _kartlar[i].Eslesti = false;
                _kartlar[i].Hatali = false;
                _kartlar[i].DikizAcik = false;
                _kartlar[i].Buton?.Invalidate();
            }

            _durumMesaji = $"Kartları ezberle! ({_kalanOnizlemeSaniye} sn)";
            lblDurum.Invalidate();

            if (_onizlemeTimer == null)
            {
                _onizlemeTimer = new Timer { Interval = 1000 };
                _onizlemeTimer.Tick += OnizlemeTimer_Tick;
            }
            _onizlemeTimer.Start();
        }

        private void OnizlemeTimer_Tick(object sender, EventArgs e)
        {
            if (this.IsDisposed || _oyunBitti) return;

            _kalanOnizlemeSaniye--;
            if (_kalanOnizlemeSaniye > 0)
            {
                _durumMesaji = $"Kartları ezberle! ({_kalanOnizlemeSaniye} sn)";
                lblDurum.Invalidate();
                return;
            }

            _onizlemeTimer.Stop();
            _onizlemeAktif = false;

            for (int i = 0; i < _kartlar.Count; i++)
            {
                _kartlar[i].OnizlemeAcik = false;
                _kartlar[i].Buton?.Invalidate();
            }

            _basliyorAktif = true;
            _durumMesaji = "Oyun Başlıyor!";
            lblDurum.Invalidate();

            BasliyorPaneliOrtala();
            _pnlBasliyor.Visible = true;
            _pnlBasliyor.BringToFront();

            if (_basliyorTimer == null)
            {
                _basliyorTimer = new Timer { Interval = 1100 };
                _basliyorTimer.Tick += delegate
                {
                    if (this.IsDisposed) return;
                    _basliyorTimer.Stop();
                    _basliyorAktif = false;
                    if (_pnlBasliyor != null) _pnlBasliyor.Visible = false;
                    _durumMesaji = "Eşleri bulmak için bir karta dokun!";
                    lblDurum.Invalidate();
                    timerOyun.Start();
                };
            }
            _basliyorTimer.Start();
        }

        private void BasliyorPaneliHazirla()
        {
            if (_pnlBasliyor != null) return;

            _pnlBasliyor = new Panel
            {
                Size = new Size(420, 104),
                BackColor = UstMor,
                Visible = false
            };
            CiftTamponAc(_pnlBasliyor);

            using (GraphicsPath rPath = YuvarlakYol(new Rectangle(0, 0, _pnlBasliyor.Width, _pnlBasliyor.Height), 22))
            {
                _pnlBasliyor.Region = new Region(rPath);
            }

            _pnlBasliyor.Paint += delegate (object s, PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                KaliteAyarla(g);
                Rectangle kr = new Rectangle(0, 0, _pnlBasliyor.Width - 1, _pnlBasliyor.Height - 1);
                using (GraphicsPath gp = YuvarlakYol(kr, 22))
                {
                    using (LinearGradientBrush bg = UcRenkFirca(kr, UstMor, UstOrkide, UstFusya, 0f))
                    {
                        g.FillPath(bg, gp);
                    }
                    using (SolidBrush parlak = new SolidBrush(Color.FromArgb(40, 255, 255, 255)))
                    {
                        g.SetClip(gp);
                        g.FillRectangle(parlak, 0, 0, kr.Width, kr.Height / 2);
                        g.ResetClip();
                    }
                    using (Pen p = new Pen(Color.White, 2.5f))
                    {
                        g.DrawPath(p, gp);
                    }
                }

                YildizCiz(g, 42, kr.Height / 2f, 10f, SimBeyaz, true);
                YildizCiz(g, kr.Width - 42, kr.Height / 2f, 10f, SimBeyaz, true);
                YildizCiz(g, 68, 22, 4.4f, SimLila, false);
                YildizCiz(g, kr.Width - 68, kr.Height - 22, 4.4f, SimBuz, false);

                using (Font f = new Font("Segoe UI", 22F, FontStyle.Bold))
                {
                    TextRenderer.DrawText(g, "Oyun Başlıyor!", f, new Rectangle(0, -1, kr.Width, kr.Height), Color.White,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                }
            };

            this.Controls.Add(_pnlBasliyor);
        }

        private void BasliyorPaneliOrtala()
        {
            if (_pnlBasliyor == null || pnlTahtaSarici == null) return;
            Rectangle tahtaEkran = pnlTahtaSarici.RectangleToScreen(pnlTahtaSarici.ClientRectangle);
            Rectangle tahtaForm = this.RectangleToClient(tahtaEkran);
            _pnlBasliyor.Left = tahtaForm.Left + (tahtaForm.Width - _pnlBasliyor.Width) / 2;
            _pnlBasliyor.Top = tahtaForm.Top + (tahtaForm.Height - _pnlBasliyor.Height) / 2;
        }

        private void EnvanterVeTemaYukle()
        {
            try
            {
                _envanter = Veritabani.EnvanterGetir(_kullaniciAdi);
                if (string.IsNullOrWhiteSpace(_envanter.SeciliTema)) _envanter.SeciliTema = "orkide";
            }
            catch
            {
                _envanter = new Veritabani.OyuncuEnvanterBilgisi { SeciliTema = "orkide" };
            }

            try
            {
                _aktifTema = Veritabani.TemaBilgisiGetir(_envanter.SeciliTema);
            }
            catch
            {
                _aktifTema = null;
            }

            if (_aktifTema == null)
            {
                _aktifTema = new Veritabani.TemaTanimi
                {
                    Kod = "orkide",
                    Ad = "Canlı Orkide",
                    Renk1 = CtaPembe,
                    Renk2 = CtaOrkide,
                    Renk3 = UstMor,
                    KenarRenk = Color.FromArgb(245, 196, 250)
                };
            }
        }

        private List<KeyValuePair<string, string>> KelimeleriGetir(int ciftSayisi)
        {
            List<KeyValuePair<string, string>> havuz = new List<KeyValuePair<string, string>>();
            HashSet<string> gorulenKorece = new HashSet<string>(StringComparer.Ordinal);

            try
            {
                using (SQLiteConnection baglanti = new SQLiteConnection(Veritabani.dbYolu))
                {
                    baglanti.Open();
                    using (SQLiteCommand cmd = new SQLiteCommand("SELECT Korece, Turkce FROM Kelimeler", baglanti))
                    using (SQLiteDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            string ko = dr.IsDBNull(0) ? string.Empty : Convert.ToString(dr.GetValue(0)).Trim();
                            string tr = dr.IsDBNull(1) ? string.Empty : Convert.ToString(dr.GetValue(1)).Trim();
                            if (!string.IsNullOrEmpty(ko) && !string.IsNullOrEmpty(tr) && gorulenKorece.Add(ko))
                            {
                                havuz.Add(new KeyValuePair<string, string>(ko, tr));
                            }
                        }
                    }
                }
            }
            catch
            {
                // Veritabanı okunamazsa yedek kelimeler devreye girer
            }

            if (havuz.Count < ciftSayisi)
            {
                for (int i = 0; i < YedekKelimeler.GetLength(0); i++)
                {
                    string ko = YedekKelimeler[i, 0];
                    string tr = YedekKelimeler[i, 1];
                    if (gorulenKorece.Add(ko))
                    {
                        havuz.Add(new KeyValuePair<string, string>(ko, tr));
                    }
                }
            }

            // Karıştır (Fisher-Yates)
            for (int i = havuz.Count - 1; i > 0; i--)
            {
                int j = _rnd.Next(i + 1);
                KeyValuePair<string, string> tmp = havuz[i];
                havuz[i] = havuz[j];
                havuz[j] = tmp;
            }

            if (havuz.Count > ciftSayisi)
            {
                return havuz.GetRange(0, ciftSayisi);
            }
            return havuz;
        }

        private void TahtayiOlustur()
        {
            tblTahta.SuspendLayout();

            foreach (Control eski in tblTahta.Controls)
            {
                eski.Dispose();
            }
            tblTahta.Controls.Clear();
            tblTahta.RowStyles.Clear();
            tblTahta.ColumnStyles.Clear();
            _kartlar.Clear();

            tblTahta.RowCount = _satir;
            tblTahta.ColumnCount = _sutun;

            for (int r = 0; r < _satir; r++)
            {
                tblTahta.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / _satir));
            }
            for (int c = 0; c < _sutun; c++)
            {
                tblTahta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / _sutun));
            }

            List<KeyValuePair<string, string>> secilenKelimeler = KelimeleriGetir(_toplamCift);
            for (int i = 0; i < secilenKelimeler.Count; i++)
            {
                string ko = secilenKelimeler[i].Key;
                string tr = secilenKelimeler[i].Value;

                KartBilgisi kKart = new KartBilgisi { CiftId = i, Metin = ko, KoreceMi = true };
                KartBilgisi tKart = new KartBilgisi { CiftId = i, Metin = tr, KoreceMi = false };

                KartGorselVeOkunusHazirla(kKart, ko, tr, true);
                KartGorselVeOkunusHazirla(tKart, ko, tr, false);

                _kartlar.Add(kKart);
                _kartlar.Add(tKart);
            }

            // Kartları karıştır (Fisher-Yates)
            for (int i = _kartlar.Count - 1; i > 0; i--)
            {
                int j = _rnd.Next(i + 1);
                KartBilgisi tmp = _kartlar[i];
                _kartlar[i] = _kartlar[j];
                _kartlar[j] = tmp;
            }

            int idx = 0;
            for (int r = 0; r < _satir; r++)
            {
                for (int c = 0; c < _sutun; c++)
                {
                    if (idx >= _kartlar.Count) break;

                    KartBilgisi kart = _kartlar[idx];
                    Button btn = new Button
                    {
                        Dock = DockStyle.Fill,
                        Margin = new Padding(_sutun >= 6 ? 4 : 6),
                        FlatStyle = FlatStyle.Flat,
                        BackColor = InciBeyaz,
                        Cursor = Cursors.Hand,
                        TabStop = false,
                        UseVisualStyleBackColor = false
                    };
                    btn.FlatAppearance.BorderSize = 0;
                    btn.FlatAppearance.MouseOverBackColor = InciBeyaz;
                    btn.FlatAppearance.MouseDownBackColor = InciBeyaz;
                    CiftTamponAc(btn);

                    kart.Buton = btn;

                    btn.MouseEnter += delegate { kart.Hover = true; btn.Invalidate(); };
                    btn.MouseLeave += delegate { kart.Hover = false; btn.Invalidate(); };
                    btn.Click += delegate { Kart_Click(kart); };
                    btn.Paint += delegate (object s, PaintEventArgs e)
                    {
                        Kart_Paint(kart, e.Graphics, btn.ClientRectangle);
                    };

                    tblTahta.Controls.Add(btn, c, r);
                    idx++;
                }
            }

            tblTahta.ResumeLayout(true);
        }

        // ==================== OYUN MEKANİĞİ ====================
        private void Kart_Click(KartBilgisi kart)
        {
            if (_oyunBitti || _onizlemeAktif || _basliyorAktif || _tiklamaKilitli || _dikizAktif || kart == null || kart.Eslesti || kart.Acik)
                return;

            kart.Acik = true;
            kart.Buton.Invalidate();

            if (_ilkKart == null)
            {
                _ilkKart = kart;
                _durumMesaji = "Şimdi eşini bul!";
                lblDurum.Invalidate();
                return;
            }

            _ikinciKart = kart;
            _hamleSayisi++;
            _tiklamaKilitli = true;

            if (_ilkKart.CiftId == _ikinciKart.CiftId)
            {
                // DOĞRU EŞLEŞME
                _ilkKart.Eslesti = true;
                _ikinciKart.Eslesti = true;
                _ilkKart.Hatali = false;
                _ikinciKart.Hatali = false;

                _eslesenCift++;
                _kombo++;
                if (_kombo > _maxKombo) _maxKombo = _kombo;

                int komboBonus = _kombo >= 2 ? (_kombo - 1) * 5 : 0;
                int kazanilan = _dogruPuani + komboBonus;
                _puan += kazanilan;

                _durumMesaji = _kombo >= 2
                    ? $"Harika! {_kombo}x Kombo  (+{kazanilan} Puan)"
                    : $"Doğru eşleşme! (+{kazanilan} Puan)";

                _ilkKart.Buton.Invalidate();
                _ikinciKart.Buton.Invalidate();

                _ilkKart = null;
                _ikinciKart = null;
                _tiklamaKilitli = false;

                HudGuncelle();

                if (_eslesenCift >= _toplamCift)
                {
                    OyunuBitir();
                }
            }
            else
            {
                // YANLIŞ EŞLEŞME
                if (_kalkanAktif)
                {
                    _kalkanAktif = false;
                    _durumMesaji = "Hata Kalkanı devrede! Puan ve kombo korundu.";
                    JokerButonlariniGuncelle();
                }
                else
                {
                    _kombo = 0;
                    _puan = Math.Max(0, _puan - _yanlisCezasi);
                    _durumMesaji = $"Eşleşmedi! (-{_yanlisCezasi} Puan)";
                }

                _ilkKart.Hatali = true;
                _ikinciKart.Hatali = true;
                _ilkKart.Buton.Invalidate();
                _ikinciKart.Buton.Invalidate();

                HudGuncelle();
                timerEslesme.Start();
            }
        }

        private void TimerEslesme_Tick(object sender, EventArgs e)
        {
            timerEslesme.Stop();

            if (_ilkKart != null)
            {
                _ilkKart.Acik = false;
                _ilkKart.Hatali = false;
                _ilkKart.Buton?.Invalidate();
            }
            if (_ikinciKart != null)
            {
                _ikinciKart.Acik = false;
                _ikinciKart.Hatali = false;
                _ikinciKart.Buton?.Invalidate();
            }

            _ilkKart = null;
            _ikinciKart = null;
            _tiklamaKilitli = false;
        }

        private void TimerOyun_Tick(object sender, EventArgs e)
        {
            if (_oyunBitti || _onizlemeAktif || _basliyorAktif) return;

            if (_kalanDonmaSaniye > 0)
            {
                _kalanDonmaSaniye--;
                if (_kalanDonmaSaniye == 0)
                {
                    _durumMesaji = "Süre tekrar akmaya başladı!";
                    lblDurum.Invalidate();
                }
                lblSure.Invalidate();
                JokerButonlariniGuncelle();
            }
            else
            {
                _gecenSaniye++;
                lblSure.Invalidate();
            }
        }

        private void TimerDikiz_Tick(object sender, EventArgs e)
        {
            timerDikiz.Stop();
            _dikizAktif = false;

            for (int i = 0; i < _kartlar.Count; i++)
            {
                if (_kartlar[i].DikizAcik)
                {
                    _kartlar[i].DikizAcik = false;
                    _kartlar[i].Buton?.Invalidate();
                }
            }

            _durumMesaji = "Dikiz süresi bitti, devam et!";
            lblDurum.Invalidate();
            JokerButonlariniGuncelle();
        }

        // ==================== JOKER BUTONLARI ====================
        private void BtnJokerZaman_Click(object sender, EventArgs e)
        {
            if (_oyunBitti || _onizlemeAktif || _basliyorAktif) return;

            if (_kalanDonmaSaniye > 0)
            {
                MesajFormu.Bilgi("Süre Dondurucu Aktif", $"Süre zaten {_kalanDonmaSaniye} saniye daha dondurulmuş durumda.");
                return;
            }
            if (_envanter.JokerZaman <= 0)
            {
                MesajFormu.Bilgi("Joker Yetersiz", "Süre Dondurucu jokerin kalmadı.\nAna menüdeki Simli Mağaza'dan satın alabilirsin.");
                return;
            }

            try
            {
                if (Veritabani.JokerKullan(_kullaniciAdi, "zaman"))
                {
                    _envanter.JokerZaman = Math.Max(0, _envanter.JokerZaman - 1);
                    _kalanDonmaSaniye = 10;
                    _durumMesaji = "Süre 10 saniye donduruldu!";
                    lblSure.Invalidate();
                    lblDurum.Invalidate();
                    JokerButonlariniGuncelle();
                }
                else
                {
                    EnvanterVeTemaYukle();
                    JokerButonlariniGuncelle();
                    MesajFormu.Bilgi("Joker Kullanılamadı", "Envanterde yeterli Süre Dondurucu jokeri bulunamadı.");
                }
            }
            catch (Exception ex)
            {
                MesajFormu.Hata("Veritabanı Hatası", "Joker kullanılırken bir hata oluştu:\n" + ex.Message);
            }
        }

        private void BtnJokerDikiz_Click(object sender, EventArgs e)
        {
            if (_oyunBitti || _onizlemeAktif || _basliyorAktif || _tiklamaKilitli || _dikizAktif) return;

            if (_envanter.JokerDikiz <= 0)
            {
                MesajFormu.Bilgi("Joker Yetersiz", "Simli Dikiz jokerin kalmadı.\nAna menüdeki Simli Mağaza'dan satın alabilirsin.");
                return;
            }

            try
            {
                if (Veritabani.JokerKullan(_kullaniciAdi, "dikiz"))
                {
                    _envanter.JokerDikiz = Math.Max(0, _envanter.JokerDikiz - 1);
                    _dikizAktif = true;

                    for (int i = 0; i < _kartlar.Count; i++)
                    {
                        if (!_kartlar[i].Eslesti && !_kartlar[i].Acik)
                        {
                            _kartlar[i].DikizAcik = true;
                            _kartlar[i].Buton?.Invalidate();
                        }
                    }

                    _durumMesaji = "Tüm kapalı kartlar 2.5 sn açıldı!";
                    lblDurum.Invalidate();
                    JokerButonlariniGuncelle();
                    timerDikiz.Start();
                }
                else
                {
                    EnvanterVeTemaYukle();
                    JokerButonlariniGuncelle();
                    MesajFormu.Bilgi("Joker Kullanılamadı", "Envanterde yeterli Simli Dikiz jokeri bulunamadı.");
                }
            }
            catch (Exception ex)
            {
                MesajFormu.Hata("Veritabanı Hatası", "Joker kullanılırken bir hata oluştu:\n" + ex.Message);
            }
        }

        private void BtnJokerKalkan_Click(object sender, EventArgs e)
        {
            if (_oyunBitti || _onizlemeAktif || _basliyorAktif) return;

            if (_kalkanAktif)
            {
                MesajFormu.Bilgi("Kalkan Zaten Aktif", "Hata Kalkanı şu an bir sonraki yanlış eşleşmeye karşı seni koruyor!");
                return;
            }
            if (_envanter.JokerKalkan <= 0)
            {
                MesajFormu.Bilgi("Joker Yetersiz", "Hata Kalkanı jokerin kalmadı.\nAna menüdeki Simli Mağaza'dan satın alabilirsin.");
                return;
            }

            try
            {
                if (Veritabani.JokerKullan(_kullaniciAdi, "kalkan"))
                {
                    _envanter.JokerKalkan = Math.Max(0, _envanter.JokerKalkan - 1);
                    _kalkanAktif = true;
                    _durumMesaji = "Hata Kalkanı aktif! Sıradaki hata cezalı değil.";
                    lblDurum.Invalidate();
                    JokerButonlariniGuncelle();
                }
                else
                {
                    EnvanterVeTemaYukle();
                    JokerButonlariniGuncelle();
                    MesajFormu.Bilgi("Joker Kullanılamadı", "Envanterde yeterli Hata Kalkanı jokeri bulunamadı.");
                }
            }
            catch (Exception ex)
            {
                MesajFormu.Hata("Veritabanı Hatası", "Joker kullanılırken bir hata oluştu:\n" + ex.Message);
            }
        }

        // ==================== SKOR KAYDI & OYUN BİTİŞİ ====================
        private void OyunuBitir()
        {
            _oyunBitti = true;
            timerOyun.Stop();
            timerEslesme.Stop();
            timerDikiz.Stop();
            if (_onizlemeTimer != null) _onizlemeTimer.Stop();
            if (_basliyorTimer != null) _basliyorTimer.Stop();

            SkorKaydet();

            string sureStr = SureMetni(_gecenSaniye);
            string ozet =
                $"Seviye: {_seviyeAdi}\n" +
                $"Toplam Puan: {_puan}\n" +
                $"Hamle Sayısı: {_hamleSayisi}\n" +
                $"Geçen Süre: {sureStr}\n" +
                $"En İyi Kombo: {(_maxKombo >= 2 ? _maxKombo + "x" : "—")}\n\n" +
                "Skorun kaydedildi ve puanların Simli Mağaza bakiyene eklendi!";

            MesajFormu.Basari("Tebrikler! Hepsini Buldun", ozet);

            DialogResult tekrar = MesajFormu.Onay("Yeni Oyun",
                "Aynı seviyede tekrar oynamak ister misin?\n(Hayır dersen ana menüye dönersin.)");
            if (tekrar == DialogResult.Yes)
            {
                YeniOyunBaslat();
            }
            else
            {
                _onayliKapanis = true;
                this.Close();
            }
        }

        private void SkorKaydet()
        {
            try
            {
                using (SQLiteConnection baglanti = new SQLiteConnection(Veritabani.dbYolu))
                {
                    baglanti.Open();
                    using (SQLiteCommand cmd = new SQLiteCommand(
                        "INSERT INTO Skorlar (KullaniciAdi, Seviye, Puan, HamleSayisi, SureSaniye, Tarih) " +
                        "VALUES (@k, @s, @p, @h, @t, @d)", baglanti))
                    {
                        cmd.Parameters.AddWithValue("@k", _kullaniciAdi);
                        cmd.Parameters.AddWithValue("@s", _seviyeAdi);
                        cmd.Parameters.AddWithValue("@p", _puan);
                        cmd.Parameters.AddWithValue("@h", _hamleSayisi);
                        cmd.Parameters.AddWithValue("@t", _gecenSaniye);
                        cmd.Parameters.AddWithValue("@d", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MesajFormu.Hata("Kayıt Hatası", "Skor veritabanına kaydedilemedi:\n" + ex.Message);
            }
        }

        private void HudGuncelle()
        {
            string komboEk = _kombo >= 2 ? $" • {_kombo}x Kombo!" : string.Empty;
            lblAltBaslik.Text = $"{_seviyeAdi} • {_kullaniciAdi}{komboEk}";
            lblPuan.Text = $"Puan: {_puan}";
            lblHamle.Text = $"Hamle: {_hamleSayisi}";
            lblSure.Text = _kalanDonmaSaniye > 0 ? $"Dondu: {_kalanDonmaSaniye}s" : $"Süre: {SureMetni(_gecenSaniye)}";
            lblBilgi.Text = $"Çift: {_eslesenCift}/{_toplamCift}";

            lblAltBaslik.Invalidate();
            lblPuan.Invalidate();
            lblHamle.Invalidate();
            lblSure.Invalidate();
            lblBilgi.Invalidate();
            lblDurum.Invalidate();
        }

        private void JokerButonlariniGuncelle()
        {
            btnJokerZaman.Text = _kalanDonmaSaniye > 0
                ? $"Dondu ({_kalanDonmaSaniye}s)"
                : $"Süre Dondur (x{_envanter.JokerZaman})";

            btnJokerDikiz.Text = _dikizAktif
                ? "Dikiz Açık!"
                : $"Simli Dikiz (x{_envanter.JokerDikiz})";

            btnJokerKalkan.Text = _kalkanAktif
                ? "Kalkan AKTİF"
                : $"Hata Kalkanı (x{_envanter.JokerKalkan})";

            btnJokerZaman.Invalidate();
            btnJokerDikiz.Invalidate();
            btnJokerKalkan.Invalidate();
        }

        private static string SureMetni(int saniye)
        {
            TimeSpan ts = TimeSpan.FromSeconds(Math.Max(0, saniye));
            return $"{(int)ts.TotalMinutes:00}:{ts.Seconds:00}";
        }

        // ==================== OKUNUŞ & GÖRSEL YARDIMCILARI (FORM3 İÇİ) ====================
        private static void SozlukHazirla()
        {
            if (_koreceSozluk != null) return;
            _koreceSozluk = new Dictionary<string, KelimeGorselBilgi>(StringComparer.OrdinalIgnoreCase);
            _turkceSozluk = new Dictionary<string, KelimeGorselBilgi>(StringComparer.OrdinalIgnoreCase);

            SozlukEkle("사과", "elma", "sagwa", "🍎", "elma", Color.FromArgb(225, 29, 72));
            SozlukEkle("바나나", "muz", "banana", "🍌", "muz", Color.FromArgb(234, 179, 8));
            SozlukEkle("딸기", "çilek", "ttalgi", "🍓", "cilek", Color.FromArgb(244, 63, 94));
            SozlukEkle("수박", "karpuz", "subak", "🍉", "", Color.FromArgb(225, 29, 72));
            SozlukEkle("포도", "üzüm", "podo", "🍇", "", Color.FromArgb(147, 51, 234));
            SozlukEkle("오렌지", "portakal", "orenji", "🍊", "", Color.FromArgb(249, 115, 22));
            SozlukEkle("배", "armut", "bae", "🍐", "", Color.FromArgb(101, 163, 13));
            SozlukEkle("물", "su", "mul", "💧", "su", Color.FromArgb(14, 165, 233));
            SozlukEkle("우유", "süt", "uyu", "🥛", "sut", Color.FromArgb(56, 189, 248));
            SozlukEkle("밥", "pilav", "bap", "🍚", "pilav", Color.FromArgb(217, 119, 6));
            SozlukEkle("빵", "ekmek", "ppang", "🍞", "", Color.FromArgb(180, 83, 9));
            SozlukEkle("김치", "kimçi", "gimchi", "🥬", "", Color.FromArgb(22, 163, 74));
            SozlukEkle("라면", "ramen", "ramyeon", "🍜", "", Color.FromArgb(234, 88, 12));
            SozlukEkle("커피", "kahve", "keopi", "☕", "kahve", Color.FromArgb(120, 53, 15));
            SozlukEkle("차", "çay", "cha", "🍵", "", Color.FromArgb(22, 163, 74));
            SozlukEkle("케이크", "pasta", "keikeu", "🎂", "", Color.FromArgb(236, 72, 153));
            SozlukEkle("아이스크림", "dondurma", "aiseukeurim", "🍦", "", Color.FromArgb(236, 72, 153));
            SozlukEkle("계란", "yumurta", "gyeran", "🥚", "", Color.FromArgb(217, 119, 6));
            SozlukEkle("고기", "et", "gogi", "🥩", "", Color.FromArgb(190, 18, 60));
            SozlukEkle("생선", "balık", "saengseon", "🐟", "", Color.FromArgb(2, 132, 199));

            SozlukEkle("사랑", "aşk", "sarang", "❤", "kalp", Color.FromArgb(230, 0, 126));
            SozlukEkle("사랑", "sevgi", "sarang", "❤", "kalp", Color.FromArgb(230, 0, 126));
            SozlukEkle("안녕하세요", "merhaba", "annyeonghaseyo", "👋", "", Color.FromArgb(230, 0, 126));
            SozlukEkle("안녕", "selam", "annyeong", "👋", "", Color.FromArgb(230, 0, 126));
            SozlukEkle("감사합니다", "teşekkürler", "gamsahamnida", "🙏", "", Color.FromArgb(147, 51, 234));
            SozlukEkle("고마워요", "teşekkür ederim", "gomawoyo", "🙏", "", Color.FromArgb(147, 51, 234));
            SozlukEkle("미안합니다", "özür dilerim", "mianhamnida", "🙇", "", Color.FromArgb(107, 33, 168));
            SozlukEkle("행복", "mutluluk", "haengbok", "😊", "gulumse", Color.FromArgb(245, 158, 11));
            SozlukEkle("꿈", "rüya", "kkum", "💭", "ruya", Color.FromArgb(168, 85, 247));
            SozlukEkle("꿈", "hayal", "kkum", "💭", "ruya", Color.FromArgb(168, 85, 247));

            SozlukEkle("가족", "aile", "gajok", "👨‍👩‍👧‍👦", "arkadas", Color.FromArgb(236, 72, 153));
            SozlukEkle("엄마", "anne", "eomma", "👩", "", Color.FromArgb(219, 39, 119));
            SozlukEkle("어머니", "anne", "eomeoni", "👩", "", Color.FromArgb(219, 39, 119));
            SozlukEkle("아빠", "baba", "appa", "👨", "", Color.FromArgb(37, 99, 235));
            SozlukEkle("아버지", "baba", "abeoji", "👨", "", Color.FromArgb(37, 99, 235));
            SozlukEkle("친구", "arkadaş", "chingu", "🤝", "arkadas", Color.FromArgb(168, 36, 230));
            SozlukEkle("선생님", "öğretmen", "seonsaengnim", "👩‍🏫", "", Color.FromArgb(124, 58, 237));
            SozlukEkle("학생", "öğrenci", "haksaeng", "🎓", "", Color.FromArgb(59, 7, 100));

            SozlukEkle("학교", "okul", "hakgyo", "🏫", "okul", Color.FromArgb(230, 0, 126));
            SozlukEkle("집", "ev", "jip", "🏠", "ev", Color.FromArgb(219, 39, 119));
            SozlukEkle("책", "kitap", "chaek", "📖", "kitap", Color.FromArgb(124, 58, 237));
            SozlukEkle("연필", "kalem", "yeonpil", "✏", "kalem", Color.FromArgb(234, 179, 8));
            SozlukEkle("연필", "kurşun kalem", "yeonpil", "✏", "kalem", Color.FromArgb(234, 179, 8));
            SozlukEkle("볼펜", "tükenmez kalem", "bolpen", "🖊", "kalem", Color.FromArgb(37, 99, 235));
            SozlukEkle("가방", "çanta", "gabang", "🎒", "", Color.FromArgb(225, 29, 72));
            SozlukEkle("컴퓨터", "bilgisayar", "keompyuteo", "💻", "", Color.FromArgb(71, 85, 105));
            SozlukEkle("전화", "telefon", "jeonhwa", "📱", "", Color.FromArgb(107, 33, 168));
            SozlukEkle("휴대폰", "cep telefonu", "hyudaepon", "📱", "", Color.FromArgb(107, 33, 168));
            SozlukEkle("시계", "saat", "sigye", "⏰", "saat", Color.FromArgb(147, 51, 234));
            SozlukEkle("시간", "zaman", "sigan", "⏳", "saat", Color.FromArgb(147, 51, 234));
            SozlukEkle("우산", "şemsiye", "usan", "☂", "semsiye", Color.FromArgb(219, 39, 119));
            SozlukEkle("의자", "sandalye", "uija", "🪑", "", Color.FromArgb(146, 64, 14));
            SozlukEkle("책상", "masa", "chaeksang", "🪵", "", Color.FromArgb(146, 64, 14));
            SozlukEkle("침대", "yatak", "chimdae", "🛏", "", Color.FromArgb(168, 85, 247));
            SozlukEkle("문", "kapı", "mun", "🚪", "", Color.FromArgb(180, 83, 9));
            SozlukEkle("창문", "pencere", "changmun", "🪟", "", Color.FromArgb(14, 165, 233));
            SozlukEkle("옷", "kıyafet", "ot", "👕", "", Color.FromArgb(236, 72, 153));
            SozlukEkle("옷", "elbise", "ot", "👗", "", Color.FromArgb(236, 72, 153));
            SozlukEkle("신발", "ayakkabı", "sinbal", "👟", "", Color.FromArgb(2, 132, 199));
            SozlukEkle("모자", "şapka", "moja", "🧢", "", Color.FromArgb(124, 58, 237));
            SozlukEkle("안경", "gözlük", "angyeong", "👓", "", Color.FromArgb(59, 7, 100));
            SozlukEkle("돈", "para", "don", "💰", "", Color.FromArgb(22, 163, 74));

            SozlukEkle("꽃", "çiçek", "kkot", "🌸", "cicek", Color.FromArgb(244, 114, 182));
            SozlukEkle("나무", "ağaç", "namu", "🌳", "agac", Color.FromArgb(22, 163, 74));
            SozlukEkle("하늘", "gökyüzü", "haneul", "☁", "bulut", Color.FromArgb(56, 189, 248));
            SozlukEkle("구름", "bulut", "gureum", "☁", "bulut", Color.FromArgb(56, 189, 248));
            SozlukEkle("별", "yıldız", "byeol", "⭐", "yildiz", Color.FromArgb(245, 158, 11));
            SozlukEkle("달", "ay", "dal", "🌙", "ay", Color.FromArgb(234, 179, 8));
            SozlukEkle("해", "güneş", "hae", "☀", "gunes", Color.FromArgb(245, 158, 11));
            SozlukEkle("태양", "güneş", "taeyang", "☀", "gunes", Color.FromArgb(245, 158, 11));
            SozlukEkle("비", "yağmur", "bi", "🌧", "", Color.FromArgb(14, 165, 233));
            SozlukEkle("눈", "kar", "nun", "❄", "", Color.FromArgb(56, 189, 248));
            SozlukEkle("눈", "göz", "nun", "👁", "", Color.FromArgb(59, 7, 100));
            SozlukEkle("바람", "rüzgar", "baram", "💨", "", Color.FromArgb(14, 165, 233));
            SozlukEkle("바다", "deniz", "bada", "🌊", "deniz", Color.FromArgb(2, 132, 199));
            SozlukEkle("산", "dağ", "san", "⛰", "", Color.FromArgb(22, 163, 74));
            SozlukEkle("강", "nehir", "gang", "🏞", "deniz", Color.FromArgb(14, 165, 233));
            SozlukEkle("봄", "ilkbahar", "bom", "🌸", "cicek", Color.FromArgb(244, 114, 182));
            SozlukEkle("여름", "yaz", "yeoreum", "☀", "gunes", Color.FromArgb(245, 158, 11));
            SozlukEkle("가을", "sonbahar", "gaeul", "🍂", "", Color.FromArgb(234, 88, 12));
            SozlukEkle("겨울", "kış", "gyeoul", "❄", "", Color.FromArgb(56, 189, 248));
            SozlukEkle("아침", "sabah", "achim", "🌅", "gunes", Color.FromArgb(249, 115, 22));
            SozlukEkle("밤", "gece", "bam", "🌙", "ay", Color.FromArgb(107, 33, 168));
            SozlukEkle("오늘", "bugün", "oneul", "📅", "", Color.FromArgb(225, 29, 72));
            SozlukEkle("내일", "yarın", "naeil", "⏭", "", Color.FromArgb(147, 51, 234));

            SozlukEkle("고양이", "kedi", "goyangi", "🐱", "kedi", Color.FromArgb(249, 115, 22));
            SozlukEkle("강아지", "köpek", "gangaji", "🐶", "kopek", Color.FromArgb(180, 83, 9));
            SozlukEkle("개", "köpek", "gae", "🐶", "kopek", Color.FromArgb(180, 83, 9));
            SozlukEkle("토끼", "tavşan", "tokki", "🐰", "", Color.FromArgb(236, 72, 153));
            SozlukEkle("곰", "ayı", "gom", "🐻", "", Color.FromArgb(146, 64, 14));
            SozlukEkle("새", "kuş", "sae", "🐦", "", Color.FromArgb(14, 165, 233));
            SozlukEkle("나비", "kelebek", "nabi", "🦋", "", Color.FromArgb(168, 85, 247));
            SozlukEkle("사자", "aslan", "saja", "🦁", "", Color.FromArgb(234, 179, 8));
            SozlukEkle("호랑이", "kaplan", "horangi", "🐯", "", Color.FromArgb(234, 88, 12));
            SozlukEkle("자동차", "araba", "jadongcha", "🚗", "", Color.FromArgb(225, 29, 72));
            SozlukEkle("차", "araba", "cha", "🚗", "", Color.FromArgb(225, 29, 72));
            SozlukEkle("버스", "otobüs", "beoseu", "🚌", "", Color.FromArgb(234, 179, 8));
            SozlukEkle("기차", "tren", "gicha", "🚆", "", Color.FromArgb(37, 99, 235));
            SozlukEkle("비행기", "uçak", "bihaenggi", "✈", "", Color.FromArgb(2, 132, 199));
            SozlukEkle("자전거", "bisiklet", "jajeongeo", "🚲", "", Color.FromArgb(22, 163, 74));
            SozlukEkle("배", "gemi", "bae", "🚢", "", Color.FromArgb(2, 132, 199));
            SozlukEkle("병원", "hastane", "byeongwon", "🏥", "", Color.FromArgb(225, 29, 72));
            SozlukEkle("카페", "kafe", "kape", "☕", "kahve", Color.FromArgb(120, 53, 15));
            SozlukEkle("공원", "park", "gongwon", "🌳", "agac", Color.FromArgb(22, 163, 74));
            SozlukEkle("음악", "müzik", "eumak", "🎵", "muzik", Color.FromArgb(147, 51, 234));
            SozlukEkle("노래", "şarkı", "norae", "🎤", "muzik", Color.FromArgb(230, 0, 126));
            SozlukEkle("영화", "film", "yeonghwa", "🎬", "", Color.FromArgb(59, 7, 100));
            SozlukEkle("사진", "fotoğraf", "sajin", "📷", "", Color.FromArgb(71, 85, 105));
        }

        private static void SozlukEkle(string korece, string turkce, string okunus, string emoji, string ikonKodu, Color renk)
        {
            KelimeGorselBilgi d = new KelimeGorselBilgi
            {
                Okunus = okunus,
                Emoji = emoji,
                IkonKodu = ikonKodu,
                IkonRenk = renk
            };
            string kk = AnahtarTemizle(korece);
            string tk = AnahtarTemizle(turkce);
            if (!string.IsNullOrEmpty(kk) && !_koreceSozluk.ContainsKey(kk)) _koreceSozluk[kk] = d;
            if (!string.IsNullOrEmpty(tk) && !_turkceSozluk.ContainsKey(tk)) _turkceSozluk[tk] = d;
        }

        private static string AnahtarTemizle(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin)) return string.Empty;
            string s = metin.Trim();
            int p = s.IndexOf('(');
            if (p > 0) s = s.Substring(0, p).Trim();
            int sl = s.IndexOf('/');
            if (sl > 0) s = s.Substring(0, sl).Trim();
            return s.ToLower(TrKultur);
        }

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

        private static void KartGorselVeOkunusHazirla(KartBilgisi kb, string korece, string turkce, bool koreceMi)
        {
            SozlukHazirla();
            KelimeGorselBilgi d = null;
            string tk = AnahtarTemizle(turkce);
            string kk = AnahtarTemizle(korece);
            if (!string.IsNullOrEmpty(tk)) _turkceSozluk.TryGetValue(tk, out d);
            if (d == null && !string.IsNullOrEmpty(kk)) _koreceSozluk.TryGetValue(kk, out d);

            string okunus = (d != null && !string.IsNullOrWhiteSpace(d.Okunus))
                ? d.Okunus
                : HangulOkunusUret(korece);

            kb.KoreceMi = koreceMi;
            kb.Okunus = koreceMi ? okunus : string.Empty;
            kb.Emoji = d != null ? d.Emoji : "✨";
            kb.IkonKodu = d != null ? d.IkonKodu : string.Empty;
            kb.IkonRenk = d != null ? d.IkonRenk : UstOrkide;
            kb.TurkceAnahtar = turkce;
        }

        private Image OzelResimGetir(string anahtar)
        {
            string temiz = AnahtarTemizle(anahtar);
            if (string.IsNullOrEmpty(temiz)) return null;

            Image onbellek;
            if (_resimOnbellek.TryGetValue(temiz, out onbellek)) return onbellek;

            string klasor = Path.Combine(Application.StartupPath, "KartResimleri");
            string[] uzantilar = { ".png", ".jpg" };
            for (int i = 0; i < uzantilar.Length; i++)
            {
                string dosya = Path.Combine(klasor, temiz + uzantilar[i]);
                if (File.Exists(dosya))
                {
                    try
                    {
                        using (Image tmp = Image.FromFile(dosya))
                        {
                            Image kopya = new Bitmap(tmp);
                            _resimOnbellek[temiz] = kopya;
                            return kopya;
                        }
                    }
                    catch
                    {
                        // Dosya okunamazsa vektör ikona/emojiye düşer
                    }
                }
            }

            _resimOnbellek[temiz] = null;
            return null;
        }

        // ==================== OLAYLAR & STİL KURULUMU ====================
        private void StilVeOlaylariBagla()
        {
            CiftTamponAc(this);
            CiftTamponAc(pnlUst);
            CiftTamponAc(lblBaslik);
            CiftTamponAc(lblAltBaslik);
            CiftTamponAc(lblPuan);
            CiftTamponAc(lblHamle);
            CiftTamponAc(lblSure);
            CiftTamponAc(lblBilgi);
            CiftTamponAc(pnlGovde);
            CiftTamponAc(pnlAraclar);
            CiftTamponAc(lblDurum);
            CiftTamponAc(pnlTahtaSarici);
            CiftTamponAc(tblTahta);

            pnlUst.Paint += PnlUst_Paint;
            lblBaslik.Paint += delegate (object s, PaintEventArgs e) { UstBarLabelCiz(e.Graphics, lblBaslik, true); };
            lblAltBaslik.Paint += delegate (object s, PaintEventArgs e) { UstBarLabelCiz(e.Graphics, lblAltBaslik, false); };
            lblPuan.Paint += delegate (object s, PaintEventArgs e) { UstHapCiz(e.Graphics, lblPuan, $"Puan: {_puan}", false); };
            lblHamle.Paint += delegate (object s, PaintEventArgs e) { UstHapCiz(e.Graphics, lblHamle, $"Hamle: {_hamleSayisi}", false); };
            lblSure.Paint += delegate (object s, PaintEventArgs e)
            {
                bool dondu = _kalanDonmaSaniye > 0;
                string yazi = dondu ? $"Dondu: {_kalanDonmaSaniye}s" : $"Süre: {SureMetni(_gecenSaniye)}";
                UstHapCiz(e.Graphics, lblSure, yazi, dondu);
            };
            lblBilgi.Paint += delegate (object s, PaintEventArgs e)
            {
                UstHapCiz(e.Graphics, lblBilgi, $"Çift: {_eslesenCift}/{_toplamCift}", false);
            };

            UstCamButonStilVer(btnYeniden);
            btnYeniden.Click += delegate
            {
                if (!_oyunBitti && _hamleSayisi > 0)
                {
                    if (MesajFormu.Onay("Yeni Oyun", "Mevcut oyunu sıfırlayıp yeniden başlatmak istiyor musun?") != DialogResult.Yes)
                        return;
                }
                YeniOyunBaslat();
            };

            UstBeyazButonStilVer(btnKapat);
            btnKapat.Click += delegate { this.Close(); };

            pnlGovde.Paint += PnlGovde_Paint;
            pnlAraclar.Paint += PnlJoker_Paint;
            lblDurum.Paint += LblDurum_Paint;
            pnlTahtaSarici.Paint += PnlTahtaSarici_Paint;

            JokerButonStilVer(btnJokerZaman, Color.FromArgb(236, 72, 153), () => _kalanDonmaSaniye > 0, () => _envanter.JokerZaman > 0);
            JokerButonStilVer(btnJokerDikiz, Color.FromArgb(168, 36, 230), () => _dikizAktif, () => _envanter.JokerDikiz > 0);
            JokerButonStilVer(btnJokerKalkan, UstMor, () => _kalkanAktif, () => _envanter.JokerKalkan > 0);

            btnJokerZaman.Click += BtnJokerZaman_Click;
            btnJokerDikiz.Click += BtnJokerDikiz_Click;
            btnJokerKalkan.Click += BtnJokerKalkan_Click;

            timerOyun.Tick += TimerOyun_Tick;
            timerEslesme.Tick += TimerEslesme_Tick;
            timerDikiz.Tick += TimerDikiz_Tick;
        }

        // ==================== ÖZEL ÇİZİMLER (VIVID ORCHID & GLITTER) ====================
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
                g.FillEllipse(bokeh, r.Width / 2 - 44, -30, 110, 110);
                g.FillEllipse(bokeh, r.Width - 130, -24, 124, 124);
            }

            float p1 = 0.65f + 0.35f * (float)Math.Sin(_pariltiFaz);
            float p2 = 0.65f + 0.35f * (float)Math.Sin(_pariltiFaz + 2.1f);
            YildizCiz(g, 286, 22, 5.4f * p1, Color.FromArgb(235, SimBeyaz), true);
            YildizCiz(g, 354, 54, 4.4f * p2, Color.FromArgb(220, SimLila), false);
            YildizCiz(g, Math.Min(r.Width - 210, 766), 20, 5f * p1, Color.FromArgb(230, SimBuz), false);
            YildizCiz(g, r.Width - 18, 18, 4.6f * p2, Color.FromArgb(225, SimLila), false);

            using (LinearGradientBrush alt = UcRenkFirca(new Rectangle(0, r.Height - 3, r.Width, 3),
                Color.FromArgb(225, SimBeyaz), Color.FromArgb(245, SimLila), Color.FromArgb(215, SimBuz), 0f))
            {
                g.FillRectangle(alt, 0, r.Height - 3, r.Width, 3);
            }
        }

        private void UstBarLabelCiz(Graphics g, Label lbl, bool golgeVar)
        {
            Rectangle pr = new Rectangle(-lbl.Left, -lbl.Top, pnlUst.Width, pnlUst.Height);
            if (pr.Width > 1 && pr.Height > 1)
            {
                using (LinearGradientBrush bg = UcRenkFirca(pr, UstMor, UstOrkide, UstFusya, 0f))
                {
                    g.FillRectangle(bg, lbl.ClientRectangle);
                }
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

        private void UstHapCiz(Graphics g, Label lbl, string metin, bool donmusVurgu)
        {
            KaliteAyarla(g);
            Rectangle pr = new Rectangle(-lbl.Left, -lbl.Top, pnlUst.Width, pnlUst.Height);
            using (LinearGradientBrush bg = UcRenkFirca(pr, UstMor, UstOrkide, UstFusya, 0f))
            {
                g.FillRectangle(bg, lbl.ClientRectangle);
            }

            Rectangle hap = new Rectangle(0, 0, lbl.Width - 1, lbl.Height - 1);
            using (GraphicsPath gp = YuvarlakYol(hap, 15))
            {
                if (donmusVurgu)
                {
                    using (LinearGradientBrush db = new LinearGradientBrush(hap,
                        Color.FromArgb(205, 224, 231, 255), Color.FromArgb(215, 245, 208, 254), LinearGradientMode.Horizontal))
                    {
                        g.FillPath(db, gp);
                    }
                    using (Pen dp = new Pen(Color.White, 1.6f)) g.DrawPath(dp, gp);
                }
                else
                {
                    using (SolidBrush sb = new SolidBrush(Color.FromArgb(58, 255, 255, 255))) g.FillPath(sb, gp);
                    using (Pen p = new Pen(Color.FromArgb(165, 255, 255, 255), 1.2f)) g.DrawPath(p, gp);
                }
            }

            TextRenderer.DrawText(g, metin, lbl.Font, hap, donmusVurgu ? UstMor : Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }

        private void PnlGovde_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            KaliteAyarla(g);
            Rectangle r = pnlGovde.ClientRectangle;
            if (r.Width <= 1 || r.Height <= 1) return;

            GradyanDoldur(g, r, ZeminPembe, ZeminOrta, ZeminLila, 28f);
            KartGolgesiCiz(g, pnlAraclar, 16);
            KartGolgesiCiz(g, pnlTahtaSarici, 20);
        }

        private void PnlJoker_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            KaliteAyarla(g);
            Rectangle r = pnlAraclar.ClientRectangle;
            if (r.Width <= 1 || r.Height <= 1) return;

            using (SolidBrush dis = new SolidBrush(ZeminOrta)) g.FillRectangle(dis, r);

            Rectangle kr = new Rectangle(0, 0, r.Width - 1, r.Height - 1);
            using (GraphicsPath gp = YuvarlakYol(kr, 16))
            {
                using (SolidBrush zb = new SolidBrush(InciBeyaz)) g.FillPath(zb, gp);
                g.SetClip(gp);
                using (LinearGradientBrush ust = UcRenkFirca(new Rectangle(0, 0, r.Width, 4), CtaPembe, CtaOrkide, UstMor, 0f))
                {
                    g.FillRectangle(ust, 0, 0, r.Width, 4);
                }
                g.ResetClip();
                using (Pen p = new Pen(KenarOrkide, 1.3f)) g.DrawPath(p, gp);
            }

            // Ayırıcı dikey çizgi (butonların sağına göre dinamik)
            int ayracX = Math.Min(r.Width - 180, btnJokerKalkan.Right + 12);
            if (ayracX > lblDurum.Right + 8)
            {
                using (Pen ayrac = new Pen(Color.FromArgb(240, 206, 246), 1.2f))
                {
                    g.DrawLine(ayrac, ayracX, 12, ayracX, r.Height - 12);
                }
            }

            // Tema göstergesi (panelin sağ alt köşesinde güvenli alanda)
            if (_aktifTema != null && r.Width - ayracX > 85)
            {
                Rectangle sw = new Rectangle(ayracX + 10, (r.Height - 16) / 2, 16, 16);
                using (GraphicsPath swp = YuvarlakYol(sw, 4))
                using (LinearGradientBrush swb = UcRenkFirca(sw, _aktifTema.Renk1, _aktifTema.Renk2, _aktifTema.Renk3, 45f))
                {
                    g.FillPath(swb, swp);
                    using (Pen sp = new Pen(_aktifTema.KenarRenk, 1f)) g.DrawPath(sp, swp);
                }

                using (Font fAlt = new Font("Segoe UI", 8.2F, FontStyle.Regular))
                {
                    string bilgi = $"+{_dogruPuani} / -{_yanlisCezasi}";
                    Rectangle metinKutu = new Rectangle(sw.Right + 4, 0, Math.Max(20, r.Width - sw.Right - 10), r.Height);
                    TextRenderer.DrawText(g, bilgi, fAlt, metinKutu, YaziSoluk,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
                }
            }
        }

        private void LblDurum_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            KaliteAyarla(g);
            using (SolidBrush sb = new SolidBrush(InciBeyaz)) g.FillRectangle(sb, lblDurum.ClientRectangle);

            Color renk = (_kalkanAktif || _kombo >= 2 || _onizlemeAktif || _basliyorAktif) ? UstFusya : UstOrkide;
            TextRenderer.DrawText(g, _durumMesaji, lblDurum.Font, lblDurum.ClientRectangle, renk,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
        }

        private void PnlTahtaSarici_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            KaliteAyarla(g);
            Rectangle r = pnlTahtaSarici.ClientRectangle;
            if (r.Width <= 1 || r.Height <= 1) return;

            using (SolidBrush dis = new SolidBrush(ZeminOrta)) g.FillRectangle(dis, r);

            Rectangle kr = new Rectangle(0, 0, r.Width - 1, r.Height - 1);
            using (GraphicsPath gp = YuvarlakYol(kr, 20))
            {
                using (SolidBrush zb = new SolidBrush(InciBeyaz)) g.FillPath(zb, gp);
                g.SetClip(gp);
                using (LinearGradientBrush ust = UcRenkFirca(new Rectangle(0, 0, r.Width, 6), UstMor, CtaOrkide, CtaPembe, 0f))
                {
                    g.FillRectangle(ust, 0, 0, r.Width, 6);
                }
                g.ResetClip();
                using (Pen p = new Pen(KenarOrkide, 1.5f)) g.DrawPath(p, gp);
            }
        }

        private void Kart_Paint(KartBilgisi kart, Graphics g, Rectangle cr)
        {
            KaliteAyarla(g);
            if (cr.Width <= 4 || cr.Height <= 4) return;

            using (SolidBrush arka = new SolidBrush(InciBeyaz)) g.FillRectangle(arka, cr);

            int yaricap = _sutun >= 6 ? 10 : 14;
            Rectangle kr = new Rectangle(1, 1, cr.Width - 3, cr.Height - 3);

            using (GraphicsPath gp = YuvarlakYol(kr, yaricap))
            {
                if (kart.Eslesti)
                {
                    Color ortaRenk = Color.FromArgb(245, 224, 255);
                    using (LinearGradientBrush mb = UcRenkFirca(kr,
                        Color.FromArgb(255, 232, 245), ortaRenk, Color.FromArgb(255, 228, 244), 35f))
                    {
                        g.FillPath(mb, gp);
                    }
                    using (Pen p = new Pen(CtaOrkide, 2f)) g.DrawPath(p, gp);

                    Rectangle ic = Rectangle.Inflate(kr, -4, -4);
                    using (GraphicsPath ip = YuvarlakYol(ic, Math.Max(4, yaricap - 3)))
                    using (Pen ipen = new Pen(Color.FromArgb(140, 255, 255, 255), 1.2f))
                    {
                        g.DrawPath(ipen, ip);
                    }

                    KartEtiketiCiz(g, kr, kart.KoreceMi ? "KORECE" : "TÜRKÇE", UstOrkide, Color.White);
                    YildizCiz(g, kr.Right - 14, kr.Y + 14, _sutun >= 6 ? 4.4f : 5.4f, CtaPembe, true);
                    KartIcerigiCiz(g, kr, kart, YaziMurdum, ortaRenk);
                }
                else if (kart.Hatali)
                {
                    Color ortaRenk = Color.FromArgb(255, 217, 233);
                    using (LinearGradientBrush hb = new LinearGradientBrush(kr,
                        Color.FromArgb(255, 228, 239), Color.FromArgb(255, 206, 228), LinearGradientMode.Vertical))
                    {
                        g.FillPath(hb, gp);
                    }
                    using (Pen p = new Pen(UstFusya, 2.6f)) g.DrawPath(p, gp);

                    KartEtiketiCiz(g, kr, kart.KoreceMi ? "KORECE" : "TÜRKÇE", UstFusya, Color.White);
                    KartIcerigiCiz(g, kr, kart, Color.FromArgb(131, 24, 67), ortaRenk);
                }
                else if (kart.Acik || kart.OnizlemeAcik)
                {
                    Color c1 = InciBeyaz;
                    Color c2 = kart.KoreceMi ? Color.FromArgb(245, 232, 255) : Color.FromArgb(255, 236, 246);
                    Color ortaRenk = kart.KoreceMi ? Color.FromArgb(250, 243, 255) : Color.FromArgb(255, 245, 250);
                    using (LinearGradientBrush ab = new LinearGradientBrush(kr, c1, c2, LinearGradientMode.Vertical))
                    {
                        g.FillPath(ab, gp);
                    }

                    g.SetClip(gp);
                    using (LinearGradientBrush ust = new LinearGradientBrush(
                        new Rectangle(kr.X, kr.Y, kr.Width, 5),
                        kart.KoreceMi ? CtaOrkide : CtaPembe,
                        kart.KoreceMi ? UstMor : UstFusya,
                        LinearGradientMode.Horizontal))
                    {
                        g.FillRectangle(ust, kr.X, kr.Y, kr.Width, 5);
                    }
                    g.ResetClip();

                    using (Pen p = new Pen(kart.KoreceMi ? CtaOrkide : CtaPembe, 1.8f)) g.DrawPath(p, gp);

                    KartEtiketiCiz(g, kr, kart.KoreceMi ? "KORECE" : "TÜRKÇE",
                        kart.KoreceMi ? UstMor : UstFusya, Color.White);
                    KartIcerigiCiz(g, kr, kart, YaziMurdum, ortaRenk);
                }
                else if (kart.DikizAcik)
                {
                    Color ortaRenk = Color.FromArgb(245, 232, 255);
                    using (LinearGradientBrush db = UcRenkFirca(kr,
                        Color.FromArgb(238, 242, 255), ortaRenk, Color.FromArgb(255, 238, 250), 30f))
                    {
                        g.FillPath(db, gp);
                    }
                    using (Pen p = new Pen(Color.FromArgb(168, 85, 247), 1.8f)) g.DrawPath(p, gp);

                    KartEtiketiCiz(g, kr, "DİKİZ", Color.FromArgb(126, 34, 206), Color.White);
                    YildizCiz(g, kr.Right - 14, kr.Y + 14, 4.4f, CtaOrkide, false);
                    KartIcerigiCiz(g, kr, kart, YaziMurdum, ortaRenk);
                }
                else
                {
                    Color t1 = _aktifTema != null ? _aktifTema.Renk1 : CtaPembe;
                    Color t2 = _aktifTema != null ? _aktifTema.Renk2 : CtaOrkide;
                    Color t3 = _aktifTema != null ? _aktifTema.Renk3 : UstMor;
                    Color tKenar = _aktifTema != null ? _aktifTema.KenarRenk : Color.FromArgb(245, 196, 250);

                    Color r1 = kart.Hover ? Parlat(t1, 22) : t1;
                    Color r2 = kart.Hover ? Parlat(t2, 22) : t2;
                    Color r3 = kart.Hover ? Parlat(t3, 22) : t3;

                    using (LinearGradientBrush tb = UcRenkFirca(kr, r1, r2, r3, 40f))
                    {
                        g.FillPath(tb, gp);
                    }

                    Rectangle parlak = new Rectangle(kr.X + 2, kr.Y + 2, kr.Width - 4, kr.Height / 2);
                    using (GraphicsPath pp = YuvarlakYol(parlak, Math.Max(4, yaricap - 2)))
                    using (LinearGradientBrush pb = new LinearGradientBrush(parlak,
                        Color.FromArgb(kart.Hover ? 96 : 62, 255, 255, 255),
                        Color.FromArgb(0, 255, 255, 255), LinearGradientMode.Vertical))
                    {
                        g.FillPath(pb, pp);
                    }

                    Rectangle ic = Rectangle.Inflate(kr, _sutun >= 6 ? -6 : -9, _sutun >= 6 ? -6 : -9);
                    if (ic.Width > 20 && ic.Height > 20)
                    {
                        using (GraphicsPath ip = YuvarlakYol(ic, Math.Max(4, yaricap - 5)))
                        using (Pen ipen = new Pen(Color.FromArgb(kart.Hover ? 165 : 105, 255, 255, 255), 1.1f))
                        {
                            g.DrawPath(ipen, ip);
                        }
                    }

                    float cx = kr.X + kr.Width / 2f;
                    float cy = kr.Y + kr.Height / 2f;
                    float anaBoy = Math.Min(kr.Width, kr.Height) * (kart.Hover ? 0.21f : 0.18f);
                    YildizCiz(g, cx, cy, Math.Max(9f, Math.Min(22f, anaBoy)), Color.FromArgb(245, SimBeyaz), true);

                    if (kr.Width >= 100 && kr.Height >= 80)
                    {
                        YildizCiz(g, cx - anaBoy * 1.45f, cy - anaBoy * 0.9f, 4.2f, Color.FromArgb(215, SimLila), false);
                        YildizCiz(g, cx + anaBoy * 1.45f, cy + anaBoy * 0.9f, 4.6f, Color.FromArgb(215, SimBuz), false);
                    }

                    using (Pen disPen = new Pen(kart.Hover ? Color.White : tKenar, kart.Hover ? 2.2f : 1.5f))
                    {
                        g.DrawPath(disPen, gp);
                    }
                }
            }
        }

        private void KartEtiketiCiz(Graphics g, Rectangle kr, string etiket, Color zemin, Color yazi)
        {
            int w = _sutun >= 6 ? 48 : 56;
            int h = 17;
            Rectangle er = new Rectangle(kr.X + 8, kr.Y + 9, w, h);
            using (GraphicsPath ep = YuvarlakYol(er, 8))
            using (SolidBrush eb = new SolidBrush(zemin))
            {
                g.FillPath(eb, ep);
            }
            using (Font fe = new Font("Segoe UI", _sutun >= 6 ? 6.2F : 6.7F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, etiket, fe, er, yazi,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
        }

        private void KartIcerigiCiz(Graphics g, Rectangle kr, KartBilgisi kart, Color yaziRenk, Color zeminRenk)
        {
            int ustBosluk = _sutun >= 6 ? 26 : 30;
            int altBosluk = _sutun >= 6 ? 5 : 8;
            int icX = kr.X + (_sutun >= 6 ? 5 : 8);
            int icW = Math.Max(12, kr.Width - (_sutun >= 6 ? 10 : 16));
            int alanY = kr.Y + ustBosluk;
            int alanH = Math.Max(20, kr.Height - ustBosluk - altBosluk);

            bool okunusVar = kart.KoreceMi && !string.IsNullOrWhiteSpace(kart.Okunus);
            string okunusMetin = okunusVar ? "(" + kart.Okunus + ")" : string.Empty;

            int ikonBoy = Math.Max(18, Math.Min(_sutun >= 6 ? 34 : 56, (int)(alanH * (okunusVar ? 0.42f : 0.48f))));
            int ara1 = alanH >= 90 ? 5 : (alanH >= 65 ? 3 : 2);
            int ara2 = alanH >= 90 ? 2 : 1;

            float hedefAnaPt = kart.KoreceMi ? _kartFontKorece : _kartFontTurkce;
            float maxAnaPt = okunusVar ? Math.Max(8.5f, alanH * 0.24f) : Math.Max(8.5f, alanH * 0.29f);
            float anaPt = Math.Min(hedefAnaPt, maxAnaPt);

            string anaFontAdi = kart.KoreceMi ? "Malgun Gothic" : "Segoe UI";
            float okPt = Math.Max(6.6f, Math.Min(_sutun >= 6 ? 8.8f : 11.2f, Math.Min(alanH * 0.14f, icW * 0.088f)));

            float minAnaPt = _sutun >= 6 ? 7.8f : 9.0f;
            Size olculenAna = Size.Empty;
            using (Font testFont = new Font(anaFontAdi, anaPt, FontStyle.Bold))
            {
                olculenAna = TextRenderer.MeasureText(g, kart.Metin ?? string.Empty, testFont,
                    new Size(icW, alanH),
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
            }
            while (anaPt > minAnaPt && (olculenAna.Width > icW + 2 || olculenAna.Height > Math.Max(18, (int)(alanH * 0.40f))))
            {
                anaPt -= 0.7f;
                using (Font testFont = new Font(anaFontAdi, anaPt, FontStyle.Bold))
                {
                    olculenAna = TextRenderer.MeasureText(g, kart.Metin ?? string.Empty, testFont,
                        new Size(icW, alanH),
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
                }
            }

            int anaH = Math.Max(16, Math.Min((int)(alanH * 0.44f), olculenAna.Height + 2));
            int okH = okunusVar ? Math.Max(13, (int)(okPt * 1.75f)) : 0;

            int toplamH = ikonBoy + ara1 + anaH + (okunusVar ? ara2 + okH : 0);
            if (toplamH > alanH)
            {
                int fazla = toplamH - alanH;
                int ikonKes = Math.Min(fazla, Math.Max(0, ikonBoy - 16));
                ikonBoy -= ikonKes;
                toplamH = ikonBoy + ara1 + anaH + (okunusVar ? ara2 + okH : 0);
            }

            int yBas = alanY + Math.Max(0, (alanH - toplamH) / 2);

            Rectangle ikonKutu = new Rectangle(kr.X + (kr.Width - ikonBoy) / 2, yBas, ikonBoy, ikonBoy);
            Image ozelResim = OzelResimGetir(kart.TurkceAnahtar);
            if (ozelResim != null)
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(ozelResim, ikonKutu);
            }
            else if (!string.IsNullOrEmpty(kart.IkonKodu))
            {
                VektorIkonCiz(g, kart.IkonKodu, ikonKutu, zeminRenk);
            }
            else
            {
                string emoji = string.IsNullOrWhiteSpace(kart.Emoji) ? "✨" : kart.Emoji;
                using (Font ef = new Font("Segoe UI Emoji", Math.Max(11f, ikonBoy * 0.62f), FontStyle.Regular))
                {
                    TextRenderer.DrawText(g, emoji, ef, new Rectangle(icX, yBas - 2, icW, ikonBoy + 4), kart.IkonRenk,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                }
            }

            int yAna = yBas + ikonBoy + ara1;
            using (Font af = new Font(anaFontAdi, anaPt, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, kart.Metin ?? string.Empty, af, new Rectangle(icX, yAna, icW, anaH), yaziRenk,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                    TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
            }

            if (okunusVar)
            {
                int yOk = yAna + anaH + ara2;
                Color okRenk = kart.Hatali ? Color.FromArgb(157, 23, 77) : UstFusya;
                using (Font of = new Font("Segoe UI", okPt, FontStyle.Italic | FontStyle.Bold))
                {
                    TextRenderer.DrawText(g, okunusMetin, of, new Rectangle(icX, yOk, icW, okH), okRenk,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                        TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
                }
            }
        }

        private static void VektorIkonCiz(Graphics g, string kod, Rectangle box, Color zemin)
        {
            float cx = box.X + box.Width / 2f;
            float cy = box.Y + box.Height / 2f;
            float s = Math.Min(box.Width, box.Height);

            switch (kod)
            {
                case "elma":
                    using (SolidBrush sap = new SolidBrush(Color.FromArgb(120, 53, 15)))
                        g.FillRectangle(sap, cx - s * 0.05f, box.Y + s * 0.08f, s * 0.1f, s * 0.22f);
                    using (SolidBrush yap = new SolidBrush(Color.FromArgb(34, 197, 94)))
                        g.FillEllipse(yap, cx + s * 0.02f, box.Y + s * 0.06f, s * 0.26f, s * 0.16f);
                    using (SolidBrush kr = new SolidBrush(Color.FromArgb(225, 29, 72)))
                    {
                        g.FillEllipse(kr, cx - s * 0.38f, box.Y + s * 0.24f, s * 0.44f, s * 0.64f);
                        g.FillEllipse(kr, cx - s * 0.06f, box.Y + s * 0.24f, s * 0.44f, s * 0.64f);
                    }
                    using (SolidBrush pr = new SolidBrush(Color.FromArgb(135, 255, 255, 255)))
                        g.FillEllipse(pr, cx - s * 0.26f, box.Y + s * 0.34f, s * 0.12f, s * 0.22f);
                    break;

                case "muz":
                    using (Pen mp = new Pen(Color.FromArgb(234, 179, 8), Math.Max(4f, s * 0.2f)))
                    {
                        mp.StartCap = LineCap.Round;
                        mp.EndCap = LineCap.Round;
                        g.DrawArc(mp, box.X + s * 0.16f, box.Y + s * 0.08f, s * 0.72f, s * 0.72f, 15, 130);
                    }
                    using (SolidBrush uc = new SolidBrush(Color.FromArgb(120, 53, 15)))
                        g.FillEllipse(uc, box.X + s * 0.76f, box.Y + s * 0.28f, s * 0.12f, s * 0.12f);
                    break;

                case "cilek":
                    using (SolidBrush cb = new SolidBrush(Color.FromArgb(244, 63, 94)))
                    {
                        g.FillClosedCurve(cb, new PointF[]
                        {
                            new PointF(cx - s * 0.32f, box.Y + s * 0.28f),
                            new PointF(cx + s * 0.32f, box.Y + s * 0.28f),
                            new PointF(cx + s * 0.24f, box.Y + s * 0.72f),
                            new PointF(cx, box.Y + s * 0.90f),
                            new PointF(cx - s * 0.24f, box.Y + s * 0.72f)
                        });
                    }
                    using (SolidBrush yb = new SolidBrush(Color.FromArgb(22, 163, 74)))
                    {
                        g.FillEllipse(yb, cx - s * 0.28f, box.Y + s * 0.14f, s * 0.28f, s * 0.18f);
                        g.FillEllipse(yb, cx, box.Y + s * 0.14f, s * 0.28f, s * 0.18f);
                    }
                    using (SolidBrush th = new SolidBrush(Color.FromArgb(254, 240, 138)))
                    {
                        g.FillEllipse(th, cx - s * 0.14f, box.Y + s * 0.44f, s * 0.06f, s * 0.09f);
                        g.FillEllipse(th, cx + s * 0.08f, box.Y + s * 0.48f, s * 0.06f, s * 0.09f);
                        g.FillEllipse(th, cx - s * 0.03f, box.Y + s * 0.64f, s * 0.06f, s * 0.09f);
                    }
                    break;

                case "kalp":
                    using (SolidBrush kb = new SolidBrush(Color.FromArgb(230, 0, 126)))
                    {
                        g.FillEllipse(kb, cx - s * 0.40f, box.Y + s * 0.16f, s * 0.44f, s * 0.44f);
                        g.FillEllipse(kb, cx - s * 0.04f, box.Y + s * 0.16f, s * 0.44f, s * 0.44f);
                        g.FillPolygon(kb, new PointF[]
                        {
                            new PointF(cx - s * 0.37f, box.Y + s * 0.46f),
                            new PointF(cx + s * 0.37f, box.Y + s * 0.46f),
                            new PointF(cx, box.Y + s * 0.88f)
                        });
                    }
                    using (SolidBrush pr = new SolidBrush(Color.FromArgb(120, 255, 255, 255)))
                        g.FillEllipse(pr, cx - s * 0.28f, box.Y + s * 0.25f, s * 0.12f, s * 0.16f);
                    break;

                case "yildiz":
                    PointF[] yld = new PointF[10];
                    for (int i = 0; i < 10; i++)
                    {
                        double aci = -Math.PI / 2.0 + i * Math.PI / 5.0;
                        float r = (i % 2 == 0) ? s * 0.44f : s * 0.20f;
                        yld[i] = new PointF(cx + (float)Math.Cos(aci) * r, cy + (float)Math.Sin(aci) * r);
                    }
                    using (SolidBrush yb = new SolidBrush(Color.FromArgb(250, 204, 21))) g.FillPolygon(yb, yld);
                    using (Pen yp = new Pen(Color.FromArgb(217, 119, 6), 1.1f)) g.DrawPolygon(yp, yld);
                    break;

                case "ay":
                    using (SolidBrush ab = new SolidBrush(Color.FromArgb(250, 204, 21)))
                        g.FillEllipse(ab, cx - s * 0.38f, cy - s * 0.38f, s * 0.76f, s * 0.76f);
                    using (SolidBrush kes = new SolidBrush(zemin))
                        g.FillEllipse(kes, cx - s * 0.16f, cy - s * 0.42f, s * 0.62f, s * 0.62f);
                    break;

                case "gunes":
                    using (Pen rp = new Pen(Color.FromArgb(245, 158, 11), Math.Max(1.6f, s * 0.07f)))
                    {
                        rp.StartCap = LineCap.Round;
                        rp.EndCap = LineCap.Round;
                        for (int i = 0; i < 8; i++)
                        {
                            double aci = i * Math.PI / 4.0;
                            g.DrawLine(rp,
                                cx + (float)Math.Cos(aci) * s * 0.28f, cy + (float)Math.Sin(aci) * s * 0.28f,
                                cx + (float)Math.Cos(aci) * s * 0.44f, cy + (float)Math.Sin(aci) * s * 0.44f);
                        }
                    }
                    using (SolidBrush gb = new SolidBrush(Color.FromArgb(250, 204, 21)))
                        g.FillEllipse(gb, cx - s * 0.24f, cy - s * 0.24f, s * 0.48f, s * 0.48f);
                    break;

                case "su":
                    using (SolidBrush db = new SolidBrush(Color.FromArgb(14, 165, 233)))
                    {
                        g.FillPolygon(db, new PointF[]
                        {
                            new PointF(cx, box.Y + s * 0.10f),
                            new PointF(cx + s * 0.31f, box.Y + s * 0.56f),
                            new PointF(cx - s * 0.31f, box.Y + s * 0.56f)
                        });
                        g.FillEllipse(db, cx - s * 0.31f, box.Y + s * 0.38f, s * 0.62f, s * 0.50f);
                    }
                    using (SolidBrush pr = new SolidBrush(Color.FromArgb(165, 255, 255, 255)))
                        g.FillEllipse(pr, cx - s * 0.16f, box.Y + s * 0.48f, s * 0.10f, s * 0.20f);
                    break;

                case "sut":
                    Rectangle bd = new Rectangle((int)(cx - s * 0.26f), (int)(box.Y + s * 0.18f), (int)(s * 0.52f), (int)(s * 0.68f));
                    using (SolidBrush sb = new SolidBrush(Color.FromArgb(224, 242, 254))) g.FillRectangle(sb, bd);
                    using (SolidBrush st = new SolidBrush(Color.FromArgb(186, 230, 253)))
                        g.FillRectangle(st, bd.X + 2, bd.Y + (int)(bd.Height * 0.28f), Math.Max(1, bd.Width - 4), (int)(bd.Height * 0.70f));
                    using (Pen sp = new Pen(Color.FromArgb(14, 165, 233), 1.6f)) g.DrawRectangle(sp, bd);
                    break;

                case "bulut":
                    using (SolidBrush bb = new SolidBrush(Color.FromArgb(125, 211, 252)))
                    {
                        g.FillEllipse(bb, cx - s * 0.40f, cy - s * 0.08f, s * 0.40f, s * 0.36f);
                        g.FillEllipse(bb, cx - s * 0.22f, cy - s * 0.26f, s * 0.46f, s * 0.46f);
                        g.FillEllipse(bb, cx + s * 0.02f, cy - s * 0.08f, s * 0.38f, s * 0.36f);
                        g.FillRectangle(bb, cx - s * 0.22f, cy + s * 0.04f, s * 0.44f, s * 0.24f);
                    }
                    break;

                case "cicek":
                    using (SolidBrush yp = new SolidBrush(Color.FromArgb(244, 114, 182)))
                    {
                        for (int i = 0; i < 5; i++)
                        {
                            double aci = -Math.PI / 2.0 + i * (2.0 * Math.PI / 5.0);
                            g.FillEllipse(yp,
                                cx + (float)Math.Cos(aci) * s * 0.23f - s * 0.16f,
                                cy + (float)Math.Sin(aci) * s * 0.23f - s * 0.16f,
                                s * 0.32f, s * 0.32f);
                        }
                    }
                    using (SolidBrush ort = new SolidBrush(Color.FromArgb(250, 204, 21)))
                        g.FillEllipse(ort, cx - s * 0.13f, cy - s * 0.13f, s * 0.26f, s * 0.26f);
                    break;

                case "agac":
                    using (SolidBrush gv = new SolidBrush(Color.FromArgb(146, 64, 14)))
                        g.FillRectangle(gv, cx - s * 0.10f, box.Y + s * 0.56f, s * 0.20f, s * 0.32f);
                    using (SolidBrush ys = new SolidBrush(Color.FromArgb(34, 197, 94)))
                    {
                        g.FillEllipse(ys, cx - s * 0.34f, box.Y + s * 0.22f, s * 0.42f, s * 0.42f);
                        g.FillEllipse(ys, cx - s * 0.08f, box.Y + s * 0.22f, s * 0.42f, s * 0.42f);
                        g.FillEllipse(ys, cx - s * 0.24f, box.Y + s * 0.08f, s * 0.48f, s * 0.44f);
                    }
                    break;

                case "ev":
                case "okul":
                    using (SolidBrush dv = new SolidBrush(Color.FromArgb(254, 243, 199)))
                        g.FillRectangle(dv, cx - s * 0.34f, box.Y + s * 0.44f, s * 0.68f, s * 0.42f);
                    using (SolidBrush ct = new SolidBrush(kod == "okul" ? Color.FromArgb(230, 0, 126) : Color.FromArgb(225, 29, 72)))
                    {
                        g.FillPolygon(ct, new PointF[]
                        {
                            new PointF(cx, box.Y + s * 0.12f),
                            new PointF(cx + s * 0.44f, box.Y + s * 0.46f),
                            new PointF(cx - s * 0.44f, box.Y + s * 0.46f)
                        });
                    }
                    using (SolidBrush kp = new SolidBrush(Color.FromArgb(147, 51, 234)))
                        g.FillRectangle(kp, cx - s * 0.10f, box.Y + s * 0.60f, s * 0.20f, s * 0.26f);
                    break;

                case "kitap":
                    using (SolidBrush sl = new SolidBrush(Color.FromArgb(168, 85, 247)))
                        g.FillRectangle(sl, cx - s * 0.38f, box.Y + s * 0.22f, s * 0.37f, s * 0.56f);
                    using (SolidBrush sg = new SolidBrush(Color.FromArgb(236, 72, 153)))
                        g.FillRectangle(sg, cx + s * 0.01f, box.Y + s * 0.22f, s * 0.37f, s * 0.56f);
                    using (Pen cp = new Pen(Color.White, 1.5f))
                        g.DrawLine(cp, cx, box.Y + s * 0.22f, cx, box.Y + s * 0.78f);
                    break;

                case "kahve":
                    using (Pen kl = new Pen(Color.FromArgb(120, 53, 15), Math.Max(2f, s * 0.08f)))
                        g.DrawArc(kl, cx + s * 0.14f, box.Y + s * 0.38f, s * 0.24f, s * 0.28f, -90, 180);
                    using (SolidBrush fn = new SolidBrush(Color.FromArgb(146, 64, 14)))
                        g.FillRectangle(fn, cx - s * 0.30f, box.Y + s * 0.32f, s * 0.52f, s * 0.44f);
                    using (SolidBrush tb = new SolidBrush(Color.FromArgb(180, 83, 9)))
                        g.FillRectangle(tb, cx - s * 0.36f, box.Y + s * 0.76f, s * 0.64f, s * 0.09f);
                    using (Pen dm = new Pen(Color.FromArgb(147, 51, 234), 1.4f))
                    {
                        g.DrawLine(dm, cx - s * 0.14f, box.Y + s * 0.14f, cx - s * 0.14f, box.Y + s * 0.27f);
                        g.DrawLine(dm, cx + s * 0.02f, box.Y + s * 0.10f, cx + s * 0.02f, box.Y + s * 0.27f);
                    }
                    break;

                case "saat":
                    using (SolidBrush kb = new SolidBrush(Color.FromArgb(243, 232, 255)))
                        g.FillEllipse(kb, cx - s * 0.36f, cy - s * 0.36f, s * 0.72f, s * 0.72f);
                    using (Pen sp = new Pen(Color.FromArgb(147, 51, 234), Math.Max(1.8f, s * 0.07f)))
                    {
                        g.DrawEllipse(sp, cx - s * 0.36f, cy - s * 0.36f, s * 0.72f, s * 0.72f);
                        g.DrawLine(sp, cx, cy, cx, cy - s * 0.20f);
                        g.DrawLine(sp, cx, cy, cx + s * 0.16f, cy + s * 0.06f);
                    }
                    break;

                case "kalem":
                    GraphicsState gst = g.Save();
                    g.TranslateTransform(cx, cy);
                    g.RotateTransform(-38f);
                    using (SolidBrush sl = new SolidBrush(Color.FromArgb(244, 114, 182)))
                        g.FillRectangle(sl, -s * 0.42f, -s * 0.12f, s * 0.14f, s * 0.24f);
                    using (SolidBrush gv = new SolidBrush(Color.FromArgb(250, 204, 21)))
                        g.FillRectangle(gv, -s * 0.28f, -s * 0.12f, s * 0.48f, s * 0.24f);
                    using (SolidBrush ah = new SolidBrush(Color.FromArgb(253, 224, 180)))
                    {
                        g.FillPolygon(ah, new PointF[]
                        {
                            new PointF(s * 0.20f, -s * 0.12f),
                            new PointF(s * 0.42f, 0f),
                            new PointF(s * 0.20f, s * 0.12f)
                        });
                    }
                    using (SolidBrush uc = new SolidBrush(Color.FromArgb(59, 7, 100)))
                        g.FillEllipse(uc, s * 0.36f, -s * 0.03f, s * 0.06f, s * 0.06f);
                    g.Restore(gst);
                    break;

                case "semsiye":
                    using (SolidBrush kb = new SolidBrush(Color.FromArgb(230, 0, 126)))
                        g.FillPie(kb, cx - s * 0.40f, box.Y + s * 0.14f, s * 0.80f, s * 0.72f, 180, 180);
                    using (Pen sp = new Pen(Color.FromArgb(91, 10, 145), Math.Max(1.8f, s * 0.07f)))
                    {
                        g.DrawLine(sp, cx, box.Y + s * 0.50f, cx, box.Y + s * 0.80f);
                        g.DrawArc(sp, cx, box.Y + s * 0.72f, s * 0.16f, s * 0.16f, 0, 180);
                    }
                    break;

                case "kedi":
                case "kopek":
                    using (SolidBrush hb = new SolidBrush(kod == "kedi" ? Color.FromArgb(249, 115, 22) : Color.FromArgb(180, 83, 9)))
                    {
                        if (kod == "kedi")
                        {
                            g.FillPolygon(hb, new PointF[]
                            {
                                new PointF(cx - s * 0.36f, box.Y + s * 0.42f),
                                new PointF(cx - s * 0.32f, box.Y + s * 0.12f),
                                new PointF(cx - s * 0.08f, box.Y + s * 0.28f)
                            });
                            g.FillPolygon(hb, new PointF[]
                            {
                                new PointF(cx + s * 0.36f, box.Y + s * 0.42f),
                                new PointF(cx + s * 0.32f, box.Y + s * 0.12f),
                                new PointF(cx + s * 0.08f, box.Y + s * 0.28f)
                            });
                        }
                        else
                        {
                            g.FillEllipse(hb, cx - s * 0.44f, box.Y + s * 0.26f, s * 0.22f, s * 0.44f);
                            g.FillEllipse(hb, cx + s * 0.22f, box.Y + s * 0.26f, s * 0.22f, s * 0.44f);
                        }
                        g.FillEllipse(hb, cx - s * 0.34f, box.Y + s * 0.24f, s * 0.68f, s * 0.58f);
                    }
                    using (SolidBrush gz = new SolidBrush(Color.FromArgb(59, 7, 100)))
                    {
                        g.FillEllipse(gz, cx - s * 0.16f, box.Y + s * 0.44f, s * 0.09f, s * 0.10f);
                        g.FillEllipse(gz, cx + s * 0.07f, box.Y + s * 0.44f, s * 0.09f, s * 0.10f);
                    }
                    using (SolidBrush br = new SolidBrush(kod == "kedi" ? Color.FromArgb(244, 114, 182) : Color.FromArgb(59, 7, 100)))
                        g.FillEllipse(br, cx - s * 0.06f, box.Y + s * 0.58f, s * 0.12f, s * 0.09f);
                    break;

                case "muzik":
                    using (Pen mp = new Pen(UstOrkide, Math.Max(2f, s * 0.085f)))
                    {
                        mp.StartCap = LineCap.Round;
                        mp.EndCap = LineCap.Round;
                        g.DrawLine(mp, cx - s * 0.14f, box.Y + s * 0.70f, cx - s * 0.14f, box.Y + s * 0.22f);
                        g.DrawLine(mp, cx + s * 0.24f, box.Y + s * 0.62f, cx + s * 0.24f, box.Y + s * 0.14f);
                        g.DrawLine(mp, cx - s * 0.14f, box.Y + s * 0.22f, cx + s * 0.24f, box.Y + s * 0.14f);
                    }
                    using (SolidBrush nb = new SolidBrush(UstFusya))
                    {
                        g.FillEllipse(nb, cx - s * 0.34f, box.Y + s * 0.60f, s * 0.24f, s * 0.19f);
                        g.FillEllipse(nb, cx + s * 0.04f, box.Y + s * 0.52f, s * 0.24f, s * 0.19f);
                    }
                    break;

                case "deniz":
                    using (Pen dp = new Pen(Color.FromArgb(2, 132, 199), Math.Max(2f, s * 0.09f)))
                    {
                        dp.StartCap = LineCap.Round;
                        dp.EndCap = LineCap.Round;
                        g.DrawBezier(dp,
                            cx - s * 0.40f, cy - s * 0.08f,
                            cx - s * 0.15f, cy - s * 0.28f,
                            cx + s * 0.15f, cy + s * 0.12f,
                            cx + s * 0.40f, cy - s * 0.08f);
                        g.DrawBezier(dp,
                            cx - s * 0.40f, cy + s * 0.18f,
                            cx - s * 0.15f, cy - s * 0.02f,
                            cx + s * 0.15f, cy + s * 0.38f,
                            cx + s * 0.40f, cy + s * 0.18f);
                    }
                    break;

                case "gulumse":
                    using (SolidBrush yb = new SolidBrush(Color.FromArgb(250, 204, 21)))
                        g.FillEllipse(yb, cx - s * 0.38f, cy - s * 0.38f, s * 0.76f, s * 0.76f);
                    using (SolidBrush yk = new SolidBrush(Color.FromArgb(255, 135, 180)))
                    {
                        g.FillEllipse(yk, cx - s * 0.28f, cy + s * 0.02f, s * 0.14f, s * 0.09f);
                        g.FillEllipse(yk, cx + s * 0.14f, cy + s * 0.02f, s * 0.14f, s * 0.09f);
                    }
                    using (SolidBrush gz = new SolidBrush(Color.FromArgb(59, 7, 100)))
                    {
                        g.FillEllipse(gz, cx - s * 0.18f, cy - s * 0.14f, s * 0.09f, s * 0.10f);
                        g.FillEllipse(gz, cx + s * 0.09f, cy - s * 0.14f, s * 0.09f, s * 0.10f);
                    }
                    using (Pen sp = new Pen(Color.FromArgb(59, 7, 100), Math.Max(1.6f, s * 0.06f)))
                    {
                        sp.StartCap = LineCap.Round;
                        sp.EndCap = LineCap.Round;
                        g.DrawArc(sp, cx - s * 0.18f, cy - s * 0.06f, s * 0.36f, s * 0.28f, 15, 150);
                    }
                    break;

                case "arkadas":
                    using (SolidBrush p1 = new SolidBrush(CtaOrkide))
                    {
                        g.FillEllipse(p1, cx - s * 0.32f, box.Y + s * 0.20f, s * 0.26f, s * 0.26f);
                        g.FillPie(p1, cx - s * 0.44f, box.Y + s * 0.48f, s * 0.50f, s * 0.56f, 180, 180);
                    }
                    using (SolidBrush p2 = new SolidBrush(UstFusya))
                    {
                        g.FillEllipse(p2, cx + s * 0.06f, box.Y + s * 0.22f, s * 0.26f, s * 0.26f);
                        g.FillPie(p2, cx - s * 0.06f, box.Y + s * 0.50f, s * 0.50f, s * 0.56f, 180, 180);
                    }
                    break;

                case "pilav":
                    using (SolidBrush pl = new SolidBrush(Color.FromArgb(248, 250, 252)))
                        g.FillEllipse(pl, cx - s * 0.34f, box.Y + s * 0.24f, s * 0.68f, s * 0.42f);
                    using (Pen pkp = new Pen(Color.FromArgb(203, 213, 225), 1.2f))
                        g.DrawEllipse(pkp, cx - s * 0.34f, box.Y + s * 0.24f, s * 0.68f, s * 0.42f);
                    using (SolidBrush ks = new SolidBrush(UstFusya))
                        g.FillPie(ks, cx - s * 0.38f, box.Y + s * 0.20f, s * 0.76f, s * 0.66f, 0, 180);
                    break;

                case "ruya":
                    using (SolidBrush rb = new SolidBrush(Color.FromArgb(216, 180, 254)))
                    {
                        g.FillEllipse(rb, cx - s * 0.36f, box.Y + s * 0.22f, s * 0.34f, s * 0.30f);
                        g.FillEllipse(rb, cx - s * 0.16f, box.Y + s * 0.12f, s * 0.38f, s * 0.36f);
                        g.FillEllipse(rb, cx + s * 0.06f, box.Y + s * 0.24f, s * 0.30f, s * 0.28f);
                        g.FillEllipse(rb, cx - s * 0.20f, box.Y + s * 0.56f, s * 0.16f, s * 0.14f);
                        g.FillEllipse(rb, cx - s * 0.34f, box.Y + s * 0.72f, s * 0.10f, s * 0.10f);
                    }
                    break;
            }
        }

        private void JokerButonStilVer(Button btn, Color vurgu, Func<bool> aktifMi, Func<bool> stokVarMi)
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
                if (cr.Width <= 4 || cr.Height <= 4) return;

                using (SolidBrush dis = new SolidBrush(InciBeyaz)) g.FillRectangle(dis, cr);

                bool aktif = aktifMi();
                bool stokVar = stokVarMi();
                Rectangle br = new Rectangle(0, 0, cr.Width - 1, cr.Height - 1);

                using (GraphicsPath gp = YuvarlakYol(br, 12))
                {
                    if (aktif)
                    {
                        using (LinearGradientBrush gb = UcRenkFirca(br, CtaPembe, vurgu, UstMor, 0f))
                        {
                            g.FillPath(gb, gp);
                        }
                        using (Pen p = new Pen(Color.White, 1.6f)) g.DrawPath(p, gp);
                    }
                    else if (stokVar)
                    {
                        using (LinearGradientBrush gb = new LinearGradientBrush(br,
                            hover ? Color.FromArgb(255, 224, 244) : Color.FromArgb(255, 244, 252),
                            hover ? Color.FromArgb(244, 212, 255) : Color.FromArgb(247, 232, 255),
                            LinearGradientMode.Horizontal))
                        {
                            g.FillPath(gb, gp);
                        }
                        using (Pen p = new Pen(hover ? vurgu : KenarOrkide, hover ? 1.8f : 1.2f)) g.DrawPath(p, gp);
                    }
                    else
                    {
                        using (SolidBrush sb = new SolidBrush(Color.FromArgb(248, 242, 250))) g.FillPath(sb, gp);
                        using (Pen p = new Pen(Color.FromArgb(228, 206, 236), 1.1f)) g.DrawPath(p, gp);
                    }
                }

                Color ikonRenk = aktif ? SimBeyaz : (stokVar ? vurgu : Color.FromArgb(186, 152, 200));
                YildizCiz(g, 18, br.Height / 2f, aktif ? 5.6f : 4.6f, ikonRenk, aktif);

                Color yaziRenk = aktif ? Color.White : (stokVar ? YaziMurdum : Color.FromArgb(148, 112, 162));
                TextRenderer.DrawText(g, btn.Text, btn.Font, new Rectangle(28, 0, br.Width - 36, br.Height), yaziRenk,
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

        // ==================== YARDIMCI ÇİZİM METOTLARI ====================
        private static Color Parlat(Color c, int artis)
        {
            return Color.FromArgb(c.A,
                Math.Min(255, c.R + artis),
                Math.Min(255, c.G + artis),
                Math.Min(255, c.B + artis));
        }

        private static void KartGolgesiCiz(Graphics g, Control ctrl, int yaricap)
        {
            Rectangle gr = new Rectangle(ctrl.Left + 2, ctrl.Top + 6, ctrl.Width, ctrl.Height);
            using (GraphicsPath gp = YuvarlakYol(gr, yaricap))
            using (SolidBrush sb = new SolidBrush(Color.FromArgb(28, 91, 10, 145)))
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
            Rectangle guvenli = new Rectangle(rect.X, rect.Y, Math.Max(1, rect.Width), Math.Max(1, rect.Height));
            LinearGradientBrush b = new LinearGradientBrush(guvenli, c1, c3, aci);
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