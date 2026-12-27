using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;

namespace KoreceHafizaOyunu
{
    public partial class Form2 : Form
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
        private static readonly Color YaziGovde = Color.FromArgb(74, 20, 96);        // #4A1460
        private static readonly Color YaziSoluk = Color.FromArgb(130, 72, 156);      // #82489C

        private static readonly Color SimBeyaz = Color.FromArgb(255, 255, 255);
        private static readonly Color SimLila = Color.FromArgb(245, 208, 254);
        private static readonly Color SimBuz = Color.FromArgb(224, 231, 255);

        private readonly string _kullaniciAdi;
        private Veritabani.OyuncuEnvanterBilgisi _envanter = new Veritabani.OyuncuEnvanterBilgisi { SeciliTema = "orkide" };
        private int _acikKartSayisi = 0;
        private int _toplamKartSayisi = 16;
        private int _toplamOyun = 0;
        private int _enYuksekPuan = 0;
        private readonly int[] _seviyeRekorlari = new int[5]; // 1..4 arası

        private Timer _pariltiTimer;
        private float _pariltiFaz = 0f;

        public Form2() : this("Misafir")
        {
        }

        public Form2(string kullaniciAdi)
        {
            _kullaniciAdi = string.IsNullOrWhiteSpace(kullaniciAdi) ? "Misafir" : kullaniciAdi.Trim();
            InitializeComponent();
            StilVeOlaylariBagla();
            this.Load += Form2_Load;
            this.VisibleChanged += Form2_VisibleChanged;
            this.FormClosed += Form2_FormClosed;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            if (this.DesignMode) return;

            lblHosgeldin.Text = $"Hoş geldin, {_kullaniciAdi}! Bugün hangi seviyede oynamak istersin?";
            SeviyeleriYukle();
            VerileriYenile();

            _pariltiTimer = new Timer();
            _pariltiTimer.Interval = 95;
            _pariltiTimer.Tick += delegate
            {
                if (this.IsDisposed || !this.Visible) return;
                _pariltiFaz += 0.16f;
                pnlUst.Invalidate();
                pnlOzet.Invalidate(new Rectangle(12, 108, pnlOzet.Width - 24, 32));
                pnlOyunKarti.Invalidate(new Rectangle(24, 196, 448, 162));
            };
            _pariltiTimer.Start();
        }

        private void Form2_VisibleChanged(object sender, EventArgs e)
        {
            if (_pariltiTimer == null) return;
            if (this.Visible) _pariltiTimer.Start();
            else _pariltiTimer.Stop();
        }

        private void Form2_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (_pariltiTimer != null)
            {
                _pariltiTimer.Stop();
                _pariltiTimer.Dispose();
                _pariltiTimer = null;
            }
        }

        private void SeviyeleriYukle()
        {
            cmbSeviye.Items.Clear();
            try
            {
                if (Veritabani.TumSeviyeler != null)
                {
                    foreach (object s in Veritabani.TumSeviyeler)
                    {
                        if (s != null)
                        {
                            cmbSeviye.Items.Add(s.ToString());
                        }
                    }
                }
            }
            catch
            {
                // Yedek seviye listesi aşağıda yüklenecek
            }

            if (cmbSeviye.Items.Count == 0)
            {
                cmbSeviye.Items.Add("Seviye 1 - Kolay (3x2)");
                cmbSeviye.Items.Add("Seviye 2 - Orta (3x4)");
                cmbSeviye.Items.Add("Seviye 3 - Zor (4x4)");
                cmbSeviye.Items.Add("Seviye 4 - Uzman (6x4)");
            }

            cmbSeviye.SelectedIndex = 0;
        }

        private void VerileriYenile()
        {
            _toplamOyun = 0;
            _enYuksekPuan = 0;
            for (int i = 0; i < _seviyeRekorlari.Length; i++) _seviyeRekorlari[i] = 0;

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
                Dictionary<string, int> kartlar = Veritabani.SahipOlunanKartlariGetir(_kullaniciAdi);
                _acikKartSayisi = kartlar != null ? kartlar.Count : 0;
                _toplamKartSayisi = (Veritabani.TumKartlar != null && Veritabani.TumKartlar.Count > 0)
                    ? Veritabani.TumKartlar.Count
                    : 16;
            }
            catch
            {
                _acikKartSayisi = 0;
                _toplamKartSayisi = 16;
            }

            try
            {
                using (SQLiteConnection baglanti = new SQLiteConnection(Veritabani.dbYolu))
                {
                    baglanti.Open();
                    using (SQLiteCommand cmd = new SQLiteCommand(
                        "SELECT Seviye, Puan FROM Skorlar WHERE KullaniciAdi = @k", baglanti))
                    {
                        cmd.Parameters.AddWithValue("@k", _kullaniciAdi);
                        using (SQLiteDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                _toplamOyun++;
                                int puan = 0;
                                if (!dr.IsDBNull(1))
                                {
                                    int.TryParse(Convert.ToString(dr.GetValue(1)), out puan);
                                }
                                if (puan > _enYuksekPuan) _enYuksekPuan = puan;

                                string sevStr = dr.IsDBNull(0) ? string.Empty : Convert.ToString(dr.GetValue(0));
                                int sevNo = SeviyeNoCoz(sevStr);
                                if (sevNo >= 1 && sevNo <= 4 && puan > _seviyeRekorlari[sevNo])
                                {
                                    _seviyeRekorlari[sevNo] = puan;
                                }
                            }
                        }
                    }
                }
            }
            catch
            {
                // Skor tablosu boşsa veya okunamadıysa varsayılan 0 değerleri kalır
            }

            lblBakiye.Text = $"Bakiye: {_envanter.Bakiye} Puan";
            lblBakiye.Invalidate();
            pnlOyunKarti.Invalidate();
            pnlOzet.Invalidate();
            btnMagaza.Invalidate();
        }

        private static int SeviyeNoCoz(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin)) return 0;
            string s = metin.ToLowerInvariant();
            if (s.Contains("6x4") || s.Contains("4x6") || s.Contains("uzman") || s.Contains("seviye 4") || s == "4") return 4;
            if (s.Contains("4x4") || s.Contains("zor") || s.Contains("seviye 3") || s == "3") return 3;
            if (s.Contains("3x4") || s.Contains("4x3") || s.Contains("orta") || s.Contains("seviye 2") || s == "2") return 2;
            if (s.Contains("3x2") || s.Contains("2x3") || s.Contains("kolay") || s.Contains("seviye 1") || s == "1") return 1;
            return 0;
        }

        // ==================== OLAYLAR & STİL KURULUMU ====================
        private void StilVeOlaylariBagla()
        {
            CiftTamponAc(this);
            CiftTamponAc(pnlUst);
            CiftTamponAc(lblBaslik);
            CiftTamponAc(lblHosgeldin);
            CiftTamponAc(lblBakiye);
            CiftTamponAc(pnlGovde);
            CiftTamponAc(pnlOyunKarti);
            CiftTamponAc(pnlOzet);
            CiftTamponAc(pnlMenu);

            pnlUst.Paint += PnlUst_Paint;
            lblBaslik.Paint += delegate (object s, PaintEventArgs e) { UstBarLabelCiz(e.Graphics, lblBaslik, true); };
            lblHosgeldin.Paint += delegate (object s, PaintEventArgs e) { UstBarLabelCiz(e.Graphics, lblHosgeldin, false); };
            lblBakiye.Paint += LblBakiye_Paint;
            lblBakiye.Click += btnMagaza_Click;

            BaslikButonuStilVer(btnCikis);
            btnCikis.Click += btnCikis_Click;

            pnlGovde.Paint += PnlGovde_Paint;
            pnlOyunKarti.Paint += PnlOyunKarti_Paint;
            pnlOzet.Paint += PnlOzet_Paint;
            pnlMenu.Paint += PnlMenu_Paint;

            cmbSeviye.DrawItem += CmbSeviye_DrawItem;
            cmbSeviye.SelectedIndexChanged += delegate { pnlOyunKarti.Invalidate(); };

            AnaCtaButonStilVer(btnBasla);
            btnBasla.Click += btnBasla_Click;

            MenuKartButonStilVer(btnMagaza, "magaza", "Simli Mağaza & Koleksiyon",
                "Şans kutuları aç, 16 kartı topla, joker & tema al", true);
            MenuKartButonStilVer(btnIstatistik, "grafik", "İstatistikler & Grafikler",
                "Oyun geçmişini, doğruluk ve seviye grafiklerini incele", false);
            MenuKartButonStilVer(btnSkorlar, "kupa", "Kürsü, Rozetler & Sözlük",
                "Şampiyonlar listesi, başarımlar, kelimeler ve kurallar", false);

            btnMagaza.Click += btnMagaza_Click;
            btnIstatistik.Click += btnIstatistik_Click;
            btnSkorlar.Click += btnSkorlar_Click;
        }

        // ==================== FORM GEÇİŞLERİ ====================
        private void btnBasla_Click(object sender, EventArgs e)
        {
            int seviyeNo = Math.Max(1, Math.Min(4, cmbSeviye.SelectedIndex + 1));

            this.Hide();
            try
            {
                using (Form3 oyun = new Form3(_kullaniciAdi, seviyeNo))
                {
                    oyun.Owner = this;
                    oyun.StartPosition = FormStartPosition.CenterScreen;
                    oyun.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MesajFormu.Hata("Oyun Açılamadı", "Oyun ekranı başlatılırken bir hata oluştu:\n" + ex.Message);
            }
            finally
            {
                if (!this.IsDisposed && !this.Disposing)
                {
                    this.Show();
                    this.Activate();
                    VerileriYenile();
                }
            }
        }

        private void btnMagaza_Click(object sender, EventArgs e)
        {
            try
            {
                using (Form6 magaza = new Form6(_kullaniciAdi))
                {
                    magaza.StartPosition = FormStartPosition.CenterParent;
                    magaza.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MesajFormu.Hata("Mağaza Açılamadı", "Mağaza ekranı yüklenirken bir hata oluştu:\n" + ex.Message);
            }
            finally
            {
                if (!this.IsDisposed) VerileriYenile();
            }
        }

        private void btnIstatistik_Click(object sender, EventArgs e)
        {
            try
            {
                using (Form4 istatistik = new Form4(_kullaniciAdi))
                {
                    istatistik.StartPosition = FormStartPosition.CenterParent;
                    istatistik.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MesajFormu.Hata("İstatistikler Açılamadı", "İstatistik ekranı açılırken bir hata oluştu:\n" + ex.Message);
            }
            finally
            {
                if (!this.IsDisposed) VerileriYenile();
            }
        }

        private void btnSkorlar_Click(object sender, EventArgs e)
        {
            try
            {
                using (Form5 skorlar = new Form5(_kullaniciAdi))
                {
                    skorlar.StartPosition = FormStartPosition.CenterParent;
                    skorlar.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MesajFormu.Hata("Ekran Açılamadı", "Kürsü / sözlük ekranı açılırken bir hata oluştu:\n" + ex.Message);
            }
            finally
            {
                if (!this.IsDisposed) VerileriYenile();
            }
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            if (MesajFormu.Onay("Çıkış Yap", "Hesabından çıkıp giriş ekranına dönmek istiyor musun?") == DialogResult.Yes)
            {
                if (this.Owner != null && !this.Owner.IsDisposed)
                {
                    this.Owner.Show();
                    this.Owner.Activate();
                }
                else
                {
                    Form1 giris = new Form1();
                    giris.Show();
                }
                this.Close();
            }
        }

        // ==================== ÖZEL ÇİZİMLER (VIVID ORCHID & GLITTER) ====================
        private void PnlUst_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            KaliteAyarla(g);
            Rectangle r = pnlUst.ClientRectangle;
            if (r.Width <= 1 || r.Height <= 1) return;

            GradyanDoldur(g, r, UstMor, UstOrkide, UstFusya, 0f);

            using (SolidBrush bokeh = new SolidBrush(Color.FromArgb(30, 255, 255, 255)))
            {
                g.FillEllipse(bokeh, -26, -24, 126, 126);
                g.FillEllipse(bokeh, r.Width / 2 - 58, -32, 114, 114);
                g.FillEllipse(bokeh, r.Width - 134, -22, 130, 130);
            }

            float p1 = 0.65f + 0.35f * (float)Math.Sin(_pariltiFaz);
            float p2 = 0.65f + 0.35f * (float)Math.Sin(_pariltiFaz + 1.9f);
            float p3 = 0.65f + 0.35f * (float)Math.Sin(_pariltiFaz + 3.6f);

            YildizCiz(g, 290, 24, 6.2f * p1, Color.FromArgb(240, SimBeyaz), true);
            YildizCiz(g, 434, 52, 5f * p2, Color.FromArgb(225, SimLila), false);
            YildizCiz(g, 586, 26, 7f * p3, Color.FromArgb(240, SimBeyaz), true);
            YildizCiz(g, 616, 56, 4.4f * p1, Color.FromArgb(215, SimBuz), false);
            YildizCiz(g, r.Width - 22, 18, 4.8f * p2, Color.FromArgb(225, SimLila), false);

            using (SolidBrush toz = new SolidBrush(Color.FromArgb(190, 255, 255, 255)))
            {
                g.FillEllipse(toz, 344, 18, 3, 3);
                g.FillEllipse(toz, 514, 24, 2.8f, 2.8f);
                g.FillEllipse(toz, 562, 54, 3, 3);
                g.FillEllipse(toz, 622, 18, 2.6f, 2.6f);
            }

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
                Rectangle golge = new Rectangle(1, 2, lbl.Width, lbl.Height);
                TextRenderer.DrawText(g, lbl.Text, lbl.Font, golge, Color.FromArgb(72, 59, 7, 100),
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            }
            TextRenderer.DrawText(g, lbl.Text, lbl.Font, lbl.ClientRectangle, lbl.ForeColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
        }

        private void LblBakiye_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            KaliteAyarla(g);
            Rectangle pr = new Rectangle(-lblBakiye.Left, -lblBakiye.Top, pnlUst.Width, pnlUst.Height);
            using (LinearGradientBrush bg = UcRenkFirca(pr, UstMor, UstOrkide, UstFusya, 0f))
            {
                g.FillRectangle(bg, lblBakiye.ClientRectangle);
            }

            Rectangle hap = new Rectangle(0, 0, lblBakiye.Width - 1, lblBakiye.Height - 1);
            using (GraphicsPath gp = YuvarlakYol(hap, 17))
            using (SolidBrush dolgu = new SolidBrush(Color.FromArgb(62, 255, 255, 255)))
            using (Pen kenar = new Pen(Color.FromArgb(182, 255, 255, 255), 1.3f))
            {
                g.FillPath(dolgu, gp);
                g.DrawPath(kenar, gp);
            }

            YildizCiz(g, 18, hap.Height / 2, 5.5f, Color.FromArgb(255, 253, 224, 71), true);
            TextRenderer.DrawText(g, lblBakiye.Text, lblBakiye.Font, new Rectangle(24, 0, hap.Width - 30, hap.Height), Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }

        private void PnlGovde_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            KaliteAyarla(g);
            Rectangle r = pnlGovde.ClientRectangle;
            if (r.Width <= 1 || r.Height <= 1) return;

            GradyanDoldur(g, r, ZeminPembe, ZeminOrta, ZeminLila, 32f);

            // Yumuşak kart gölgeleri
            KartGolgesiCiz(g, pnlOyunKarti, 20);
            KartGolgesiCiz(g, pnlMenu, 20);

            // Köşe sim yıldızları
            YildizCiz(g, 12, 18, 4.4f, Color.FromArgb(190, CtaPembe), false);
            YildizCiz(g, r.Width - 12, r.Height - 14, 5f, Color.FromArgb(190, CtaOrkide), false);
        }

        private void PnlOyunKarti_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            KaliteAyarla(g);
            Rectangle r = pnlOyunKarti.ClientRectangle;
            if (r.Width <= 1 || r.Height <= 1) return;

            using (SolidBrush dis = new SolidBrush(ZeminOrta)) g.FillRectangle(dis, r);

            Rectangle kr = new Rectangle(0, 0, r.Width - 1, r.Height - 1);
            using (GraphicsPath gp = YuvarlakYol(kr, 20))
            {
                using (SolidBrush zb = new SolidBrush(InciBeyaz)) g.FillPath(zb, gp);
                g.SetClip(gp);
                Rectangle ust = new Rectangle(0, 0, r.Width, 8);
                using (LinearGradientBrush ub = UcRenkFirca(ust, CtaPembe, CtaOrkide, UstMor, 0f)) g.FillRectangle(ub, ust);
                g.ResetClip();
                using (Pen p = new Pen(KenarOrkide, 1.5f)) g.DrawPath(p, gp);
            }

            // Üst hap rozet
            Rectangle rozet = new Rectangle(28, 24, 108, 22);
            using (GraphicsPath rp = YuvarlakYol(rozet, 11))
            using (LinearGradientBrush rb = new LinearGradientBrush(rozet,
                Color.FromArgb(255, 228, 245), Color.FromArgb(240, 214, 255), LinearGradientMode.Horizontal))
            {
                g.FillPath(rb, rp);
            }
            using (Font fRoz = new Font("Segoe UI", 7.4F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, "OYUN ALANI", fRoz, rozet, UstMor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }

            YildizCiz(g, r.Width - 34, 34, 6.2f, CtaPembe, true);
            YildizCiz(g, r.Width - 56, 50, 4f, CtaOrkide, false);

            using (Font fBas = new Font("Segoe UI", 16.5F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, "Seviye Seç ve Başla", fBas, new Rectangle(28, 52, 410, 32), YaziMurdum,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
            using (Font fAlt = new Font("Segoe UI", 8.8F, FontStyle.Regular))
            {
                TextRenderer.DrawText(g, "Kart çiftlerini ne kadar az hamlede bulursan o kadar çok puan kazanırsın!",
                    fAlt, new Rectangle(28, 84, 440, 20), YaziSoluk,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            }

            using (Font fEt = new Font("Segoe UI", 9.1F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, "Zorluk Seviyesi", fEt, new Rectangle(28, 118, 200, 20), YaziMurdum,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }

            // ComboBox etrafında hafif parlak çerçeve
            Rectangle cmbDis = new Rectangle(cmbSeviye.Left - 2, cmbSeviye.Top - 2, cmbSeviye.Width + 4, cmbSeviye.Height + 4);
            using (GraphicsPath cp = YuvarlakYol(cmbDis, 10))
            using (Pen cpen = new Pen(CtaOrkide, 1.4f))
            {
                g.DrawPath(cpen, cp);
            }

            // ==================== SEÇİLİ SEVİYE ÖN İZLEME KUTUSU ====================
            int sevNo = Math.Max(1, Math.Min(4, cmbSeviye.SelectedIndex + 1));
            int satir, sutun;
            string zorlukEtiketi, seviyeBaslik, ipucu;
            switch (sevNo)
            {
                case 2:
                    satir = 3; sutun = 4; zorlukEtiketi = "DENGELİ";
                    seviyeBaslik = "Seviye 2 • 3×4"; ipucu = "12 kart • 6 Korece kelime çifti";
                    break;
                case 3:
                    satir = 4; sutun = 4; zorlukEtiketi = "HEYECANLI";
                    seviyeBaslik = "Seviye 3 • 4×4"; ipucu = "16 kart • 8 Korece kelime çifti";
                    break;
                case 4:
                    satir = 4; sutun = 6; zorlukEtiketi = "USTA İŞİ";
                    seviyeBaslik = "Seviye 4 • 6×4"; ipucu = "24 kart • 12 Korece kelime çifti";
                    break;
                default:
                    satir = 2; sutun = 3; zorlukEtiketi = "BAŞLANGIÇ";
                    seviyeBaslik = "Seviye 1 • 3×2"; ipucu = "6 kart • 3 Korece kelime çifti";
                    break;
            }

            Rectangle onizleme = new Rectangle(28, 198, 440, 158);
            using (GraphicsPath op = YuvarlakYol(onizleme, 16))
            {
                using (LinearGradientBrush ob = UcRenkFirca(onizleme,
                    Color.FromArgb(255, 244, 251), Color.FromArgb(248, 230, 255), Color.FromArgb(255, 236, 247), 20f))
                {
                    g.FillPath(ob, op);
                }
                using (Pen open = new Pen(Color.FromArgb(224, 156, 242), 1.3f)) g.DrawPath(open, op);
            }

            // Sol: Canlı Mini Kart Izgarası
            Rectangle izgarAlan = new Rectangle(onizleme.X + 18, onizleme.Y + 18, 152, 122);
            using (GraphicsPath iap = YuvarlakYol(izgarAlan, 12))
            using (SolidBrush iab = new SolidBrush(Color.FromArgb(245, 224, 252)))
            {
                g.FillPath(iab, iap);
            }

            int pad = 10;
            int gap = sutun >= 6 ? 4 : 6;
            int cellW = (izgarAlan.Width - pad * 2 - gap * (sutun - 1)) / sutun;
            int cellH = (izgarAlan.Height - pad * 2 - gap * (satir - 1)) / satir;
            int totalW = cellW * sutun + gap * (sutun - 1);
            int totalH = cellH * satir + gap * (satir - 1);
            int startX = izgarAlan.X + (izgarAlan.Width - totalW) / 2;
            int startY = izgarAlan.Y + (izgarAlan.Height - totalH) / 2;

            Veritabani.TemaTanimi aktifTema = Veritabani.TemaBilgisiGetir(_envanter.SeciliTema);
            for (int rr = 0; rr < satir; rr++)
            {
                for (int cc = 0; cc < sutun; cc++)
                {
                    Rectangle mc = new Rectangle(startX + cc * (cellW + gap), startY + rr * (cellH + gap), cellW, cellH);
                    using (GraphicsPath mcp = YuvarlakYol(mc, Math.Min(6, Math.Min(cellW, cellH) / 3)))
                    using (LinearGradientBrush mcb = new LinearGradientBrush(mc, aktifTema.Renk1, aktifTema.Renk2, LinearGradientMode.ForwardDiagonal))
                    {
                        g.FillPath(mcb, mcp);
                        using (Pen mpen = new Pen(Color.FromArgb(160, 255, 255, 255), 0.9f)) g.DrawPath(mpen, mcp);
                    }
                }
            }

            // Sağ: Seviye Bilgisi & Kişisel Rekor
            int sagX = izgarAlan.Right + 20;
            int sagW = onizleme.Right - sagX - 16;

            Rectangle zRozet = new Rectangle(sagX, onizleme.Y + 22, 92, 22);
            using (GraphicsPath zrp = YuvarlakYol(zRozet, 11))
            using (LinearGradientBrush zrb = new LinearGradientBrush(zRozet, CtaPembe, CtaOrkide, LinearGradientMode.Horizontal))
            {
                g.FillPath(zrb, zrp);
            }
            using (Font fZ = new Font("Segoe UI", 7.3F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, zorlukEtiketi, fZ, zRozet, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }

            float sp = 0.65f + 0.35f * (float)Math.Sin(_pariltiFaz * 1.1f);
            YildizCiz(g, onizleme.Right - 22, onizleme.Y + 32, 5.4f * sp, CtaPembe, true);

            using (Font fSb = new Font("Segoe UI", 13.5F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, seviyeBaslik, fSb, new Rectangle(sagX, onizleme.Y + 50, sagW, 28), YaziMurdum,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
            using (Font fIp = new Font("Segoe UI", 9.1F, FontStyle.Regular))
            {
                TextRenderer.DrawText(g, ipucu, fIp, new Rectangle(sagX, onizleme.Y + 78, sagW, 22), YaziGovde,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }

            Rectangle rekRect = new Rectangle(sagX, onizleme.Y + 106, sagW, 30);
            using (GraphicsPath rekp = YuvarlakYol(rekRect, 10))
            using (SolidBrush rekb = new SolidBrush(Color.White))
            using (Pen rekpen = new Pen(KenarOrkide, 1.1f))
            {
                g.FillPath(rekb, rekp);
                g.DrawPath(rekpen, rekp);
            }
            int rekor = _seviyeRekorlari[sevNo];
            string rekMetin = rekor > 0 ? $"Bu Seviye Rekorun: {rekor} Puan" : "Bu seviyede henüz rekor yok";
            using (Font fRek = new Font("Segoe UI", 8.4F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, rekMetin, fRek, Rectangle.Inflate(rekRect, -8, 0),
                    rekor > 0 ? UstFusya : YaziSoluk,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            }

            // ==================== AKTİF TEMA & JOKER ÇANTASI ŞERİDİ ====================
            Rectangle serit = new Rectangle(28, 372, 440, 74);
            using (GraphicsPath spath = YuvarlakYol(serit, 15))
            {
                using (SolidBrush sb = new SolidBrush(Color.FromArgb(255, 248, 253))) g.FillPath(sb, spath);
                using (Pen spen = new Pen(KenarOrkide, 1.2f)) g.DrawPath(spen, spath);
            }

            // Mini Tema Kartı
            Rectangle swatch = new Rectangle(serit.X + 12, serit.Y + 12, 40, 50);
            using (GraphicsPath swp = YuvarlakYol(swatch, 8))
            using (LinearGradientBrush swb = UcRenkFirca(swatch, aktifTema.Renk1, aktifTema.Renk2, aktifTema.Renk3, 45f))
            {
                g.FillPath(swb, swp);
                using (Pen swpen = new Pen(aktifTema.KenarRenk, 1.4f)) g.DrawPath(swpen, swp);
            }
            YildizCiz(g, swatch.X + swatch.Width / 2f, swatch.Y + swatch.Height / 2f, 5f, SimBeyaz, true);

            using (Font ftEt = new Font("Segoe UI", 7.1F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, "AKTİF TEMA", ftEt, new Rectangle(swatch.Right + 10, serit.Y + 16, 130, 16), YaziSoluk,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
            using (Font ftAd = new Font("Segoe UI", 9.6F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, aktifTema.Ad, ftAd, new Rectangle(swatch.Right + 10, serit.Y + 32, 134, 24), YaziMurdum,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            }

            // Sağda 3 Joker Sayacı
            int jx = serit.X + 206;
            JokerRozetCiz(g, new Rectangle(jx, serit.Y + 15, 68, 44), "SÜRE", _envanter.JokerZaman, Color.FromArgb(236, 72, 153));
            JokerRozetCiz(g, new Rectangle(jx + 76, serit.Y + 15, 68, 44), "DİKİZ", _envanter.JokerDikiz, Color.FromArgb(168, 36, 230));
            JokerRozetCiz(g, new Rectangle(jx + 152, serit.Y + 15, 68, 44), "KALKAN", _envanter.JokerKalkan, UstMor);
        }

        private void JokerRozetCiz(Graphics g, Rectangle r, string etiket, int adet, Color vurgu)
        {
            using (GraphicsPath gp = YuvarlakYol(r, 10))
            using (SolidBrush sb = new SolidBrush(Color.White))
            using (Pen p = new Pen(Color.FromArgb(228, 178, 244), 1.1f))
            {
                g.FillPath(sb, gp);
                g.DrawPath(p, gp);
            }
            using (Font fe = new Font("Segoe UI", 6.8F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, etiket, fe, new Rectangle(r.X + 2, r.Y + 5, r.Width - 4, 15), vurgu,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
            using (Font fd = new Font("Segoe UI", 11F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, $"x{adet}", fd, new Rectangle(r.X + 2, r.Y + 18, r.Width - 4, 22), YaziMurdum,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
        }

        private void CmbSeviye_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= cmbSeviye.Items.Count) return;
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

            string metin = cmbSeviye.Items[e.Index].ToString();
            Rectangle mr = new Rectangle(e.Bounds.X + 12, e.Bounds.Y, e.Bounds.Width - 20, e.Bounds.Height);
            TextRenderer.DrawText(g, metin, cmbSeviye.Font, mr, secili ? Color.White : YaziMurdum,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
        }

        private void PnlOzet_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            KaliteAyarla(g);
            Rectangle r = pnlOzet.ClientRectangle;
            if (r.Width <= 1 || r.Height <= 1) return;

            using (LinearGradientBrush bg = UcRenkFirca(new Rectangle(-pnlOzet.Left, -pnlOzet.Top, pnlGovde.Width, pnlGovde.Height),
                ZeminPembe, ZeminOrta, ZeminLila, 32f))
            {
                g.FillRectangle(bg, r);
            }

            // Kart çerçeve gölgesi + inci arka plan
            Rectangle kr = new Rectangle(0, 0, r.Width - 1, r.Height - 1);
            using (GraphicsPath gp = YuvarlakYol(kr, 20))
            {
                using (SolidBrush sb = new SolidBrush(InciBeyaz)) g.FillPath(sb, gp);
                using (Pen p = new Pen(KenarOrkide, 1.4f)) g.DrawPath(p, gp);
            }

            int kw = 123;
            int kh = 84;
            int gap = 12;
            int x0 = 14;
            int y0 = 14;

            OzetKartiCiz(g, new Rectangle(x0, y0, kw, kh), "TOPLAM OYUN", _toplamOyun.ToString(), CtaOrkide, CtaPembe);
            OzetKartiCiz(g, new Rectangle(x0 + kw + gap, y0, kw, kh), "EN YÜKSEK", _enYuksekPuan.ToString(), CtaPembe, UstFusya);
            OzetKartiCiz(g, new Rectangle(x0 + (kw + gap) * 2, y0, kw, kh), "KOLEKSİYON", $"{_acikKartSayisi}/{_toplamKartSayisi}", UstMor, CtaOrkide);

            // Canlı gümüş simli Koleksiyon ilerleme çubuğu (Yeşil yok!)
            Rectangle bar = new Rectangle(14, 110, 394, 28);
            float oran = _toplamKartSayisi > 0 ? Math.Min(1f, (float)_acikKartSayisi / _toplamKartSayisi) : 0f;
            int yuzde = (int)Math.Round(oran * 100.0);

            using (GraphicsPath tp = YuvarlakYol(bar, 14))
            using (SolidBrush tb = new SolidBrush(Color.FromArgb(245, 224, 252)))
            {
                g.FillPath(tb, tp);
                int dolguW = (int)(bar.Width * oran);
                if (dolguW > 8)
                {
                    Rectangle dr = new Rectangle(bar.X, bar.Y, dolguW, bar.Height);
                    using (GraphicsPath dp = YuvarlakYol(dr, Math.Min(14, dolguW / 2)))
                    using (LinearGradientBrush db = UcRenkFirca(bar, CtaPembe, CtaOrkide, UstMor, 0f))
                    {
                        g.FillPath(db, dp);

                        float shift = ((_pariltiFaz * 24f) % (bar.Width + 80f)) - 40f;
                        g.SetClip(dp);
                        using (LinearGradientBrush gleam = new LinearGradientBrush(
                            new Rectangle((int)(bar.X + shift), bar.Y, 44, bar.Height),
                            Color.FromArgb(0, 255, 255, 255), Color.FromArgb(110, 255, 255, 255), 0f))
                        {
                            g.FillRectangle(gleam, bar.X + shift, bar.Y, 44, bar.Height);
                        }
                        g.ResetClip();
                    }
                }
                using (Pen bp = new Pen(Color.FromArgb(224, 166, 240), 1.1f)) g.DrawPath(bp, tp);
            }

            using (Font fb = new Font("Segoe UI", 8.6F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, $"Koleksiyon Albümü: {_acikKartSayisi} / {_toplamKartSayisi} Kart  (%{yuzde})", fb, bar,
                    oran > 0.45f ? Color.White : YaziMurdum,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
        }

        private void OzetKartiCiz(Graphics g, Rectangle rect, string etiket, string deger, Color c1, Color c2)
        {
            using (GraphicsPath gp = YuvarlakYol(rect, 13))
            {
                using (LinearGradientBrush bg = new LinearGradientBrush(rect,
                    Color.FromArgb(255, 246, 252), Color.FromArgb(247, 232, 255), LinearGradientMode.Vertical))
                {
                    g.FillPath(bg, gp);
                }
                g.SetClip(gp);
                using (LinearGradientBrush ust = new LinearGradientBrush(new Rectangle(rect.X, rect.Y, rect.Width, 5), c1, c2, LinearGradientMode.Horizontal))
                {
                    g.FillRectangle(ust, rect.X, rect.Y, rect.Width, 5);
                }
                g.ResetClip();
                using (Pen p = new Pen(KenarOrkide, 1.1f)) g.DrawPath(p, gp);
            }
            YildizCiz(g, rect.Right - 13, rect.Y + 17, 4f, Color.FromArgb(190, c1), false);

            using (Font fe = new Font("Segoe UI", 7.3F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, etiket, fe, new Rectangle(rect.X + 6, rect.Y + 12, rect.Width - 12, 18), YaziSoluk,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
            using (Font fd = new Font("Segoe UI", 16.5F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, deger, fd, new Rectangle(rect.X + 4, rect.Y + 30, rect.Width - 8, 44), YaziMurdum,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
        }

        private void PnlMenu_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            KaliteAyarla(g);
            Rectangle r = pnlMenu.ClientRectangle;
            if (r.Width <= 1 || r.Height <= 1) return;

            using (SolidBrush dis = new SolidBrush(ZeminOrta)) g.FillRectangle(dis, r);

            Rectangle kr = new Rectangle(0, 0, r.Width - 1, r.Height - 1);
            using (GraphicsPath gp = YuvarlakYol(kr, 20))
            {
                using (SolidBrush sb = new SolidBrush(InciBeyaz)) g.FillPath(sb, gp);
                g.SetClip(gp);
                using (LinearGradientBrush ust = new LinearGradientBrush(new Rectangle(0, 0, r.Width, 6), UstOrkide, CtaPembe, LinearGradientMode.Horizontal))
                {
                    g.FillRectangle(ust, 0, 0, r.Width, 6);
                }
                g.ResetClip();
                using (Pen p = new Pen(KenarOrkide, 1.4f)) g.DrawPath(p, gp);
            }

            using (Font fb = new Font("Segoe UI", 11.4F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, "Hızlı Menü", fb, new Rectangle(22, 16, 200, 24), YaziMurdum,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
            YildizCiz(g, r.Width - 26, 27, 5f, CtaOrkide, false);

            using (Pen ayrac = new Pen(Color.FromArgb(242, 212, 248), 1f))
            {
                g.DrawLine(ayrac, 22, 319, r.Width - 22, 319);
            }
            using (Font fNot = new Font("Segoe UI", 8.1F, FontStyle.Regular))
            {
                TextRenderer.DrawText(g, "Her oyun sonunda kazandığın puanlar mağaza bakiyene eklenir.",
                    fNot, new Rectangle(18, 324, r.Width - 36, 26), YaziSoluk,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
        }

        private void MenuKartButonStilVer(Button btn, string ikonTuru, string baslik, string altYazi, bool vurgulu)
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
                if (cr.Width <= 4 || cr.Height <= 4) return;

                using (SolidBrush dis = new SolidBrush(InciBeyaz)) g.FillRectangle(dis, cr);

                Rectangle br = new Rectangle(0, basili ? 1 : 0, cr.Width - 1, cr.Height - 2);
                using (GraphicsPath gp = YuvarlakYol(br, 16))
                {
                    if (vurgulu)
                    {
                        using (LinearGradientBrush gb = UcRenkFirca(br,
                            hover ? Color.FromArgb(255, 72, 170) : CtaPembe,
                            hover ? Color.FromArgb(190, 62, 246) : CtaOrkide,
                            hover ? Color.FromArgb(132, 34, 200) : UstMor, 0f))
                        {
                            g.FillPath(gb, gp);
                        }
                        Rectangle parlak = new Rectangle(br.X + 2, br.Y + 1, br.Width - 4, br.Height / 2);
                        using (GraphicsPath pp = YuvarlakYol(parlak, 13))
                        using (LinearGradientBrush pb = new LinearGradientBrush(parlak,
                            Color.FromArgb(hover ? 88 : 56, 255, 255, 255), Color.FromArgb(0, 255, 255, 255), LinearGradientMode.Vertical))
                        {
                            g.FillPath(pb, pp);
                        }
                        using (Pen p = new Pen(hover ? Color.White : Color.FromArgb(245, 196, 250), 1.4f)) g.DrawPath(p, gp);
                    }
                    else
                    {
                        using (LinearGradientBrush gb = UcRenkFirca(br,
                            hover ? Color.FromArgb(255, 224, 244) : Color.FromArgb(255, 245, 252),
                            hover ? Color.FromArgb(244, 214, 255) : Color.FromArgb(248, 234, 255),
                            hover ? Color.FromArgb(234, 196, 255) : Color.FromArgb(242, 222, 255), 0f))
                        {
                            g.FillPath(gb, gp);
                        }
                        using (Pen p = new Pen(hover ? CtaPembe : KenarOrkide, hover ? 1.7f : 1.2f)) g.DrawPath(p, gp);
                    }
                }

                // Sol Vektör İkon Rozeti
                float cx = 36f;
                float cy = br.Y + br.Height / 2f;
                using (SolidBrush rozetB = new SolidBrush(vurgulu ? Color.FromArgb(56, 255, 255, 255) : Color.White))
                {
                    g.FillEllipse(rozetB, cx - 22, cy - 22, 44, 44);
                }
                if (!vurgulu)
                {
                    using (Pen rp = new Pen(KenarOrkide, 1.1f)) g.DrawEllipse(rp, cx - 22, cy - 22, 44, 44);
                }
                MenuIkonuCiz(g, ikonTuru, cx, cy, vurgulu ? Color.White : UstOrkide);

                // Metinler
                int metinX = 72;
                int metinW = br.Width - metinX - 42;
                int ustY = br.Y + (vurgulu ? 20 : 16);

                using (Font fBas = new Font("Segoe UI", vurgulu ? 11.4F : 10.6F, FontStyle.Bold))
                {
                    TextRenderer.DrawText(g, baslik, fBas, new Rectangle(metinX, ustY, metinW, 24),
                        vurgulu ? Color.White : YaziMurdum,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
                }
                using (Font fAlt = new Font("Segoe UI", 8.4F, FontStyle.Regular))
                {
                    TextRenderer.DrawText(g, altYazi, fAlt, new Rectangle(metinX, ustY + 23, metinW, 20),
                        vurgulu ? Color.FromArgb(255, 228, 248) : YaziSoluk,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
                }

                // Mağaza butonunda sağ üst mini sim yıldızı
                if (vurgulu)
                {
                    YildizCiz(g, br.Right - 42, br.Y + 18, hover ? 6.2f : 5f, SimBeyaz, true);
                }

                // Sağ ok chevron
                using (Pen ok = new Pen(vurgulu ? Color.White : CtaOrkide, 2.4f))
                {
                    ok.StartCap = LineCap.Round;
                    ok.EndCap = LineCap.Round;
                    ok.LineJoin = LineJoin.Round;
                    float ax = br.Right - 22;
                    g.DrawLines(ok, new PointF[]
                    {
                        new PointF(ax - 4, cy - 6),
                        new PointF(ax + 3, cy),
                        new PointF(ax - 4, cy + 6)
                    });
                }
            };
        }

        private void MenuIkonuCiz(Graphics g, string tur, float cx, float cy, Color renk)
        {
            using (Pen p = new Pen(renk, 2.2f))
            using (SolidBrush b = new SolidBrush(renk))
            {
                p.StartCap = LineCap.Round;
                p.EndCap = LineCap.Round;
                p.LineJoin = LineJoin.Round;

                if (tur == "magaza")
                {
                    // Hediye / şans kutusu ikonu
                    g.DrawRectangle(p, cx - 9, cy - 4, 18, 13);
                    g.DrawLine(p, cx - 11, cy - 4, cx + 11, cy - 4);
                    g.DrawLine(p, cx, cy - 4, cx, cy + 9);
                    g.DrawEllipse(p, cx - 6, cy - 10, 6, 5);
                    g.DrawEllipse(p, cx, cy - 10, 6, 5);
                }
                else if (tur == "grafik")
                {
                    // Sütun grafik ikonu
                    g.DrawLine(p, cx - 11, cy + 9, cx + 11, cy + 9);
                    g.FillRectangle(b, cx - 8, cy + 1, 4.5f, 7);
                    g.FillRectangle(b, cx - 2, cy - 5, 4.5f, 13);
                    g.FillRectangle(b, cx + 4, cy - 9, 4.5f, 17);
                }
                else
                {
                    // Kupa ikonu
                    g.DrawArc(p, cx - 7, cy - 10, 14, 13, 0, 180);
                    g.DrawLine(p, cx - 7, cy - 4, cx - 7, cy - 9);
                    g.DrawLine(p, cx + 7, cy - 4, cx + 7, cy - 9);
                    g.DrawLine(p, cx - 7, cy - 9, cx + 7, cy - 9);
                    g.DrawLine(p, cx, cy + 3, cx, cy + 9);
                    g.DrawLine(p, cx - 6, cy + 9, cx + 6, cy + 9);
                }
            }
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
                if (cr.Width <= 4 || cr.Height <= 4) return;

                using (SolidBrush dis = new SolidBrush(InciBeyaz)) g.FillRectangle(dis, cr);

                Rectangle br = new Rectangle(0, basili ? 1 : 0, cr.Width - 1, cr.Height - 2);
                using (GraphicsPath gp = YuvarlakYol(br, 15))
                {
                    using (LinearGradientBrush gb = UcRenkFirca(br,
                        hover ? Color.FromArgb(255, 77, 174) : CtaPembe,
                        hover ? Color.FromArgb(192, 68, 248) : CtaOrkide,
                        hover ? Color.FromArgb(139, 47, 201) : CtaMor, 0f))
                    {
                        g.FillPath(gb, gp);
                    }

                    Rectangle parlak = new Rectangle(br.X + 2, br.Y + 1, br.Width - 4, br.Height / 2);
                    using (GraphicsPath pp = YuvarlakYol(parlak, 12))
                    using (LinearGradientBrush pb = new LinearGradientBrush(parlak,
                        Color.FromArgb(hover ? 105 : 70, 255, 255, 255), Color.FromArgb(0, 255, 255, 255), LinearGradientMode.Vertical))
                    {
                        g.FillPath(pb, pp);
                    }

                    using (Pen p = new Pen(hover ? Color.White : Color.FromArgb(245, 196, 250), 1.4f)) g.DrawPath(p, gp);
                }

                YildizCiz(g, 26, br.Height / 2 - 4, hover ? 6.2f : 4.8f, SimBeyaz, true);
                YildizCiz(g, br.Right - 26, br.Height / 2 + 4, hover ? 5.6f : 4.2f, SimLila, false);

                TextRenderer.DrawText(g, btn.Text, btn.Font, br, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            };
        }

        private void BaslikButonuStilVer(Button btn)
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

        private static void KartGolgesiCiz(Graphics g, Control ctrl, int yaricap)
        {
            Rectangle gr = new Rectangle(ctrl.Left + 2, ctrl.Top + 6, ctrl.Width, ctrl.Height);
            using (GraphicsPath gp = YuvarlakYol(gr, yaricap))
            using (SolidBrush sb = new SolidBrush(Color.FromArgb(30, 91, 10, 145)))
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