using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;

namespace KoreceHafizaOyunu
{
    public static class MesajFormu
    {
        // ==================== CANLI RENK PALETİ (Vivid Orchid & Hot Rose) ====================
        private static readonly Color UstMor = Color.FromArgb(91, 10, 145);          // #5B0A91
        private static readonly Color UstOrkide = Color.FromArgb(147, 51, 234);      // #9333EA
        private static readonly Color UstFusya = Color.FromArgb(230, 0, 126);        // #E6007E

        private static readonly Color CtaPembe = Color.FromArgb(255, 20, 147);       // #FF1493
        private static readonly Color CtaOrkide = Color.FromArgb(168, 36, 230);      // #A824E6
        private static readonly Color CtaMor = Color.FromArgb(107, 15, 156);         // #6B0F9C

        private static readonly Color ZeminPembe = Color.FromArgb(255, 214, 235);    // #FFD6EB
        private static readonly Color ZeminLila = Color.FromArgb(229, 199, 255);     // #E5C7FF
        private static readonly Color AltBantSol = Color.FromArgb(255, 240, 248);    // #FFF0F8
        private static readonly Color AltBantSag = Color.FromArgb(244, 230, 255);    // #F4E6FF

        private static readonly Color InciBeyaz = Color.FromArgb(255, 255, 255);     // #FFFFFF
        private static readonly Color KenarOrkide = Color.FromArgb(228, 178, 240);   // #E4B2F0
        private static readonly Color YaziMurdum = Color.FromArgb(59, 7, 100);       // #3B0764
        private static readonly Color YaziGovde = Color.FromArgb(74, 20, 96);        // #4A1460
        private static readonly Color YaziSoluk = Color.FromArgb(132, 74, 158);      // #844A9E

        private static readonly Color SimBeyaz = Color.FromArgb(255, 255, 255);
        private static readonly Color SimLila = Color.FromArgb(245, 208, 254);
        private static readonly Color SimBuz = Color.FromArgb(224, 231, 255);

        private enum MesajTuru
        {
            Basari,
            Bilgi,
            Uyari,
            Hata,
            Onay
        }

        // ==================== DIŞA AÇIK STATİK METOTLAR ====================
        public static void Basari(string baslik, string mesaj)
        {
            MesajGoster(MesajTuru.Basari, baslik, mesaj, false);
        }

        public static void Bilgi(string baslik, string mesaj)
        {
            MesajGoster(MesajTuru.Bilgi, baslik, mesaj, false);
        }

        public static void Uyari(string baslik, string mesaj)
        {
            MesajGoster(MesajTuru.Uyari, baslik, mesaj, false);
        }

        public static void Hata(string baslik, string mesaj)
        {
            MesajGoster(MesajTuru.Hata, baslik, mesaj, false);
        }

        public static DialogResult Onay(string baslik, string mesaj)
        {
            return MesajGoster(MesajTuru.Onay, baslik, mesaj, true);
        }

        public static DialogResult OyunBitti(string seviyeAdi, int puan, int hamle, int sure, int toplamCift)
        {
            string seviyeMetni = string.IsNullOrWhiteSpace(seviyeAdi) ? "Oyun Tamamlandı" : seviyeAdi;
            double verimlilik = toplamCift > 0 ? (double)toplamCift / Math.Max(1, hamle) : 0.0;

            int yildizSayisi;
            string degerlendirme;
            if (verimlilik >= 0.70)
            {
                yildizSayisi = 3;
                degerlendirme = "Mükemmel Hafıza! Göz alıcı bir oyun!";
            }
            else if (verimlilik >= 0.45)
            {
                yildizSayisi = 2;
                degerlendirme = "Harika İş Çıkardın! Rekor çok yakın!";
            }
            else
            {
                yildizSayisi = 1;
                degerlendirme = "Güzel Oyun! Tekrar oynayıp yıldızları topla!";
            }

            const int formW = 456;
            const int ustH = 132;
            const int formH = 408;

            using (Form frm = new Form())
            using (Timer animTimer = new Timer())
            {
                frm.FormBorderStyle = FormBorderStyle.None;
                frm.StartPosition = FormStartPosition.CenterParent;
                frm.ShowInTaskbar = false;
                frm.ClientSize = new Size(formW, formH);
                frm.BackColor = ZeminPembe;
                frm.Font = new Font("Segoe UI", 9.5F);
                CiftTamponAc(frm);
                YuvarlakPencereUygula(frm, 20);

                float faz = 0f;
                animTimer.Interval = 95;

                // Arka plan ve simli çerçeve
                frm.Paint += delegate (object s, PaintEventArgs e)
                {
                    Graphics g = e.Graphics;
                    KaliteAyarla(g);
                    Rectangle cr = frm.ClientRectangle;
                    if (cr.Width <= 1 || cr.Height <= 1) return;

                    GradyanDoldur(g, cr, Color.FromArgb(255, 232, 244), Color.FromArgb(247, 224, 255), Color.FromArgb(232, 208, 255), 35f);

                    // Kenarlarda mikro sim tozları
                    float parlama = 0.65f + 0.35f * (float)Math.Sin(faz * 1.1f);
                    YildizCiz(g, 24, 156, 5.5f * parlama, Color.FromArgb(200, 255, 20, 147), false);
                    YildizCiz(g, formW - 22, 160, 6f * parlama, Color.FromArgb(200, 168, 36, 230), false);
                    YildizCiz(g, 34, formH - 36, 5f, Color.FromArgb(180, 147, 51, 234), false);
                    YildizCiz(g, formW - 36, formH - 34, 6.2f * parlama, Color.FromArgb(190, 230, 0, 126), true);

                    using (SolidBrush toz = new SolidBrush(Color.FromArgb(170, 255, 255, 255)))
                    {
                        g.FillEllipse(toz, 18, 220, 4, 4);
                        g.FillEllipse(toz, formW - 26, 246, 5, 5);
                        g.FillEllipse(toz, 54, 346, 4, 4);
                        g.FillEllipse(toz, formW - 58, 338, 4, 4);
                    }

                    // 3 İstatistik Kartı
                    int kartW = 122;
                    int kartH = 92;
                    int bosluk = 14;
                    int basX = (formW - (kartW * 3 + bosluk * 2)) / 2;
                    int kartY = 180;

                    IstatistikKartiCiz(g, new Rectangle(basX, kartY, kartW, kartH), "PUAN", puan.ToString(),
                        CtaPembe, CtaOrkide);
                    IstatistikKartiCiz(g, new Rectangle(basX + kartW + bosluk, kartY, kartW, kartH), "HAMLE", hamle.ToString(),
                        UstOrkide, Color.FromArgb(236, 72, 153));
                    IstatistikKartiCiz(g, new Rectangle(basX + (kartW + bosluk) * 2, kartY, kartW, kartH), "SÜRE", sure + " sn",
                        UstMor, Color.FromArgb(192, 38, 211));

                    // Ödül / bakiye bilgi şeridi
                    Rectangle odulRect = new Rectangle(basX, 288, kartW * 3 + bosluk * 2, 36);
                    using (GraphicsPath op = YuvarlakYol(odulRect, 11))
                    {
                        using (LinearGradientBrush ob = UcRenkFirca(odulRect,
                            Color.FromArgb(255, 244, 251),
                            Color.FromArgb(248, 232, 255),
                            Color.FromArgb(255, 236, 247), 0f))
                        {
                            g.FillPath(ob, op);
                        }
                        using (Pen open = new Pen(Color.FromArgb(224, 156, 240), 1.3f))
                        {
                            g.DrawPath(open, op);
                        }
                    }
                    YildizCiz(g, odulRect.X + 18, odulRect.Y + odulRect.Height / 2, 5.5f, CtaPembe, true);
                    YildizCiz(g, odulRect.Right - 18, odulRect.Y + odulRect.Height / 2, 5.5f, CtaOrkide, true);

                    string odulMetin = puan > 0
                        ? $"+{puan} puan bakiyene eklendi • Mağazada harcayabilirsin"
                        : "Bir sonraki oyunda daha yüksek puan seni bekliyor!";
                    using (Font fOdul = new Font("Segoe UI", 8.8F, FontStyle.Bold))
                    {
                        TextRenderer.DrawText(g, odulMetin, fOdul, Rectangle.Inflate(odulRect, -28, 0), YaziMurdum,
                            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
                    }

                    // Değerlendirme metni
                    Rectangle degRect = new Rectangle(24, 144, formW - 48, 26);
                    using (Font fDeg = new Font("Segoe UI", 10.2F, FontStyle.Bold))
                    {
                        TextRenderer.DrawText(g, degerlendirme, fDeg, degRect, YaziMurdum,
                            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
                    }

                    // Dış ince parlak çerçeve
                    CerceveCiz(g, cr, 20, UstOrkide, 2.2f);
                };

                // Üst Başlık Paneli (Kutlama & Yıldızlar)
                Panel pnlUst = new Panel();
                pnlUst.SetBounds(0, 0, formW, ustH);
                CiftTamponAc(pnlUst);
                SuruklemeEkle(pnlUst, frm);
                pnlUst.Paint += delegate (object s, PaintEventArgs e)
                {
                    Graphics g = e.Graphics;
                    KaliteAyarla(g);
                    Rectangle r = pnlUst.ClientRectangle;
                    if (r.Width <= 1 || r.Height <= 1) return;

                    GradyanDoldur(g, r, UstMor, UstOrkide, UstFusya, 12f);

                    // Bokeh halkaları
                    using (SolidBrush bokeh = new SolidBrush(Color.FromArgb(32, 255, 255, 255)))
                    {
                        g.FillEllipse(bokeh, -16, -24, 110, 110);
                        g.FillEllipse(bokeh, formW - 96, -28, 120, 120);
                        g.FillEllipse(bokeh, formW / 2 - 48, 56, 96, 96);
                    }

                    // Canlı gümüş sim yıldızları
                    float s1 = 0.72f + 0.28f * (float)Math.Sin(faz);
                    float s2 = 0.72f + 0.28f * (float)Math.Sin(faz + 1.8f);
                    float s3 = 0.72f + 0.28f * (float)Math.Sin(faz + 3.4f);

                    YildizCiz(g, 36, 30, 7.5f * s1, Color.FromArgb(240, SimBeyaz), true);
                    YildizCiz(g, 74, 88, 5.2f * s2, Color.FromArgb(220, SimLila), false);
                    YildizCiz(g, 114, 24, 4.5f * s3, Color.FromArgb(215, SimBuz), false);
                    YildizCiz(g, formW - 76, 30, 8f * s2, Color.FromArgb(240, SimBeyaz), true);
                    YildizCiz(g, formW - 44, 82, 5.8f * s1, Color.FromArgb(225, SimLila), false);
                    YildizCiz(g, formW - 122, 26, 4.5f * s3, Color.FromArgb(210, SimBuz), false);

                    using (SolidBrush toz = new SolidBrush(Color.FromArgb(190, 255, 255, 255)))
                    {
                        g.FillEllipse(toz, 54, 52, 3, 3);
                        g.FillEllipse(toz, 138, 60, 2.5f, 2.5f);
                        g.FillEllipse(toz, formW - 146, 54, 3, 3);
                        g.FillEllipse(toz, formW - 60, 58, 2.5f, 2.5f);
                    }

                    // 3 Derecelendirme Yıldızı
                    int merkezX = formW / 2;
                    BesKoseliYildizCiz(g, merkezX - 48, 36, 14f, yildizSayisi >= 1);
                    BesKoseliYildizCiz(g, merkezX, 27, 19f, yildizSayisi >= 2);
                    BesKoseliYildizCiz(g, merkezX + 48, 36, 14f, yildizSayisi >= 3);

                    // Tebrik başlığı
                    using (Font fBaslik = new Font("Segoe UI", 18.5F, FontStyle.Bold))
                    {
                        Rectangle golge = new Rectangle(1, 58, formW, 34);
                        Rectangle asil = new Rectangle(0, 56, formW, 34);
                        TextRenderer.DrawText(g, "Tebrikler!", fBaslik, golge, Color.FromArgb(75, 59, 7, 100),
                            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                        TextRenderer.DrawText(g, "Tebrikler!", fBaslik, asil, Color.White,
                            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                    }

                    // Seviye hap rozeti
                    using (Font fSev = new Font("Segoe UI", 8.8F, FontStyle.Bold))
                    {
                        Size olcu = TextRenderer.MeasureText(seviyeMetni, fSev);
                        int rozetW = Math.Min(formW - 80, olcu.Width + 28);
                        Rectangle rozet = new Rectangle((formW - rozetW) / 2, 95, rozetW, 24);
                        using (GraphicsPath rp = YuvarlakYol(rozet, 12))
                        using (SolidBrush rb = new SolidBrush(Color.FromArgb(62, 255, 255, 255)))
                        using (Pen rpen = new Pen(Color.FromArgb(145, 255, 255, 255), 1.1f))
                        {
                            g.FillPath(rb, rp);
                            g.DrawPath(rpen, rp);
                        }
                        TextRenderer.DrawText(g, seviyeMetni, fSev, rozet, Color.White,
                            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
                    }

                    // İnce parlak alt şerit
                    using (LinearGradientBrush alt = UcRenkFirca(new Rectangle(0, r.Height - 3, r.Width, 3),
                        Color.FromArgb(220, SimBeyaz), Color.FromArgb(245, SimLila), Color.FromArgb(215, SimBuz), 0f))
                    {
                        g.FillRectangle(alt, 0, r.Height - 3, r.Width, 3);
                    }
                };
                frm.Controls.Add(pnlUst);

                Button btnKapat = KapatButonuOlustur(formW - 40, 12, UstFusya);
                btnKapat.Click += delegate { frm.DialogResult = DialogResult.OK; frm.Close(); };
                pnlUst.Controls.Add(btnKapat);

                Button btnHarika = ButonOlustur("Harika!", (formW - 186) / 2, 342, 186, 44, true, Color.FromArgb(240, 218, 255));
                btnHarika.Click += delegate { frm.DialogResult = DialogResult.OK; frm.Close(); };
                frm.Controls.Add(btnHarika);

                frm.AcceptButton = btnHarika;
                frm.CancelButton = btnHarika;

                animTimer.Tick += delegate
                {
                    if (frm.IsDisposed || !frm.Visible) return;
                    faz += 0.22f;
                    pnlUst.Invalidate();
                    frm.Invalidate(new Rectangle(0, ustH, formW, 50));
                    frm.Invalidate(new Rectangle(0, formH - 64, formW, 64));
                };

                frm.Shown += delegate { animTimer.Start(); };
                frm.FormClosed += delegate { animTimer.Stop(); };

                IWin32Window sahip = SahipFormBul();
                if (sahip == null) frm.StartPosition = FormStartPosition.CenterScreen;
                try
                {
                    return sahip != null ? frm.ShowDialog(sahip) : frm.ShowDialog();
                }
                finally
                {
                    animTimer.Stop();
                }
            }
        }

        // ==================== ORTAK MESAJ PENCERESİ ====================
        private static DialogResult MesajGoster(MesajTuru tur, string baslik, string mesaj, bool onayModu)
        {
            string guvenliBaslik = string.IsNullOrWhiteSpace(baslik) ? VarsayilanBaslik(tur) : baslik;
            string guvenliMesaj = mesaj ?? string.Empty;

            Color r1, r2, r3, kenar;
            TurRenkleri(tur, out r1, out r2, out r3, out kenar);

            const int formW = 434;
            const int ustH = 66;
            const int altH = 68;
            const int yatayBosluk = 26;
            const int metinW = formW - yatayBosluk * 2;

            int metinH;
            bool kaydirmali = false;
            using (Font fMesaj = new Font("Segoe UI", 9.8F, FontStyle.Regular))
            {
                Size olculen = TextRenderer.MeasureText(guvenliMesaj, fMesaj, new Size(metinW, 2000),
                    TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl);
                if (olculen.Height + 18 > 260)
                {
                    metinH = 260;
                    kaydirmali = true;
                }
                else
                {
                    metinH = Math.Max(52, olculen.Height + 18);
                }
            }

            int formH = ustH + 18 + metinH + 14 + altH;

            using (Form frm = new Form())
            {
                frm.FormBorderStyle = FormBorderStyle.None;
                frm.StartPosition = FormStartPosition.CenterParent;
                frm.ShowInTaskbar = false;
                frm.ClientSize = new Size(formW, formH);
                frm.BackColor = InciBeyaz;
                frm.Font = new Font("Segoe UI", 9.5F);
                CiftTamponAc(frm);
                YuvarlakPencereUygula(frm, 18);

                frm.Paint += delegate (object s, PaintEventArgs e)
                {
                    Graphics g = e.Graphics;
                    KaliteAyarla(g);
                    Rectangle cr = frm.ClientRectangle;
                    if (cr.Width <= 1 || cr.Height <= 1) return;

                    using (SolidBrush beyaz = new SolidBrush(InciBeyaz))
                    {
                        g.FillRectangle(beyaz, cr);
                    }

                    // Alt buton şeridi
                    Rectangle altRect = new Rectangle(0, formH - altH, formW, altH);
                    GradyanDoldur(g, altRect, AltBantSol, AltBantSag, Color.FromArgb(255, 232, 245), 0f);
                    using (Pen ayrac = new Pen(KenarOrkide, 1.1f))
                    {
                        g.DrawLine(ayrac, 0, altRect.Top, formW, altRect.Top);
                    }

                    // Hafif dekoratif köşe yıldızı
                    YildizCiz(g, formW - 22, ustH + 22, 4.6f, Color.FromArgb(145, 236, 72, 153), false);
                    YildizCiz(g, 18, formH - altH - 16, 4f, Color.FromArgb(135, 168, 36, 230), false);

                    CerceveCiz(g, cr, 18, kenar, 2f);
                };

                // Üst başlık barı
                Panel pnlUst = new Panel();
                pnlUst.SetBounds(0, 0, formW, ustH);
                CiftTamponAc(pnlUst);
                SuruklemeEkle(pnlUst, frm);
                pnlUst.Paint += delegate (object s, PaintEventArgs e)
                {
                    Graphics g = e.Graphics;
                    KaliteAyarla(g);
                    Rectangle r = pnlUst.ClientRectangle;
                    if (r.Width <= 1 || r.Height <= 1) return;

                    GradyanDoldur(g, r, r1, r2, r3, 8f);

                    using (SolidBrush bokeh = new SolidBrush(Color.FromArgb(30, 255, 255, 255)))
                    {
                        g.FillEllipse(bokeh, -14, -22, 86, 86);
                        g.FillEllipse(bokeh, formW - 88, -18, 92, 92);
                    }

                    // İnce sim yıldızları
                    YildizCiz(g, formW - 60, 20, 5.8f, Color.FromArgb(230, SimBeyaz), true);
                    YildizCiz(g, formW - 82, 44, 3.8f, Color.FromArgb(205, SimLila), false);
                    YildizCiz(g, 66, 15, 3.5f, Color.FromArgb(190, SimBuz), false);

                    // Vektör ikon rozeti
                    TurIkonuCiz(g, tur, 34, ustH / 2);

                    // Başlık
                    using (Font fBaslik = new Font("Segoe UI", 12.2F, FontStyle.Bold))
                    {
                        Rectangle bRect = new Rectangle(64, 0, formW - 114, ustH - 3);
                        TextRenderer.DrawText(g, guvenliBaslik, fBaslik, bRect, Color.White,
                            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
                    }

                    // Alt parlak çizgi
                    using (LinearGradientBrush alt = UcRenkFirca(new Rectangle(0, r.Height - 3, r.Width, 3),
                        Color.FromArgb(215, SimBeyaz), Color.FromArgb(240, SimLila), Color.FromArgb(205, SimBuz), 0f))
                    {
                        g.FillRectangle(alt, 0, r.Height - 3, r.Width, 3);
                    }
                };
                frm.Controls.Add(pnlUst);

                Button btnKapat = KapatButonuOlustur(formW - 38, 19, r3);
                btnKapat.Click += delegate
                {
                    frm.DialogResult = onayModu ? DialogResult.No : DialogResult.OK;
                    frm.Close();
                };
                pnlUst.Controls.Add(btnKapat);

                // Mesaj içeriği
                if (kaydirmali)
                {
                    TextBox txtMesaj = new TextBox();
                    txtMesaj.Multiline = true;
                    txtMesaj.ReadOnly = true;
                    txtMesaj.BorderStyle = BorderStyle.None;
                    txtMesaj.ScrollBars = ScrollBars.Vertical;
                    txtMesaj.BackColor = InciBeyaz;
                    txtMesaj.ForeColor = YaziGovde;
                    txtMesaj.Font = new Font("Segoe UI", 9.6F);
                    txtMesaj.Text = guvenliMesaj;
                    txtMesaj.SetBounds(yatayBosluk, ustH + 18, metinW, metinH);
                    txtMesaj.TabStop = false;
                    frm.Controls.Add(txtMesaj);
                }
                else
                {
                    Label lblMesaj = new Label();
                    lblMesaj.AutoSize = false;
                    lblMesaj.UseMnemonic = false;
                    lblMesaj.BackColor = InciBeyaz;
                    lblMesaj.ForeColor = YaziGovde;
                    lblMesaj.Font = new Font("Segoe UI", 9.8F, FontStyle.Regular);
                    lblMesaj.TextAlign = ContentAlignment.MiddleLeft;
                    lblMesaj.Text = guvenliMesaj;
                    lblMesaj.SetBounds(yatayBosluk, ustH + 18, metinW, metinH);
                    frm.Controls.Add(lblMesaj);
                }

                // Butonlar
                int btnY = formH - altH + (altH - 40) / 2;
                if (onayModu)
                {
                    const int btnW = 126;
                    const int ara = 14;
                    int solX = (formW - (btnW * 2 + ara)) / 2;

                    Button btnEvet = ButonOlustur("Evet", solX, btnY, btnW, 40, true, AltBantSol);
                    btnEvet.Click += delegate { frm.DialogResult = DialogResult.Yes; frm.Close(); };

                    Button btnHayir = ButonOlustur("Hayır", solX + btnW + ara, btnY, btnW, 40, false, AltBantSag);
                    btnHayir.Click += delegate { frm.DialogResult = DialogResult.No; frm.Close(); };

                    frm.Controls.Add(btnEvet);
                    frm.Controls.Add(btnHayir);
                    frm.AcceptButton = btnEvet;
                    frm.CancelButton = btnHayir;
                }
                else
                {
                    const int btnW = 144;
                    Button btnTamam = ButonOlustur("Tamam", (formW - btnW) / 2, btnY, btnW, 40, true, AltBantSag);
                    btnTamam.Click += delegate { frm.DialogResult = DialogResult.OK; frm.Close(); };
                    frm.Controls.Add(btnTamam);
                    frm.AcceptButton = btnTamam;
                    frm.CancelButton = btnTamam;
                }

                IWin32Window sahip = SahipFormBul();
                if (sahip == null) frm.StartPosition = FormStartPosition.CenterScreen;
                return sahip != null ? frm.ShowDialog(sahip) : frm.ShowDialog();
            }
        }

        // ==================== ÇİZİM & YARDIMCI METOTLAR ====================
        private static string VarsayilanBaslik(MesajTuru tur)
        {
            switch (tur)
            {
                case MesajTuru.Basari: return "Başarılı!";
                case MesajTuru.Bilgi: return "Bilgi";
                case MesajTuru.Uyari: return "Uyarı";
                case MesajTuru.Hata: return "Hata";
                case MesajTuru.Onay: return "Onay";
                default: return "Bildirim";
            }
        }

        private static void TurRenkleri(MesajTuru tur, out Color r1, out Color r2, out Color r3, out Color kenar)
        {
            switch (tur)
            {
                case MesajTuru.Basari:
                    r1 = Color.FromArgb(255, 20, 147);
                    r2 = Color.FromArgb(192, 38, 211);
                    r3 = Color.FromArgb(126, 34, 206);
                    kenar = Color.FromArgb(236, 72, 153);
                    break;
                case MesajTuru.Bilgi:
                    r1 = UstMor;
                    r2 = UstOrkide;
                    r3 = UstFusya;
                    kenar = Color.FromArgb(168, 85, 247);
                    break;
                case MesajTuru.Uyari:
                    r1 = Color.FromArgb(190, 24, 93);
                    r2 = Color.FromArgb(236, 72, 153);
                    r3 = Color.FromArgb(192, 38, 211);
                    kenar = Color.FromArgb(244, 114, 182);
                    break;
                case MesajTuru.Hata:
                    r1 = Color.FromArgb(136, 19, 55);
                    r2 = Color.FromArgb(190, 18, 60);
                    r3 = Color.FromArgb(225, 29, 116);
                    kenar = Color.FromArgb(225, 29, 72);
                    break;
                default:
                    r1 = UstMor;
                    r2 = Color.FromArgb(168, 36, 230);
                    r3 = CtaPembe;
                    kenar = Color.FromArgb(168, 36, 230);
                    break;
            }
        }

        private static void TurIkonuCiz(Graphics g, MesajTuru tur, float cx, float cy)
        {
            using (SolidBrush hale = new SolidBrush(Color.FromArgb(56, 255, 255, 255)))
            {
                g.FillEllipse(hale, cx - 22, cy - 22, 44, 44);
            }
            using (SolidBrush daire = new SolidBrush(Color.FromArgb(245, 255, 255, 255)))
            {
                g.FillEllipse(daire, cx - 17, cy - 17, 34, 34);
            }

            if (tur == MesajTuru.Basari)
            {
                using (Pen p = new Pen(CtaPembe, 3f))
                {
                    p.StartCap = LineCap.Round;
                    p.EndCap = LineCap.Round;
                    p.LineJoin = LineJoin.Round;
                    g.DrawLines(p, new PointF[]
                    {
                        new PointF(cx - 7.5f, cy + 0.5f),
                        new PointF(cx - 2f, cy + 6f),
                        new PointF(cx + 8f, cy - 5.5f)
                    });
                }
            }
            else if (tur == MesajTuru.Bilgi)
            {
                using (SolidBrush b = new SolidBrush(UstOrkide))
                {
                    g.FillEllipse(b, cx - 2.6f, cy - 9.5f, 5.2f, 5.2f);
                    using (GraphicsPath gp = YuvarlakYol(new Rectangle((int)cx - 2, (int)cy - 2, 5, 11), 2))
                    {
                        g.FillPath(b, gp);
                    }
                }
            }
            else if (tur == MesajTuru.Uyari)
            {
                using (SolidBrush b = new SolidBrush(Color.FromArgb(219, 39, 119)))
                {
                    using (GraphicsPath gp = YuvarlakYol(new Rectangle((int)cx - 2, (int)cy - 9, 5, 11), 2))
                    {
                        g.FillPath(b, gp);
                    }
                    g.FillEllipse(b, cx - 2.6f, cy + 4.5f, 5.2f, 5.2f);
                }
            }
            else if (tur == MesajTuru.Hata)
            {
                using (Pen p = new Pen(Color.FromArgb(190, 18, 60), 3f))
                {
                    p.StartCap = LineCap.Round;
                    p.EndCap = LineCap.Round;
                    g.DrawLine(p, cx - 6.5f, cy - 6.5f, cx + 6.5f, cy + 6.5f);
                    g.DrawLine(p, cx + 6.5f, cy - 6.5f, cx - 6.5f, cy + 6.5f);
                }
            }
            else
            {
                using (Font fQ = new Font("Segoe UI", 16.5F, FontStyle.Bold))
                {
                    Rectangle r = new Rectangle((int)cx - 14, (int)cy - 16, 28, 30);
                    TextRenderer.DrawText(g, "?", fQ, r, UstOrkide,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                }
            }
        }

        private static void IstatistikKartiCiz(Graphics g, Rectangle rect, string etiket, string deger, Color c1, Color c2)
        {
            // Yumuşak mor gölge
            using (GraphicsPath gpGolge = YuvarlakYol(new Rectangle(rect.X + 1, rect.Y + 4, rect.Width, rect.Height), 15))
            using (SolidBrush sbGolge = new SolidBrush(Color.FromArgb(30, 91, 10, 145)))
            {
                g.FillPath(sbGolge, gpGolge);
            }

            using (GraphicsPath gp = YuvarlakYol(rect, 15))
            {
                using (SolidBrush kb = new SolidBrush(InciBeyaz))
                {
                    g.FillPath(kb, gp);
                }

                g.SetClip(gp);
                Rectangle serit = new Rectangle(rect.X, rect.Y, rect.Width, 6);
                using (LinearGradientBrush sb = new LinearGradientBrush(serit, c1, c2, LinearGradientMode.Horizontal))
                {
                    g.FillRectangle(sb, serit);
                }
                g.ResetClip();

                using (Pen kp = new Pen(KenarOrkide, 1.3f))
                {
                    g.DrawPath(kp, gp);
                }
            }

            YildizCiz(g, rect.Right - 14, rect.Y + 18, 4.3f, Color.FromArgb(190, c1), false);

            using (Font fEtiket = new Font("Segoe UI", 8.2F, FontStyle.Bold))
            {
                Rectangle eRect = new Rectangle(rect.X + 6, rect.Y + 14, rect.Width - 12, 20);
                TextRenderer.DrawText(g, etiket, fEtiket, eRect, YaziSoluk,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }

            using (Font fDeger = new Font("Segoe UI", 17F, FontStyle.Bold))
            {
                Rectangle dRect = new Rectangle(rect.X + 6, rect.Y + 34, rect.Width - 12, 46);
                TextRenderer.DrawText(g, deger, fDeger, dRect, YaziMurdum,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
        }

        private static Button ButonOlustur(string metin, int x, int y, int w, int h, bool anaCta, Color zeminRengi)
        {
            Button btn = new Button();
            btn.Text = metin;
            btn.SetBounds(x, y, w, h);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.UseVisualStyleBackColor = false;
            btn.Cursor = Cursors.Hand;
            btn.Font = new Font("Segoe UI", 9.8F, FontStyle.Bold);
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

                using (SolidBrush z = new SolidBrush(zeminRengi))
                {
                    g.FillRectangle(z, cr);
                }

                Rectangle br = new Rectangle(0, basili ? 1 : 0, cr.Width - 1, cr.Height - 2);
                int r = Math.Min(13, br.Height / 2);

                Color c1, c2, c3, yazi, kenar;
                if (anaCta)
                {
                    c1 = hover ? Color.FromArgb(255, 77, 174) : CtaPembe;
                    c2 = hover ? Color.FromArgb(192, 68, 248) : CtaOrkide;
                    c3 = hover ? Color.FromArgb(139, 47, 201) : CtaMor;
                    yazi = Color.White;
                    kenar = hover ? Color.White : Color.FromArgb(245, 196, 250);
                }
                else
                {
                    c1 = hover ? Color.FromArgb(255, 224, 242) : Color.FromArgb(255, 245, 251);
                    c2 = hover ? Color.FromArgb(240, 212, 255) : Color.FromArgb(246, 232, 255);
                    c3 = hover ? Color.FromArgb(228, 192, 252) : Color.FromArgb(238, 218, 252);
                    yazi = YaziMurdum;
                    kenar = hover ? CtaPembe : Color.FromArgb(208, 146, 238);
                }

                using (GraphicsPath gp = YuvarlakYol(br, r))
                {
                    using (LinearGradientBrush gb = UcRenkFirca(br, c1, c2, c3, 0f))
                    {
                        g.FillPath(gb, gp);
                    }

                    Rectangle parlak = new Rectangle(br.X + 2, br.Y + 1, Math.Max(2, br.Width - 4), Math.Max(6, br.Height / 2));
                    using (GraphicsPath pp = YuvarlakYol(parlak, Math.Max(4, r - 2)))
                    using (LinearGradientBrush pb = new LinearGradientBrush(parlak,
                        Color.FromArgb(anaCta ? (hover ? 105 : 68) : 55, 255, 255, 255),
                        Color.FromArgb(0, 255, 255, 255), LinearGradientMode.Vertical))
                    {
                        g.FillPath(pb, pp);
                    }

                    using (Pen pen = new Pen(kenar, 1.2f))
                    {
                        g.DrawPath(pen, gp);
                    }
                }

                if (anaCta && br.Width >= 100)
                {
                    YildizCiz(g, br.X + 16, br.Y + br.Height / 2 - 4, hover ? 5f : 3.9f, Color.FromArgb(235, SimBeyaz), true);
                    YildizCiz(g, br.Right - 16, br.Y + br.Height / 2 + 4, hover ? 4.4f : 3.4f, Color.FromArgb(215, SimLila), false);
                }

                TextRenderer.DrawText(g, btn.Text, btn.Font, br, yazi,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            };

            return btn;
        }

        private static Button KapatButonuOlustur(int x, int y, Color arkaPlan)
        {
            Button btn = new Button();
            btn.SetBounds(x, y, 28, 28);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.UseVisualStyleBackColor = false;
            btn.Cursor = Cursors.Hand;
            btn.TabStop = false;
            CiftTamponAc(btn);

            bool hover = false;
            btn.MouseEnter += delegate { hover = true; btn.Invalidate(); };
            btn.MouseLeave += delegate { hover = false; btn.Invalidate(); };

            btn.Paint += delegate (object s, PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                KaliteAyarla(g);
                using (SolidBrush bg = new SolidBrush(arkaPlan))
                {
                    g.FillRectangle(bg, btn.ClientRectangle);
                }
                using (SolidBrush b = new SolidBrush(Color.FromArgb(hover ? 110 : 48, 255, 255, 255)))
                {
                    g.FillEllipse(b, 1, 1, 25, 25);
                }
                using (Pen p = new Pen(Color.White, 2f))
                {
                    p.StartCap = LineCap.Round;
                    p.EndCap = LineCap.Round;
                    g.DrawLine(p, 9, 9, 18, 18);
                    g.DrawLine(p, 18, 9, 9, 18);
                }
            };

            return btn;
        }

        private static void BesKoseliYildizCiz(Graphics g, float cx, float cy, float disYaricap, bool aktif)
        {
            float icYaricap = disYaricap * 0.44f;
            PointF[] noktalar = new PointF[10];
            double aci = -Math.PI / 2.0;
            double adim = Math.PI / 5.0;

            for (int i = 0; i < 10; i++)
            {
                float r = (i % 2 == 0) ? disYaricap : icYaricap;
                noktalar[i] = new PointF(cx + (float)(Math.Cos(aci) * r), cy + (float)(Math.Sin(aci) * r));
                aci += adim;
            }

            if (aktif)
            {
                using (SolidBrush halo = new SolidBrush(Color.FromArgb(72, 255, 232, 160)))
                {
                    g.FillEllipse(halo, cx - disYaricap * 1.15f, cy - disYaricap * 1.15f, disYaricap * 2.3f, disYaricap * 2.3f);
                }
                RectangleF kutu = new RectangleF(cx - disYaricap, cy - disYaricap, disYaricap * 2, disYaricap * 2);
                using (LinearGradientBrush gb = new LinearGradientBrush(kutu,
                    Color.FromArgb(255, 251, 235), Color.FromArgb(251, 191, 36), LinearGradientMode.Vertical))
                {
                    g.FillPolygon(gb, noktalar);
                }
                using (Pen pen = new Pen(Color.FromArgb(255, 255, 255), 1.3f))
                {
                    g.DrawPolygon(pen, noktalar);
                }
            }
            else
            {
                using (SolidBrush sb = new SolidBrush(Color.FromArgb(80, 255, 255, 255)))
                {
                    g.FillPolygon(sb, noktalar);
                }
                using (Pen pen = new Pen(Color.FromArgb(140, 255, 255, 255), 1.1f))
                {
                    g.DrawPolygon(pen, noktalar);
                }
            }
        }

        private static void YildizCiz(Graphics g, float cx, float cy, float r, Color renk, bool hale)
        {
            if (r <= 0.6f) return;
            if (hale)
            {
                using (SolidBrush h = new SolidBrush(Color.FromArgb(Math.Max(12, renk.A / 4), renk.R, renk.G, renk.B)))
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

        private static void CerceveCiz(Graphics g, Rectangle rect, int yaricap, Color renk, float kalinlik)
        {
            Rectangle cr = new Rectangle(1, 1, Math.Max(2, rect.Width - 3), Math.Max(2, rect.Height - 3));
            using (GraphicsPath gp = YuvarlakYol(cr, yaricap))
            using (Pen pen = new Pen(renk, kalinlik))
            {
                g.DrawPath(pen, gp);
            }
        }

        private static void YuvarlakPencereUygula(Form frm, int yaricap)
        {
            using (GraphicsPath gp = YuvarlakYol(new Rectangle(0, 0, frm.ClientSize.Width, frm.ClientSize.Height), yaricap))
            {
                Region eski = frm.Region;
                frm.Region = new Region(gp);
                if (eski != null) eski.Dispose();
            }
        }

        private static void SuruklemeEkle(Control tutulacak, Form hedefForm)
        {
            bool surukleniyor = false;
            Point baslangicNoktasi = Point.Empty;

            tutulacak.MouseDown += delegate (object s, MouseEventArgs e)
            {
                if (e.Button == MouseButtons.Left)
                {
                    surukleniyor = true;
                    baslangicNoktasi = e.Location;
                }
            };
            tutulacak.MouseMove += delegate (object s, MouseEventArgs e)
            {
                if (surukleniyor)
                {
                    Point yeni = hedefForm.PointToScreen(e.Location);
                    hedefForm.Location = new Point(yeni.X - baslangicNoktasi.X, yeni.Y - baslangicNoktasi.Y);
                }
            };
            tutulacak.MouseUp += delegate { surukleniyor = false; };
        }

        private static IWin32Window SahipFormBul()
        {
            if (Form.ActiveForm != null && !Form.ActiveForm.IsDisposed && Form.ActiveForm.Visible)
            {
                return Form.ActiveForm;
            }
            for (int i = Application.OpenForms.Count - 1; i >= 0; i--)
            {
                Form f = Application.OpenForms[i];
                if (f != null && !f.IsDisposed && f.Visible) return f;
            }
            return null;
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