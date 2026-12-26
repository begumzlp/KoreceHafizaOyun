using System;
using System.Data.SQLite;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;

namespace KoreceHafizaOyunu
{
    public partial class Form1 : Form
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
        private static readonly Color KutuZemin = Color.FromArgb(255, 248, 253);     // #FFF8FD
        private static readonly Color KenarOrkide = Color.FromArgb(228, 168, 244);   // #E4A8F4

        private static readonly Color YaziMurdum = Color.FromArgb(59, 7, 100);       // #3B0764
        private static readonly Color YaziGovde = Color.FromArgb(74, 20, 96);        // #4A1460
        private static readonly Color YaziSoluk = Color.FromArgb(130, 72, 156);      // #82489C

        private static readonly Color SimBeyaz = Color.FromArgb(255, 255, 255);
        private static readonly Color SimLila = Color.FromArgb(245, 208, 254);
        private static readonly Color SimBuz = Color.FromArgb(224, 231, 255);

        private Timer _pariltiTimer;
        private float _pariltiFaz = 0f;

        public Form1()
        {
            InitializeComponent();
            StilVeOlaylariBagla();
            this.Load += Form1_Load;
            this.VisibleChanged += Form1_VisibleChanged;
            this.FormClosed += Form1_FormClosed;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (this.DesignMode) return;

            try
            {
                Veritabani.KurulumYap();
            }
            catch (Exception ex)
            {
                MesajFormu.Hata("Veritabanı Hatası",
                    "Veritabanı hazırlanırken bir sorun oluştu:\n" + ex.Message);
            }

            _pariltiTimer = new Timer();
            _pariltiTimer.Interval = 95;
            _pariltiTimer.Tick += delegate
            {
                if (this.IsDisposed || !this.Visible) return;
                _pariltiFaz += 0.16f;
                pnlSol.Invalidate();
                pnlSag.Invalidate();
            };
            _pariltiTimer.Start();

            this.ActiveControl = txtKullaniciAdi;
        }

        private void Form1_VisibleChanged(object sender, EventArgs e)
        {
            if (_pariltiTimer == null) return;
            if (this.Visible)
            {
                _pariltiTimer.Start();
                txtKullaniciAdi.Focus();
            }
            else
            {
                _pariltiTimer.Stop();
            }
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (_pariltiTimer != null)
            {
                _pariltiTimer.Stop();
                _pariltiTimer.Dispose();
                _pariltiTimer = null;
            }

            // Başka görünür pencere kalmadıysa gizli kalıntı bırakmadan tamamen çık
            bool baskaGorunurVar = false;
            foreach (Form f in Application.OpenForms)
            {
                if (f != this && !f.IsDisposed && f.Visible)
                {
                    baskaGorunurVar = true;
                    break;
                }
            }
            if (!baskaGorunurVar)
            {
                Application.Exit();
            }
        }

        // ==================== OLAYLAR & STİL KURULUMU ====================
        private void StilVeOlaylariBagla()
        {
            CiftTamponAc(this);
            CiftTamponAc(pnlSol);
            CiftTamponAc(lblBaslik);
            CiftTamponAc(pnlSag);
            CiftTamponAc(pnlKart);

            pnlSol.Paint += PnlSol_Paint;
            lblBaslik.Paint += LblBaslik_Paint;
            pnlSag.Paint += PnlSag_Paint;
            pnlKart.Paint += PnlKart_Paint;

            // Giriş kutuları odak efekti
            txtKullaniciAdi.Enter += delegate { txtKullaniciAdi.BackColor = Color.White; pnlKart.Invalidate(); };
            txtKullaniciAdi.Leave += delegate { txtKullaniciAdi.BackColor = KutuZemin; pnlKart.Invalidate(); };
            txtKullaniciAdi.KeyDown += delegate (object s, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Enter && string.IsNullOrEmpty(txtSifre.Text))
                {
                    e.SuppressKeyPress = true;
                    txtSifre.Focus();
                }
            };

            txtSifre.Enter += delegate { txtSifre.BackColor = Color.White; pnlKart.Invalidate(); };
            txtSifre.Leave += delegate { txtSifre.BackColor = KutuZemin; pnlKart.Invalidate(); };

            // Şifreyi göster / gizle
            chkSifreGoster.CheckedChanged += delegate
            {
                txtSifre.PasswordChar = chkSifreGoster.Checked ? '\0' : '*';
            };

            // Butonlar
            ButonStilVer(btnGiris, true);
            ButonStilVer(btnKayit, false);
            btnGiris.Click += btnGiris_Click;
            btnKayit.Click += btnKayit_Click;
        }

        // ==================== GİRİŞ & KAYIT İŞLEMLERİ ====================
        private void btnGiris_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = (txtKullaniciAdi.Text ?? string.Empty).Trim();
            string sifre = (txtSifre.Text ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrWhiteSpace(sifre))
            {
                MesajFormu.Uyari("Eksik Bilgi", "Lütfen kullanıcı adını ve şifreni eksiksiz gir.");
                if (string.IsNullOrWhiteSpace(kullaniciAdi)) txtKullaniciAdi.Focus();
                else txtSifre.Focus();
                return;
            }

            bool girisBasarili = false;
            try
            {
                using (SQLiteConnection baglanti = new SQLiteConnection(Veritabani.dbYolu))
                {
                    baglanti.Open();
                    using (SQLiteCommand cmd = new SQLiteCommand(
                        "SELECT COUNT(*) FROM Kullanicilar WHERE KullaniciAdi = @k AND Sifre = @s", baglanti))
                    {
                        cmd.Parameters.AddWithValue("@k", kullaniciAdi);
                        cmd.Parameters.AddWithValue("@s", sifre);
                        long sonuc = Convert.ToInt64(cmd.ExecuteScalar());
                        girisBasarili = (sonuc > 0);
                    }
                }
            }
            catch (Exception ex)
            {
                MesajFormu.Hata("Giriş Hatası", "Giriş kontrolü sırasında bir hata oluştu:\n" + ex.Message);
                return;
            }

            if (girisBasarili)
            {
                txtSifre.Clear();
                Form2 anaMenu = new Form2(kullaniciAdi);
                anaMenu.Owner = this;
                anaMenu.FormClosed += delegate
                {
                    if (this.IsDisposed || this.Visible) return;
                    bool baskaGorunurVar = false;
                    foreach (Form f in Application.OpenForms)
                    {
                        if (f != this && f != anaMenu && !f.IsDisposed && f.Visible)
                        {
                            baskaGorunurVar = true;
                            break;
                        }
                    }
                    if (!baskaGorunurVar)
                    {
                        this.Close();
                    }
                };

                this.Hide();
                anaMenu.Show();
            }
            else
            {
                MesajFormu.Hata("Giriş Başarısız",
                    "Kullanıcı adı veya şifre hatalı.\nLütfen bilgilerini kontrol edip tekrar dene.");
                txtSifre.SelectAll();
                txtSifre.Focus();
            }
        }

        private void btnKayit_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = (txtKullaniciAdi.Text ?? string.Empty).Trim();
            string sifre = (txtSifre.Text ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrWhiteSpace(sifre))
            {
                MesajFormu.Uyari("Eksik Bilgi", "Kayıt olmak için hem kullanıcı adı hem şifre girmelisin.");
                if (string.IsNullOrWhiteSpace(kullaniciAdi)) txtKullaniciAdi.Focus();
                else txtSifre.Focus();
                return;
            }

            if (kullaniciAdi.Length < 2)
            {
                MesajFormu.Uyari("Geçersiz Kullanıcı Adı", "Kullanıcı adı en az 2 karakter olmalıdır.");
                txtKullaniciAdi.Focus();
                return;
            }

            try
            {
                using (SQLiteConnection baglanti = new SQLiteConnection(Veritabani.dbYolu))
                {
                    baglanti.Open();

                    using (SQLiteCommand kontrolCmd = new SQLiteCommand(
                        "SELECT COUNT(*) FROM Kullanicilar WHERE KullaniciAdi = @k", baglanti))
                    {
                        kontrolCmd.Parameters.AddWithValue("@k", kullaniciAdi);
                        long varMi = Convert.ToInt64(kontrolCmd.ExecuteScalar());
                        if (varMi > 0)
                        {
                            MesajFormu.Uyari("Kullanıcı Adı Mevcut",
                                $"\"{kullaniciAdi}\" kullanıcı adı zaten kayıtlı.\nLütfen başka bir ad dene veya Giriş Yap butonuna tıkla.");
                            txtKullaniciAdi.SelectAll();
                            txtKullaniciAdi.Focus();
                            return;
                        }
                    }

                    using (SQLiteCommand ekleCmd = new SQLiteCommand(
                        "INSERT INTO Kullanicilar (KullaniciAdi, Sifre) VALUES (@k, @s)", baglanti))
                    {
                        ekleCmd.Parameters.AddWithValue("@k", kullaniciAdi);
                        ekleCmd.Parameters.AddWithValue("@s", sifre);
                        ekleCmd.ExecuteNonQuery();
                    }
                }

                MesajFormu.Basari("Kayıt Başarılı!",
                    $"Aramıza hoş geldin, {kullaniciAdi}!\nHesabın oluşturuldu. Şimdi \"Giriş Yap\" butonuna tıklayarak oyuna başlayabilirsin.");
                btnGiris.Focus();
            }
            catch (SQLiteException ex)
            {
                if (ex.Message.IndexOf("UNIQUE", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    ex.ResultCode == SQLiteErrorCode.Constraint)
                {
                    MesajFormu.Uyari("Kullanıcı Adı Mevcut",
                        $"\"{kullaniciAdi}\" kullanıcı adı zaten kayıtlı. Farklı bir kullanıcı adı seçebilirsin.");
                }
                else
                {
                    MesajFormu.Hata("Kayıt Hatası", "Kayıt sırasında veritabanı hatası oluştu:\n" + ex.Message);
                }
            }
            catch (Exception ex)
            {
                MesajFormu.Hata("Kayıt Hatası", "Kayıt sırasında beklenmeyen bir hata oluştu:\n" + ex.Message);
            }
        }

        // ==================== ÖZEL ÇİZİMLER (VIVID ORCHID & GLITTER) ====================
        private void PnlSol_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            KaliteAyarla(g);
            Rectangle r = pnlSol.ClientRectangle;
            if (r.Width <= 1 || r.Height <= 1) return;

            GradyanDoldur(g, r, UstMor, UstOrkide, UstFusya, 35f);

            // Bokeh ışık halkaları
            using (SolidBrush bokeh = new SolidBrush(Color.FromArgb(28, 255, 255, 255)))
            {
                g.FillEllipse(bokeh, -44, -40, 178, 178);
                g.FillEllipse(bokeh, r.Width - 110, 118, 150, 150);
                g.FillEllipse(bokeh, -36, 386, 158, 158);
                g.FillEllipse(bokeh, r.Width - 96, r.Height - 92, 134, 134);
            }

            // Canlı gümüş sim yıldızları
            float p1 = 0.65f + 0.35f * (float)Math.Sin(_pariltiFaz);
            float p2 = 0.65f + 0.35f * (float)Math.Sin(_pariltiFaz + 1.8f);
            float p3 = 0.65f + 0.35f * (float)Math.Sin(_pariltiFaz + 3.5f);

            YildizCiz(g, 52, 46, 8.5f * p1, Color.FromArgb(245, SimBeyaz), true);
            YildizCiz(g, 338, 56, 9f * p2, Color.FromArgb(240, SimBeyaz), true);
            YildizCiz(g, 74, 198, 6.2f * p3, Color.FromArgb(225, SimLila), false);
            YildizCiz(g, 344, 240, 6.8f * p1, Color.FromArgb(230, SimBuz), true);
            YildizCiz(g, 42, 412, 5.8f * p2, Color.FromArgb(220, SimLila), false);
            YildizCiz(g, 356, 404, 7.2f * p3, Color.FromArgb(235, SimBeyaz), true);
            YildizCiz(g, 200, 528, 5.2f * p1, Color.FromArgb(215, SimBuz), false);

            using (SolidBrush toz = new SolidBrush(Color.FromArgb(190, 255, 255, 255)))
            {
                g.FillEllipse(toz, 96, 36, 3.5f, 3.5f);
                g.FillEllipse(toz, 290, 42, 3f, 3f);
                g.FillEllipse(toz, 44, 134, 3f, 3f);
                g.FillEllipse(toz, 354, 152, 3.5f, 3.5f);
                g.FillEllipse(toz, 84, 270, 3f, 3f);
                g.FillEllipse(toz, 326, 286, 2.8f, 2.8f);
                g.FillEllipse(toz, 76, 496, 3f, 3f);
                g.FillEllipse(toz, 322, 502, 3.2f, 3.2f);
            }

            // Üst minik hap rozet
            Rectangle ustRozet = new Rectangle(112, 46, 176, 28);
            using (GraphicsPath rp = YuvarlakYol(ustRozet, 14))
            using (SolidBrush rb = new SolidBrush(Color.FromArgb(52, 255, 255, 255)))
            using (Pen rpen = new Pen(Color.FromArgb(150, 255, 255, 255), 1.1f))
            {
                g.FillPath(rb, rp);
                g.DrawPath(rpen, rp);
            }
            using (Font fRoz = new Font("Segoe UI", 8.2F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, "KORECE • HAFIZA • STİL", fRoz, ustRozet, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }

            // Çift eğimli simli hafıza kartı illüstrasyonu
            HeroKartCiz(g, 158, 186, -12f, Color.FromArgb(255, 240, 250), Color.FromArgb(245, 208, 254), "기억", "Hafıza", false);
            HeroKartCiz(g, 240, 178, 9f, Color.FromArgb(255, 255, 255), Color.FromArgb(255, 214, 242), "한글", "Korece", true);

            // Alt başlık (Korece + açıklama)
            using (Font fKor = new Font("Malgun Gothic", 12.2F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, "한국어 기억력 게임", fKor, new Rectangle(24, 349, 352, 26), Color.FromArgb(255, 232, 248),
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
            using (Font fAcik = new Font("Segoe UI", 9.4F, FontStyle.Regular))
            {
                TextRenderer.DrawText(g,
                    "Kelime çiftlerini eşleştir, puanlarını biriktir,\nşans kutularından nadir kartları topla!",
                    fAcik, new Rectangle(34, 378, 332, 42), Color.FromArgb(248, 224, 252),
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }

            // Özellik hapları
            OzellikHapiCiz(g, new Rectangle(46, 438, 146, 32), "60 Kelime Çifti");
            OzellikHapiCiz(g, new Rectangle(208, 438, 146, 32), "16 Koleksiyon Kartı");
            OzellikHapiCiz(g, new Rectangle(96, 480, 208, 32), "Jokerler & 4 Kart Teması");

            // Sağ kenar parlak sim şerit
            using (LinearGradientBrush serit = UcRenkFirca(new Rectangle(r.Width - 3, 0, 3, r.Height),
                Color.FromArgb(230, SimBeyaz), Color.FromArgb(245, SimLila), Color.FromArgb(215, SimBuz), 90f))
            {
                g.FillRectangle(serit, r.Width - 3, 0, 3, r.Height);
            }
        }

        private void LblBaslik_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            KaliteAyarla(g);
            Rectangle pr = new Rectangle(-lblBaslik.Left, -lblBaslik.Top, pnlSol.Width, pnlSol.Height);
            if (pr.Width > 1 && pr.Height > 1)
            {
                using (LinearGradientBrush bg = UcRenkFirca(pr, UstMor, UstOrkide, UstFusya, 35f))
                {
                    g.FillRectangle(bg, lblBaslik.ClientRectangle);
                }
            }

            Rectangle cr = lblBaslik.ClientRectangle;
            Rectangle golge = new Rectangle(cr.X + 1, cr.Y + 2, cr.Width, cr.Height);
            TextRenderer.DrawText(g, lblBaslik.Text, lblBaslik.Font, golge, Color.FromArgb(72, 59, 7, 100),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            TextRenderer.DrawText(g, lblBaslik.Text, lblBaslik.Font, cr, Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }

        private void PnlSag_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            KaliteAyarla(g);
            Rectangle r = pnlSag.ClientRectangle;
            if (r.Width <= 1 || r.Height <= 1) return;

            GradyanDoldur(g, r, ZeminPembe, ZeminOrta, ZeminLila, 32f);

            // Yumuşak köşe sim tozları ve bokeh
            using (SolidBrush bokeh = new SolidBrush(Color.FromArgb(65, 255, 255, 255)))
            {
                g.FillEllipse(bokeh, 14, 14, 92, 92);
                g.FillEllipse(bokeh, r.Width - 96, r.Height - 94, 108, 108);
            }

            float p1 = 0.6f + 0.4f * (float)Math.Sin(_pariltiFaz + 0.8f);
            float p2 = 0.6f + 0.4f * (float)Math.Sin(_pariltiFaz + 2.6f);
            YildizCiz(g, 24, 34, 6f * p1, Color.FromArgb(200, CtaPembe), true);
            YildizCiz(g, r.Width - 26, 40, 5.5f * p2, Color.FromArgb(190, CtaOrkide), false);
            YildizCiz(g, 22, r.Height - 28, 5.2f * p2, Color.FromArgb(185, UstOrkide), false);
            YildizCiz(g, r.Width - 26, r.Height - 26, 6.2f * p1, Color.FromArgb(200, CtaPembe), true);

            // Kart gölgesi
            Rectangle golgeRect = new Rectangle(pnlKart.Left + 3, pnlKart.Top + 7, pnlKart.Width, pnlKart.Height);
            using (GraphicsPath gp = YuvarlakYol(golgeRect, 22))
            using (SolidBrush sb = new SolidBrush(Color.FromArgb(34, 91, 10, 145)))
            {
                g.FillPath(sb, gp);
            }
        }

        private void PnlKart_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            KaliteAyarla(g);
            Rectangle r = pnlKart.ClientRectangle;
            if (r.Width <= 1 || r.Height <= 1) return;

            using (SolidBrush dis = new SolidBrush(ZeminOrta))
            {
                g.FillRectangle(dis, r);
            }

            Rectangle kr = new Rectangle(0, 0, r.Width - 1, r.Height - 1);
            using (GraphicsPath gp = YuvarlakYol(kr, 22))
            {
                using (SolidBrush bg = new SolidBrush(InciBeyaz))
                {
                    g.FillPath(bg, gp);
                }

                g.SetClip(gp);
                Rectangle ustSerit = new Rectangle(0, 0, r.Width, 8);
                using (LinearGradientBrush ub = UcRenkFirca(ustSerit, CtaPembe, CtaOrkide, UstMor, 0f))
                {
                    g.FillRectangle(ub, ustSerit);
                }
                g.ResetClip();

                using (Pen border = new Pen(KenarOrkide, 1.5f))
                {
                    g.DrawPath(border, gp);
                }
            }

            // Kart içi üst rozet ve başlık
            Rectangle rozet = new Rectangle(34, 26, 128, 22);
            using (GraphicsPath rp = YuvarlakYol(rozet, 11))
            using (LinearGradientBrush rb = new LinearGradientBrush(rozet,
                Color.FromArgb(255, 228, 245), Color.FromArgb(240, 214, 255), LinearGradientMode.Horizontal))
            {
                g.FillPath(rb, rp);
            }
            using (Font fRoz = new Font("Segoe UI", 7.4F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, "OYUNCU HESABI", fRoz, rozet, UstMor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }

            YildizCiz(g, r.Width - 36, 36, 6.2f, CtaPembe, true);
            YildizCiz(g, r.Width - 58, 52, 4f, CtaOrkide, false);

            using (Font fBas = new Font("Segoe UI", 17.5F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, "Hoş Geldin!", fBas, new Rectangle(34, 52, 320, 34), YaziMurdum,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
            using (Font fAlt = new Font("Segoe UI", 8.9F, FontStyle.Regular))
            {
                TextRenderer.DrawText(g, "Devam etmek için giriş yap veya yeni hesap oluştur.", fAlt,
                    new Rectangle(34, 85, 348, 20), YaziSoluk,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }

            // Kullanıcı Adı etiketi ve yuvarlatılmış çerçevesi
            using (Font fEtiket = new Font("Segoe UI", 9.1F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, "Kullanıcı Adı", fEtiket, new Rectangle(34, 114, 200, 20), YaziMurdum,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
            InputCercevesiCiz(g, new Rectangle(34, 136, 348, 44), txtKullaniciAdi.Focused);

            // Şifre etiketi ve yuvarlatılmış çerçevesi
            using (Font fEtiket = new Font("Segoe UI", 9.1F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, "Şifre", fEtiket, new Rectangle(34, 198, 200, 20), YaziMurdum,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
            InputCercevesiCiz(g, new Rectangle(34, 220, 348, 44), txtSifre.Focused);

            // Sağ küçük ipucu
            using (Font fIpucu = new Font("Segoe UI", 8.1F, FontStyle.Italic))
            {
                TextRenderer.DrawText(g, "Enter ile hızlı giriş", fIpucu, new Rectangle(220, 272, 162, 22), YaziSoluk,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }

            // Alt ayırıcı çizgi ve bilgi notu
            using (Pen ayrac = new Pen(Color.FromArgb(240, 210, 246), 1.1f))
            {
                g.DrawLine(ayrac, 34, 424, 192, 424);
                g.DrawLine(ayrac, 224, 424, 382, 424);
            }
            YildizCiz(g, 208, 424, 5f, CtaOrkide, false);

            using (Font fAltNot = new Font("Segoe UI", 8.1F, FontStyle.Regular))
            {
                TextRenderer.DrawText(g,
                    "İlk kez oynuyorsan bilgilerini yazıp\n\"Yeni Hesap Oluştur\" butonuna tıklayabilirsin.",
                    fAltNot, new Rectangle(30, 432, 356, 34), YaziSoluk,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
        }

        private void HeroKartCiz(Graphics g, float cx, float cy, float aci, Color c1, Color c2, string korece, string turkce, bool ondeki)
        {
            GraphicsState st = g.Save();
            g.TranslateTransform(cx, cy);
            g.RotateTransform(aci);

            Rectangle kart = new Rectangle(-56, -70, 112, 140);
            Rectangle golge = new Rectangle(-52, -62, 112, 140);

            using (GraphicsPath ggp = YuvarlakYol(golge, 16))
            using (SolidBrush gsb = new SolidBrush(Color.FromArgb(ondeki ? 70 : 48, 59, 7, 100)))
            {
                g.FillPath(gsb, ggp);
            }

            using (GraphicsPath gp = YuvarlakYol(kart, 16))
            {
                using (LinearGradientBrush gb = new LinearGradientBrush(kart, c1, c2, LinearGradientMode.ForwardDiagonal))
                {
                    g.FillPath(gb, gp);
                }

                Rectangle ic = Rectangle.Inflate(kart, -7, -7);
                using (GraphicsPath icp = YuvarlakYol(ic, 11))
                using (Pen icpPen = new Pen(ondeki ? Color.FromArgb(190, CtaPembe) : Color.FromArgb(150, UstOrkide), 1.2f))
                {
                    g.DrawPath(icpPen, icp);
                }

                using (Pen kp = new Pen(Color.White, ondeki ? 2.4f : 1.6f))
                {
                    g.DrawPath(kp, gp);
                }
            }

            YildizCiz(g, -36, -50, ondeki ? 6.2f : 4.6f, ondeki ? CtaPembe : UstOrkide, ondeki);
            YildizCiz(g, 36, 50, ondeki ? 5.6f : 4.2f, UstOrkide, false);

            using (Font fKor = new Font("Malgun Gothic", ondeki ? 22F : 19F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, korece, fKor, new Rectangle(-50, -34, 100, 48), ondeki ? UstMor : YaziGovde,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
            using (Font fTur = new Font("Segoe UI", 9.6F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, turkce, fTur, new Rectangle(-50, 16, 100, 24), ondeki ? CtaPembe : UstOrkide,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }

            g.Restore(st);
        }

        private void OzellikHapiCiz(Graphics g, Rectangle rect, string metin)
        {
            using (GraphicsPath gp = YuvarlakYol(rect, 16))
            using (SolidBrush sb = new SolidBrush(Color.FromArgb(44, 255, 255, 255)))
            using (Pen pen = new Pen(Color.FromArgb(128, 255, 255, 255), 1.1f))
            {
                g.FillPath(sb, gp);
                g.DrawPath(pen, gp);
            }

            YildizCiz(g, rect.X + 16, rect.Y + rect.Height / 2, 4.2f, SimBeyaz, false);
            using (Font f = new Font("Segoe UI", 8.6F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, metin, f, new Rectangle(rect.X + 20, rect.Y, rect.Width - 26, rect.Height), Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
        }

        private void InputCercevesiCiz(Graphics g, Rectangle rect, bool odakli)
        {
            using (GraphicsPath gp = YuvarlakYol(rect, 12))
            {
                using (SolidBrush bg = new SolidBrush(odakli ? Color.White : KutuZemin))
                {
                    g.FillPath(bg, gp);
                }

                if (odakli)
                {
                    using (Pen hale = new Pen(Color.FromArgb(65, CtaPembe), 4f))
                    {
                        g.DrawPath(hale, gp);
                    }
                    using (Pen pen = new Pen(CtaPembe, 1.8f))
                    {
                        g.DrawPath(pen, gp);
                    }
                }
                else
                {
                    using (Pen pen = new Pen(KenarOrkide, 1.3f))
                    {
                        g.DrawPath(pen, gp);
                    }
                }
            }
        }

        private void ButonStilVer(Button btn, bool anaCta)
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

                using (SolidBrush z = new SolidBrush(InciBeyaz))
                {
                    g.FillRectangle(z, cr);
                }

                Rectangle br = new Rectangle(0, basili ? 1 : 0, cr.Width - 1, cr.Height - 2);
                int rad = Math.Min(14, br.Height / 2);

                using (GraphicsPath gp = YuvarlakYol(br, rad))
                {
                    Color yazi;
                    if (anaCta)
                    {
                        using (LinearGradientBrush gb = UcRenkFirca(br,
                            hover ? Color.FromArgb(255, 77, 174) : CtaPembe,
                            hover ? Color.FromArgb(192, 68, 248) : CtaOrkide,
                            hover ? Color.FromArgb(139, 47, 201) : CtaMor, 0f))
                        {
                            g.FillPath(gb, gp);
                        }

                        Rectangle parlak = new Rectangle(br.X + 2, br.Y + 1, br.Width - 4, br.Height / 2);
                        using (GraphicsPath pp = YuvarlakYol(parlak, Math.Max(4, rad - 2)))
                        using (LinearGradientBrush pb = new LinearGradientBrush(parlak,
                            Color.FromArgb(hover ? 105 : 68, 255, 255, 255),
                            Color.FromArgb(0, 255, 255, 255), LinearGradientMode.Vertical))
                        {
                            g.FillPath(pb, pp);
                        }

                        using (Pen p = new Pen(hover ? Color.White : Color.FromArgb(245, 196, 250), 1.3f))
                        {
                            g.DrawPath(p, gp);
                        }

                        YildizCiz(g, br.X + 20, br.Y + br.Height / 2 - 4, hover ? 5.6f : 4.4f, SimBeyaz, true);
                        YildizCiz(g, br.Right - 20, br.Y + br.Height / 2 + 4, hover ? 5f : 3.8f, SimLila, false);
                        yazi = Color.White;
                    }
                    else
                    {
                        using (LinearGradientBrush gb = new LinearGradientBrush(br,
                            hover ? Color.FromArgb(255, 224, 242) : Color.FromArgb(255, 245, 251),
                            hover ? Color.FromArgb(240, 212, 255) : Color.FromArgb(246, 232, 255),
                            LinearGradientMode.Horizontal))
                        {
                            g.FillPath(gb, gp);
                        }
                        using (Pen p = new Pen(hover ? CtaPembe : Color.FromArgb(208, 146, 238), 1.3f))
                        {
                            g.DrawPath(p, gp);
                        }
                        yazi = YaziMurdum;
                    }

                    TextRenderer.DrawText(g, btn.Text, btn.Font, br, yazi,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                }
            };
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

                using (SolidBrush b = new SolidBrush(renk))
                {
                    g.FillPath(b, gp);
                }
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