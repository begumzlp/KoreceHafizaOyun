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
using System.Windows.Forms.DataVisualization.Charting;

namespace KoreceHafizaOyunu
{
    public partial class Form4 : Form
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

        private static readonly Color[] SeviyeRenkleri = new Color[]
        {
            Color.FromArgb(255, 20, 147),   // Seviye 1 - Hot Rose
            Color.FromArgb(168, 36, 230),   // Seviye 2 - Vivid Orchid
            Color.FromArgb(91, 10, 145),    // Seviye 3 - Deep Plum
            Color.FromArgb(244, 114, 182)   // Seviye 4 - Candy Pink
        };

        private sealed class SkorKaydi
        {
            public string KullaniciAdi { get; set; }
            public string Seviye { get; set; }
            public int SeviyeNo { get; set; }
            public int Puan { get; set; }
            public int HamleSayisi { get; set; }
            public int SureSaniye { get; set; }
            public DateTime? Tarih { get; set; }
            public string TarihMetni { get; set; }
        }

        private readonly string _kullaniciAdi;
        private readonly List<SkorKaydi> _tumSkorlar = new List<SkorKaydi>();
        private readonly List<SkorKaydi> _filtreliSkorlar = new List<SkorKaydi>();

        private Veritabani.OyuncuEnvanterBilgisi _envanter = new Veritabani.OyuncuEnvanterBilgisi();
        private int _acikKartSayisi = 0;
        private int _toplamKartSayisi = 16;
        private int _genelSira = 0;

        // Filtreli KPI değerleri
        private int _kpiOyunSayisi = 0;
        private int _kpiEnYuksek = 0;
        private double _kpiOrtalama = 0.0;
        private double _kpiOrtHamle = 0.0;
        private double _kpiOrtSure = 0.0;
        private int _kpiEnAzHamle = 0;

        private bool _yukleniyor = true;
        private Timer _pariltiTimer;
        private float _pariltiFaz = 0f;

        public Form4() : this("Misafir")
        {
        }

        public Form4(string kullaniciAdi)
        {
            _kullaniciAdi = string.IsNullOrWhiteSpace(kullaniciAdi) ? "Misafir" : kullaniciAdi.Trim();
            InitializeComponent();
            TabloKolonlariniKur();
            StilVeOlaylariBagla();

            this.Load += Form4_Load;
            this.FormClosed += Form4_FormClosed;
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            if (this.DesignMode) return;

            _yukleniyor = true;
            lblAltBaslik.Text = $"{_kullaniciAdi} • Performans, puan gelişimi ve oyun geçmişi analizi";

            FiltreleriDoldur();
            VerileriYukle();
            _yukleniyor = false;

            FiltreUygula();

            _pariltiTimer = new Timer();
            _pariltiTimer.Interval = 110;
            _pariltiTimer.Tick += delegate
            {
                if (this.IsDisposed || !this.Visible) return;
                _pariltiFaz += 0.16f;
                pnlUst.Invalidate();
            };
            _pariltiTimer.Start();
        }

        private void Form4_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (_pariltiTimer != null)
            {
                _pariltiTimer.Stop();
                _pariltiTimer.Dispose();
                _pariltiTimer = null;
            }
        }

        // ==================== VERİ & FİLTRE YÖNETİMİ ====================
        private void FiltreleriDoldur()
        {
            cmbSeviye.Items.Clear();
            cmbSeviye.Items.Add("Tüm Seviyeler");
            try
            {
                if (Veritabani.TumSeviyeler != null)
                {
                    foreach (object s in Veritabani.TumSeviyeler)
                    {
                        if (s != null) cmbSeviye.Items.Add(s.ToString());
                    }
                }
            }
            catch
            {
                // Yedek seviye seçenekleri aşağıda eklenir
            }
            if (cmbSeviye.Items.Count == 1)
            {
                cmbSeviye.Items.Add("Seviye 1 - Kolay (3x2)");
                cmbSeviye.Items.Add("Seviye 2 - Orta (3x4)");
                cmbSeviye.Items.Add("Seviye 3 - Zor (4x4)");
                cmbSeviye.Items.Add("Seviye 4 - Uzman (6x4)");
            }
            cmbSeviye.SelectedIndex = 0;

            cmbGrafikTur.Items.Clear();
            cmbGrafikTur.Items.Add("Sütun Grafik");
            cmbGrafikTur.Items.Add("Çizgi Grafik");
            cmbGrafikTur.Items.Add("Eğri Grafik");
            cmbGrafikTur.Items.Add("Alan Grafik");
            cmbGrafikTur.SelectedIndex = 0;

            cmbKapsam.Items.Clear();
            cmbKapsam.Items.Add("Kişisel Skorlarım");
            cmbKapsam.Items.Add("Tüm Oyuncular");
            cmbKapsam.SelectedIndex = 0;
        }

        private void VerileriYukle()
        {
            _tumSkorlar.Clear();
            _genelSira = 0;

            try
            {
                _envanter = Veritabani.EnvanterGetir(_kullaniciAdi);
            }
            catch
            {
                _envanter = new Veritabani.OyuncuEnvanterBilgisi();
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
                        "SELECT KullaniciAdi, Seviye, Puan, HamleSayisi, SureSaniye, Tarih " +
                        "FROM Skorlar ORDER BY Tarih ASC, rowid ASC", baglanti))
                    using (SQLiteDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            string kadi = dr.IsDBNull(0) ? "Misafir" : Convert.ToString(dr.GetValue(0)).Trim();
                            string seviye = dr.IsDBNull(1) ? "Seviye 1" : Convert.ToString(dr.GetValue(1)).Trim();
                            int puan = GuvenliInt(dr, 2);
                            int hamle = GuvenliInt(dr, 3);
                            int sure = GuvenliInt(dr, 4);
                            string tarihStr = dr.IsDBNull(5) ? string.Empty : Convert.ToString(dr.GetValue(5)).Trim();

                            DateTime parsedTarih;
                            DateTime? tarih = null;
                            if (DateTime.TryParse(tarihStr, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out parsedTarih) ||
                                DateTime.TryParse(tarihStr, new CultureInfo("tr-TR"), DateTimeStyles.AssumeLocal, out parsedTarih))
                            {
                                tarih = parsedTarih;
                                tarihStr = parsedTarih.ToString("dd.MM.yyyy HH:mm");
                            }

                            _tumSkorlar.Add(new SkorKaydi
                            {
                                KullaniciAdi = kadi,
                                Seviye = seviye,
                                SeviyeNo = SeviyeNoCoz(seviye),
                                Puan = puan,
                                HamleSayisi = hamle,
                                SureSaniye = sure,
                                Tarih = tarih,
                                TarihMetni = string.IsNullOrEmpty(tarihStr) ? "—" : tarihStr
                            });
                        }
                    }

                    // Genel oyuncu sıralaması (en iyi puana göre)
                    using (SQLiteCommand cmdSira = new SQLiteCommand(
                        "SELECT KullaniciAdi, MAX(Puan) AS EnIyi FROM Skorlar " +
                        "GROUP BY KullaniciAdi ORDER BY EnIyi DESC", baglanti))
                    using (SQLiteDataReader dr = cmdSira.ExecuteReader())
                    {
                        int sira = 0;
                        while (dr.Read())
                        {
                            sira++;
                            string oyuncu = dr.IsDBNull(0) ? string.Empty : Convert.ToString(dr.GetValue(0)).Trim();
                            if (string.Equals(oyuncu, _kullaniciAdi, StringComparison.OrdinalIgnoreCase))
                            {
                                _genelSira = sira;
                                break;
                            }
                        }
                    }
                }
            }
            catch
            {
                // Skorlar tablosu boşsa veya henüz kayıt yoksa varsayılan boş liste kullanılır
            }

            string siraStr = _genelSira > 0 ? $"#{_genelSira}" : "—";
            lblSiraOzet.Text = $"Sıra: {siraStr}  •  Bakiye: {_envanter.Bakiye}p";
            lblSiraOzet.Invalidate();
        }

        private void FiltreUygula()
        {
            if (_yukleniyor) return;

            _filtreliSkorlar.Clear();
            int seciliSeviyeNo = cmbSeviye.SelectedIndex; // 0 = Tümü, 1..4 = Seviye
            bool sadeceKisisel = (cmbKapsam.SelectedIndex <= 0);

            foreach (SkorKaydi kayit in _tumSkorlar)
            {
                if (sadeceKisisel && !string.Equals(kayit.KullaniciAdi, _kullaniciAdi, StringComparison.OrdinalIgnoreCase))
                    continue;

                if (seciliSeviyeNo > 0 && kayit.SeviyeNo != seciliSeviyeNo)
                    continue;

                _filtreliSkorlar.Add(kayit);
            }

            KpiHesapla();
            GrafikleriCiz();
            TabloyuDoldur();

            pnlOzet.Invalidate();
            pnlGrafikSol.Invalidate();
            pnlGrafikSag.Invalidate();
            pnlTablo.Invalidate();
        }

        private void KpiHesapla()
        {
            _kpiOyunSayisi = _filtreliSkorlar.Count;
            _kpiEnYuksek = 0;
            _kpiOrtalama = 0.0;
            _kpiOrtHamle = 0.0;
            _kpiOrtSure = 0.0;
            _kpiEnAzHamle = 0;

            if (_kpiOyunSayisi == 0) return;

            long topPuan = 0;
            long topHamle = 0;
            long topSure = 0;
            int minHamle = int.MaxValue;

            foreach (SkorKaydi k in _filtreliSkorlar)
            {
                topPuan += k.Puan;
                topHamle += k.HamleSayisi;
                topSure += k.SureSaniye;
                if (k.Puan > _kpiEnYuksek) _kpiEnYuksek = k.Puan;
                if (k.HamleSayisi > 0 && k.HamleSayisi < minHamle) minHamle = k.HamleSayisi;
            }

            _kpiOrtalama = (double)topPuan / _kpiOyunSayisi;
            _kpiOrtHamle = (double)topHamle / _kpiOyunSayisi;
            _kpiOrtSure = (double)topSure / _kpiOyunSayisi;
            _kpiEnAzHamle = minHamle == int.MaxValue ? 0 : minHamle;
        }

        // ==================== GRAFİKLER (CHARTING) ====================
        private void GrafikleriCiz()
        {
            PuanGrafiginiCiz();
            DagilimGrafiginiCiz();
        }

        private void PuanGrafiginiCiz()
        {
            chartPuan.Series.Clear();
            chartPuan.ChartAreas.Clear();
            chartPuan.Legends.Clear();

            bool veriVar = _filtreliSkorlar.Count > 0;
            chartPuan.Visible = veriVar;
            lblGrafikBos.Visible = !veriVar;
            if (!veriVar) return;

            // Okunabilirlik için grafikte son 30 oyunu göster
            int baslangic = Math.Max(0, _filtreliSkorlar.Count - 30);
            List<SkorKaydi> gosterilecek = _filtreliSkorlar.GetRange(baslangic, _filtreliSkorlar.Count - baslangic);

            ChartArea ca = new ChartArea("AnaAlan");
            ca.BackColor = Color.White;
            ca.BorderWidth = 0;

            ca.AxisX.MajorGrid.Enabled = false;
            ca.AxisX.LineColor = KenarOrkide;
            ca.AxisX.MajorTickMark.LineColor = KenarOrkide;
            ca.AxisX.LabelStyle.ForeColor = YaziSoluk;
            ca.AxisX.LabelStyle.Font = new Font("Segoe UI", 8F, FontStyle.Regular);
            ca.AxisX.Interval = gosterilecek.Count <= 15 ? 1 : Math.Ceiling(gosterilecek.Count / 10.0);
            ca.AxisX.IsMarginVisible = true;

            ca.AxisY.MajorGrid.Enabled = true;
            ca.AxisY.MajorGrid.LineColor = Color.FromArgb(242, 214, 248);
            ca.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dot;
            ca.AxisY.LineColor = Color.Transparent;
            ca.AxisY.MajorTickMark.Enabled = false;
            ca.AxisY.LabelStyle.ForeColor = YaziSoluk;
            ca.AxisY.LabelStyle.Font = new Font("Segoe UI", 8F, FontStyle.Regular);
            ca.AxisY.Minimum = 0;

            double maxDeger = _kpiOrtalama;
            foreach (SkorKaydi k in gosterilecek)
            {
                if (k.Puan > maxDeger) maxDeger = k.Puan;
            }
            ca.AxisY.Maximum = maxDeger <= 0 ? 100 : Math.Ceiling((maxDeger * 1.18) / 10.0) * 10.0;

            chartPuan.ChartAreas.Add(ca);
            chartPuan.AntiAliasing = AntiAliasingStyles.All;
            chartPuan.TextAntiAliasingQuality = TextAntiAliasingQuality.High;

            SeriesChartType tur = SeriesChartType.Column;
            switch (cmbGrafikTur.SelectedIndex)
            {
                case 1: tur = SeriesChartType.Line; break;
                case 2: tur = SeriesChartType.Spline; break;
                case 3: tur = SeriesChartType.Area; break;
            }

            Series seri = new Series("Puanlar")
            {
                ChartType = tur,
                ChartArea = "AnaAlan",
                IsValueShownAsLabel = gosterilecek.Count <= 14,
                LabelForeColor = YaziMurdum,
                Font = new Font("Segoe UI", 7.8F, FontStyle.Bold),
                BorderWidth = (tur == SeriesChartType.Column) ? 0 : 3
            };

            if (tur == SeriesChartType.Column)
            {
                seri.Color = CtaOrkide;
                seri.BackSecondaryColor = CtaPembe;
                seri.BackGradientStyle = GradientStyle.TopBottom;
                seri["PointWidth"] = gosterilecek.Count <= 6 ? "0.48" : "0.66";
            }
            else if (tur == SeriesChartType.Area)
            {
                seri.Color = Color.FromArgb(165, 255, 20, 147);
                seri.BackSecondaryColor = Color.FromArgb(45, 168, 36, 230);
                seri.BackGradientStyle = GradientStyle.TopBottom;
                seri.BorderColor = CtaOrkide;
                seri.MarkerStyle = MarkerStyle.Circle;
                seri.MarkerSize = 6;
                seri.MarkerColor = Color.White;
                seri.MarkerBorderColor = CtaPembe;
                seri.MarkerBorderWidth = 2;
            }
            else
            {
                seri.Color = CtaPembe;
                seri.MarkerStyle = MarkerStyle.Circle;
                seri.MarkerSize = 7;
                seri.MarkerColor = Color.White;
                seri.MarkerBorderColor = CtaOrkide;
                seri.MarkerBorderWidth = 2;
            }

            for (int i = 0; i < gosterilecek.Count; i++)
            {
                SkorKaydi k = gosterilecek[i];
                int oyunNo = baslangic + i + 1;
                DataPoint dp = new DataPoint(i + 1, k.Puan);
                dp.AxisLabel = k.Tarih.HasValue ? k.Tarih.Value.ToString("dd.MM") + "\n#" + oyunNo : "#" + oyunNo;
                dp.ToolTip =
                    $"{k.KullaniciAdi}\n" +
                    $"{k.Seviye}\n" +
                    $"Puan: {k.Puan}\n" +
                    $"Hamle: {k.HamleSayisi}\n" +
                    $"Süre: {SureMetni(k.SureSaniye)}\n" +
                    $"Tarih: {k.TarihMetni}";

                if (tur == SeriesChartType.Column)
                {
                    int rIdx = Math.Max(0, Math.Min(3, k.SeviyeNo - 1));
                    dp.Color = SeviyeRenkleri[rIdx];
                    dp.BackSecondaryColor = Parlat(SeviyeRenkleri[rIdx], 42);
                    dp.BackGradientStyle = GradientStyle.TopBottom;
                }

                seri.Points.Add(dp);
            }

            chartPuan.Series.Add(seri);

            if (chkOrtalama.Checked && gosterilecek.Count > 0)
            {
                StripLine ortCizgi = new StripLine
                {
                    Interval = 0,
                    IntervalOffset = _kpiOrtalama,
                    StripWidth = 0,
                    BorderColor = UstFusya,
                    BorderWidth = 2,
                    BorderDashStyle = ChartDashStyle.Dash,
                    Text = $"Ort: {_kpiOrtalama:0.0}",
                    TextAlignment = StringAlignment.Far,
                    TextLineAlignment = StringAlignment.Near,
                    ForeColor = UstFusya,
                    Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                    BackColor = Color.Transparent
                };
                ca.AxisY.StripLines.Add(ortCizgi);
            }
        }

        private void DagilimGrafiginiCiz()
        {
            chartDagilim.Series.Clear();
            chartDagilim.ChartAreas.Clear();
            chartDagilim.Legends.Clear();

            bool veriVar = _filtreliSkorlar.Count > 0;
            chartDagilim.Visible = veriVar;
            lblDagilimBos.Visible = !veriVar;
            if (!veriVar) return;

            int[] sayac = new int[5]; // 1..4
            foreach (SkorKaydi k in _filtreliSkorlar)
            {
                int idx = (k.SeviyeNo >= 1 && k.SeviyeNo <= 4) ? k.SeviyeNo : 1;
                sayac[idx]++;
            }

            ChartArea ca = new ChartArea("HalkaAlan");
            ca.BackColor = Color.White;
            ca.BorderWidth = 0;
            chartDagilim.ChartAreas.Add(ca);
            chartDagilim.AntiAliasing = AntiAliasingStyles.All;
            chartDagilim.TextAntiAliasingQuality = TextAntiAliasingQuality.High;

            Legend leg = new Legend("AltLegend")
            {
                Docking = Docking.Bottom,
                Alignment = StringAlignment.Center,
                BackColor = Color.White,
                ForeColor = YaziMurdum,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                MaximumAutoSize = 28f
            };
            chartDagilim.Legends.Add(leg);

            Series seri = new Series("Dagilim")
            {
                ChartType = SeriesChartType.Doughnut,
                ChartArea = "HalkaAlan",
                Legend = "AltLegend",
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                LabelForeColor = Color.White,
                BorderColor = Color.White,
                BorderWidth = 2
            };
            seri["DoughnutRadius"] = "56";
            seri["PieStartAngle"] = "270";
            seri["PieLabelStyle"] = "Inside";

            string[] kisaAdlar = { "", "S1 Kolay", "S2 Orta", "S3 Zor", "S4 Uzman" };
            for (int s = 1; s <= 4; s++)
            {
                if (sayac[s] <= 0) continue;
                int yuzde = (int)Math.Round(100.0 * sayac[s] / _filtreliSkorlar.Count);
                DataPoint dp = new DataPoint(0, sayac[s]);
                dp.Color = SeviyeRenkleri[s - 1];
                dp.Label = yuzde >= 9 ? $"%{yuzde}" : string.Empty;
                dp.LegendText = $"{kisaAdlar[s]} ({sayac[s]})";
                dp.ToolTip = $"{kisaAdlar[s]}: {sayac[s]} oyun (%{yuzde})";
                seri.Points.Add(dp);
            }

            chartDagilim.Series.Add(seri);
        }

        // ==================== TABLO KURULUMU ====================
        private void TabloKolonlariniKur()
        {
            dgvSkorlar.Columns.Clear();
            dgvSkorlar.AutoGenerateColumns = false;

            dgvSkorlar.ColumnHeadersHeight = 32;
            dgvSkorlar.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvSkorlar.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = UstOrkide,
                ForeColor = Color.White,
                SelectionBackColor = UstOrkide,
                SelectionForeColor = Color.White,
                Font = new Font("Segoe UI", 9.1F, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleCenter,
                Padding = new Padding(4, 0, 4, 0)
            };

            dgvSkorlar.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                ForeColor = YaziMurdum,
                SelectionBackColor = Color.FromArgb(243, 214, 255),
                SelectionForeColor = YaziMurdum,
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                Alignment = DataGridViewContentAlignment.MiddleCenter,
                Padding = new Padding(4, 0, 4, 0)
            };

            dgvSkorlar.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(255, 245, 252),
                ForeColor = YaziMurdum,
                SelectionBackColor = Color.FromArgb(243, 214, 255),
                SelectionForeColor = YaziMurdum
            };

            dgvSkorlar.GridColor = Color.FromArgb(242, 214, 248);
            dgvSkorlar.RowTemplate.Height = 28;

            dgvSkorlar.Columns.Add(new DataGridViewTextBoxColumn { Name = "colSira", HeaderText = "#", FillWeight = 7 });
            dgvSkorlar.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colOyuncu",
                HeaderText = "Oyuncu",
                FillWeight = 16,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleLeft }
            });
            dgvSkorlar.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colSeviye",
                HeaderText = "Seviye",
                FillWeight = 25,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleLeft }
            });
            dgvSkorlar.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colPuan",
                HeaderText = "Puan",
                FillWeight = 11,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    ForeColor = UstFusya
                }
            });
            dgvSkorlar.Columns.Add(new DataGridViewTextBoxColumn { Name = "colHamle", HeaderText = "Hamle", FillWeight = 11 });
            dgvSkorlar.Columns.Add(new DataGridViewTextBoxColumn { Name = "colSure", HeaderText = "Süre", FillWeight = 11 });
            dgvSkorlar.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTarih", HeaderText = "Tarih", FillWeight = 19 });
        }

        private void TabloyuDoldur()
        {
            dgvSkorlar.SuspendLayout();
            dgvSkorlar.Rows.Clear();

            // Tabloda en yeni kayıt en üstte
            int sira = 1;
            for (int i = _filtreliSkorlar.Count - 1; i >= 0; i--)
            {
                SkorKaydi k = _filtreliSkorlar[i];
                dgvSkorlar.Rows.Add(
                    sira++,
                    k.KullaniciAdi,
                    k.Seviye,
                    k.Puan,
                    k.HamleSayisi,
                    SureMetni(k.SureSaniye),
                    k.TarihMetni
                );
            }

            if (dgvSkorlar.Rows.Count > 0)
            {
                dgvSkorlar.ClearSelection();
            }
            dgvSkorlar.ResumeLayout(true);
        }

        // ==================== CSV & TXT DIŞA AKTARMA ====================
        private void BtnRaporCsv_Click(object sender, EventArgs e)
        {
            if (_filtreliSkorlar.Count == 0)
            {
                MesajFormu.Bilgi("Kayıt Bulunamadı", "CSV olarak dışa aktarılacak skor kaydı bulunmuyor.");
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = "İstatistikleri CSV Olarak Kaydet";
                sfd.Filter = "CSV Dosyası (*.csv)|*.csv";
                sfd.FileName = $"KoreceHafiza_Skorlar_{DosyaAdiTemizle(_kullaniciAdi)}_{DateTime.Now:yyyyMMdd_HHmm}.csv";

                if (sfd.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine("Oyuncu;Seviye;Puan;HamleSayisi;SureSaniye;Sure;Tarih");
                    for (int i = _filtreliSkorlar.Count - 1; i >= 0; i--)
                    {
                        SkorKaydi k = _filtreliSkorlar[i];
                        sb.AppendLine(string.Join(";",
                            CsvKacis(k.KullaniciAdi),
                            CsvKacis(k.Seviye),
                            k.Puan.ToString(),
                            k.HamleSayisi.ToString(),
                            k.SureSaniye.ToString(),
                            CsvKacis(SureMetni(k.SureSaniye)),
                            CsvKacis(k.TarihMetni)));
                    }

                    // UTF-8 BOM ile Excel'de Türkçe karakterler düzgün açılır
                    File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                    MesajFormu.Basari("CSV Raporu Hazır", $"Toplam {_filtreliSkorlar.Count} kayıt başarıyla dışa aktarıldı:\n{sfd.FileName}");
                }
                catch (Exception ex)
                {
                    MesajFormu.Hata("Dışa Aktarma Hatası", "CSV dosyası kaydedilemedi:\n" + ex.Message);
                }
            }
        }

        private void BtnRaporTxt_Click(object sender, EventArgs e)
        {
            if (_filtreliSkorlar.Count == 0)
            {
                MesajFormu.Bilgi("Kayıt Bulunamadı", "TXT raporu olarak dışa aktarılacak skor kaydı bulunmuyor.");
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = "İstatistik Raporunu TXT Olarak Kaydet";
                sfd.Filter = "Metin Dosyası (*.txt)|*.txt";
                sfd.FileName = $"KoreceHafiza_Rapor_{DosyaAdiTemizle(_kullaniciAdi)}_{DateTime.Now:yyyyMMdd_HHmm}.txt";

                if (sfd.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine("======================================================================");
                    sb.AppendLine("              KORECE HAFIZA OYUNU - İSTATİSTİK RAPORU");
                    sb.AppendLine("======================================================================");
                    sb.AppendLine($"Oyuncu           : {_kullaniciAdi}");
                    sb.AppendLine($"Rapor Tarihi     : {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
                    sb.AppendLine($"Kapsam           : {cmbKapsam.SelectedItem}");
                    sb.AppendLine($"Seviye Filtresi  : {cmbSeviye.SelectedItem}");
                    sb.AppendLine("----------------------------------------------------------------------");
                    sb.AppendLine($"Toplam Oyun      : {_kpiOyunSayisi}");
                    sb.AppendLine($"En Yüksek Puan   : {_kpiEnYuksek}");
                    sb.AppendLine($"Ortalama Puan    : {_kpiOrtalama:0.0}");
                    sb.AppendLine($"Ortalama Hamle   : {_kpiOrtHamle:0.0}");
                    sb.AppendLine($"Ortalama Süre    : {SureMetni((int)Math.Round(_kpiOrtSure))}");
                    sb.AppendLine($"Mağaza Bakiyesi  : {_envanter.Bakiye} Puan");
                    sb.AppendLine($"Koleksiyon       : {_acikKartSayisi} / {_toplamKartSayisi} Kart");
                    sb.AppendLine($"Genel Sıralama   : {(_genelSira > 0 ? "#" + _genelSira : "—")}");
                    sb.AppendLine("======================================================================");
                    sb.AppendLine("Sıra | Oyuncu         | Seviye                   | Puan | Hamle | Süre  | Tarih");
                    sb.AppendLine("----------------------------------------------------------------------");

                    int sira = 1;
                    for (int i = _filtreliSkorlar.Count - 1; i >= 0; i--)
                    {
                        SkorKaydi k = _filtreliSkorlar[i];
                        sb.AppendLine(string.Format("{0,4} | {1,-14} | {2,-24} | {3,4} | {4,5} | {5,5} | {6}",
                            sira++,
                            Kisalt(k.KullaniciAdi, 14),
                            Kisalt(k.Seviye, 24),
                            k.Puan,
                            k.HamleSayisi,
                            SureMetni(k.SureSaniye),
                            k.TarihMetni));
                    }

                    File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                    MesajFormu.Basari("TXT Raporu Hazır", $"Rapor dosyası başarıyla kaydedildi:\n{sfd.FileName}");
                }
                catch (Exception ex)
                {
                    MesajFormu.Hata("Dışa Aktarma Hatası", "TXT raporu kaydedilemedi:\n" + ex.Message);
                }
            }
        }

        // ==================== OLAYLAR & STİL KURULUMU ====================
        private void StilVeOlaylariBagla()
        {
            CiftTamponAc(this);
            CiftTamponAc(pnlUst);
            CiftTamponAc(lblBaslik);
            CiftTamponAc(lblAltBaslik);
            CiftTamponAc(lblSiraOzet);
            CiftTamponAc(pnlGovde);
            CiftTamponAc(pnlOzet);
            CiftTamponAc(pnlFiltre);
            CiftTamponAc(pnlGrafikSol);
            CiftTamponAc(pnlGrafikSag);
            CiftTamponAc(pnlTablo);
            CiftTamponAc(dgvSkorlar);

            pnlUst.Paint += PnlUst_Paint;
            lblBaslik.Paint += delegate (object s, PaintEventArgs e) { UstBarLabelCiz(e.Graphics, lblBaslik, true); };
            lblAltBaslik.Paint += delegate (object s, PaintEventArgs e) { UstBarLabelCiz(e.Graphics, lblAltBaslik, false); };
            lblSiraOzet.Paint += LblSiraOzet_Paint;

            UstCamButonStilVer(btnRaporCsv);
            UstCamButonStilVer(btnRaporTxt);
            UstBeyazButonStilVer(btnKapat);

            btnRaporCsv.Click += BtnRaporCsv_Click;
            btnRaporTxt.Click += BtnRaporTxt_Click;
            btnKapat.Click += delegate { this.Close(); };

            pnlGovde.Paint += PnlGovde_Paint;
            pnlOzet.Paint += PnlOzet_Paint;
            pnlFiltre.Paint += PnlFiltre_Paint;
            pnlGrafikSol.Paint += PnlGrafikSol_Paint;
            pnlGrafikSag.Paint += PnlGrafikSag_Paint;
            pnlTablo.Paint += PnlTablo_Paint;

            cmbSeviye.DrawItem += ComboRenkli_DrawItem;
            cmbGrafikTur.DrawItem += ComboRenkli_DrawItem;
            cmbKapsam.DrawItem += ComboRenkli_DrawItem;

            cmbSeviye.SelectedIndexChanged += delegate { FiltreUygula(); };
            cmbGrafikTur.SelectedIndexChanged += delegate { GrafikleriCiz(); pnlGrafikSol.Invalidate(); };
            cmbKapsam.SelectedIndexChanged += delegate { FiltreUygula(); };
            chkOrtalama.CheckedChanged += delegate { PuanGrafiginiCiz(); };

            AnaCtaButonStilVer(btnYenile);
            btnYenile.Click += delegate
            {
                VerileriYukle();
                FiltreUygula();
            };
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
                g.FillEllipse(bokeh, r.Width / 2 - 50, -32, 114, 114);
                g.FillEllipse(bokeh, r.Width - 134, -22, 128, 128);
            }

            float p1 = 0.65f + 0.35f * (float)Math.Sin(_pariltiFaz);
            float p2 = 0.65f + 0.35f * (float)Math.Sin(_pariltiFaz + 2f);
            YildizCiz(g, 330, 22, 5.4f * p1, Color.FromArgb(235, SimBeyaz), true);
            YildizCiz(g, 412, 52, 4.4f * p2, Color.FromArgb(220, SimLila), false);
            YildizCiz(g, 662, 16, 4.6f * p1, Color.FromArgb(225, SimBuz), false);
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

        private void LblSiraOzet_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            KaliteAyarla(g);
            Rectangle pr = new Rectangle(-lblSiraOzet.Left, -lblSiraOzet.Top, pnlUst.Width, pnlUst.Height);
            using (LinearGradientBrush bg = UcRenkFirca(pr, UstMor, UstOrkide, UstFusya, 0f))
            {
                g.FillRectangle(bg, lblSiraOzet.ClientRectangle);
            }

            Rectangle hap = new Rectangle(0, 0, lblSiraOzet.Width - 1, lblSiraOzet.Height - 1);
            using (GraphicsPath gp = YuvarlakYol(hap, 17))
            using (SolidBrush sb = new SolidBrush(Color.FromArgb(58, 255, 255, 255)))
            using (Pen p = new Pen(Color.FromArgb(182, 255, 255, 255), 1.2f))
            {
                g.FillPath(sb, gp);
                g.DrawPath(p, gp);
            }

            YildizCiz(g, 16, hap.Height / 2f, 5f, Color.FromArgb(255, 253, 224, 71), true);
            TextRenderer.DrawText(g, lblSiraOzet.Text, lblSiraOzet.Font,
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
            KartGolgesiCiz(g, pnlFiltre, 16);
            KartGolgesiCiz(g, pnlGrafikSol, 18);
            KartGolgesiCiz(g, pnlGrafikSag, 18);
            KartGolgesiCiz(g, pnlTablo, 18);
        }

        private void PnlOzet_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            KaliteAyarla(g);
            Rectangle r = pnlOzet.ClientRectangle;
            if (r.Width <= 1 || r.Height <= 1) return;

            using (LinearGradientBrush bg = UcRenkFirca(
                new Rectangle(-pnlOzet.Left, -pnlOzet.Top, pnlGovde.Width, pnlGovde.Height),
                ZeminPembe, ZeminOrta, ZeminLila, 28f))
            {
                g.FillRectangle(bg, r);
            }

            int gap = 12;
            int kw = (r.Width - gap * 4) / 5; // 190
            int kh = r.Height - 4;            // 80

            string ortHamleSure = _kpiOyunSayisi > 0
                ? $"{_kpiOrtHamle:0.0} • {SureMetni((int)Math.Round(_kpiOrtSure))}"
                : "—";

            OzetKartiCiz(g, new Rectangle(0, 0, kw, kh), "TOPLAM OYUN", _kpiOyunSayisi.ToString(), CtaOrkide, CtaPembe);
            OzetKartiCiz(g, new Rectangle(kw + gap, 0, kw, kh), "EN YÜKSEK PUAN", _kpiEnYuksek.ToString(), CtaPembe, UstFusya);
            OzetKartiCiz(g, new Rectangle((kw + gap) * 2, 0, kw, kh), "ORTALAMA PUAN", _kpiOrtalama.ToString("0.0"), UstMor, CtaOrkide);
            OzetKartiCiz(g, new Rectangle((kw + gap) * 3, 0, kw, kh), "ORT. HAMLE • SÜRE", ortHamleSure, Color.FromArgb(236, 72, 153), CtaOrkide);
            OzetKartiCiz(g, new Rectangle((kw + gap) * 4, 0, r.Width - (kw + gap) * 4, kh),
                "KOLEKSİYON • BAKİYE", $"{_acikKartSayisi}/{_toplamKartSayisi} • {_envanter.Bakiye}p", UstOrkide, CtaPembe);
        }

        private void OzetKartiCiz(Graphics g, Rectangle rect, string etiket, string deger, Color c1, Color c2)
        {
            Rectangle gr = new Rectangle(rect.X + 1, rect.Y + 4, rect.Width - 2, rect.Height - 1);
            using (GraphicsPath gpGolge = YuvarlakYol(gr, 15))
            using (SolidBrush sbGolge = new SolidBrush(Color.FromArgb(26, 91, 10, 145)))
            {
                g.FillPath(sbGolge, gpGolge);
            }

            Rectangle kr = new Rectangle(rect.X, rect.Y, rect.Width - 1, rect.Height - 2);
            using (GraphicsPath gp = YuvarlakYol(kr, 15))
            {
                using (SolidBrush sb = new SolidBrush(InciBeyaz)) g.FillPath(sb, gp);
                g.SetClip(gp);
                using (LinearGradientBrush ust = new LinearGradientBrush(
                    new Rectangle(kr.X, kr.Y, kr.Width, 5), c1, c2, LinearGradientMode.Horizontal))
                {
                    g.FillRectangle(ust, kr.X, kr.Y, kr.Width, 5);
                }
                g.ResetClip();
                using (Pen p = new Pen(KenarOrkide, 1.2f)) g.DrawPath(p, gp);
            }

            YildizCiz(g, kr.Right - 14, kr.Y + 17, 4f, Color.FromArgb(185, c1), false);

            using (Font fe = new Font("Segoe UI", 7.1F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, etiket, fe, new Rectangle(kr.X + 8, kr.Y + 12, kr.Width - 24, 16), YaziSoluk,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            }
            using (Font fd = new Font("Segoe UI", deger.Length > 10 ? 11.8F : 16.5F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, deger, fd, new Rectangle(kr.X + 8, kr.Y + 30, kr.Width - 16, 40), YaziMurdum,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            }
        }

        private void PnlFiltre_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            KaliteAyarla(g);
            Rectangle r = pnlFiltre.ClientRectangle;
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

            using (Font fe = new Font("Segoe UI", 7.4F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, "Seviye Filtresi", fe, new Rectangle(cmbSeviye.Left, 7, 160, 15), YaziSoluk,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                TextRenderer.DrawText(g, "Grafik Türü", fe, new Rectangle(cmbGrafikTur.Left, 7, 140, 15), YaziSoluk,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                TextRenderer.DrawText(g, "Kapsam", fe, new Rectangle(cmbKapsam.Left, 7, 140, 15), YaziSoluk,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }

            ComboCercevesiCiz(g, cmbSeviye);
            ComboCercevesiCiz(g, cmbGrafikTur);
            ComboCercevesiCiz(g, cmbKapsam);
        }

        private void ComboCercevesiCiz(Graphics g, ComboBox cmb)
        {
            Rectangle cr = Rectangle.Inflate(cmb.Bounds, 2, 2);
            using (GraphicsPath cp = YuvarlakYol(cr, 8))
            using (Pen pen = new Pen(CtaOrkide, 1.3f))
            {
                g.DrawPath(pen, cp);
            }
        }

        private void PnlGrafikSol_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            KaliteAyarla(g);
            KartArkaPlanCiz(g, pnlGrafikSol.ClientRectangle, 18, CtaPembe, CtaOrkide);

            string altEk = _filtreliSkorlar.Count > 30
                ? "Son 30 Oyun"
                : $"{_filtreliSkorlar.Count} Oyun";
            using (Font fb = new Font("Segoe UI", 10.6F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, "Puan Gelişimi", fb, new Rectangle(18, 10, 220, 22), YaziMurdum,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
            using (Font fa = new Font("Segoe UI", 8.2F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, altEk, fa, new Rectangle(pnlGrafikSol.Width - 150, 11, 130, 20), UstOrkide,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
            YildizCiz(g, pnlGrafikSol.Width - 158, 21, 4.2f, CtaPembe, false);
        }

        private void PnlGrafikSag_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            KaliteAyarla(g);
            KartArkaPlanCiz(g, pnlGrafikSag.ClientRectangle, 18, UstMor, CtaPembe);

            using (Font fb = new Font("Segoe UI", 10.6F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, "Seviye Dağılımı", fb, new Rectangle(16, 10, 200, 22), YaziMurdum,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
            YildizCiz(g, pnlGrafikSag.Width - 22, 21, 4.5f, CtaOrkide, false);
        }

        private void PnlTablo_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            KaliteAyarla(g);
            KartArkaPlanCiz(g, pnlTablo.ClientRectangle, 18, UstOrkide, CtaPembe);

            using (Font fb = new Font("Segoe UI", 10.6F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, "Skor Geçmişi", fb, new Rectangle(18, 9, 200, 22), YaziMurdum,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }

            string sagBilgi = _kpiOyunSayisi > 0
                ? $"Toplam {_kpiOyunSayisi} kayıt  •  En İyi: {_kpiEnYuksek} Puan  •  En Az Hamle: {(_kpiEnAzHamle > 0 ? _kpiEnAzHamle.ToString() : "—")}"
                : "Henüz kayıt bulunmuyor";
            using (Font fa = new Font("Segoe UI", 8.5F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, sagBilgi, fa, new Rectangle(240, 10, pnlTablo.Width - 258, 20), YaziSoluk,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            }
        }

        private void KartArkaPlanCiz(Graphics g, Rectangle r, int yaricap, Color c1, Color c2)
        {
            if (r.Width <= 1 || r.Height <= 1) return;
            using (SolidBrush dis = new SolidBrush(ZeminOrta)) g.FillRectangle(dis, r);

            Rectangle kr = new Rectangle(0, 0, r.Width - 1, r.Height - 1);
            using (GraphicsPath gp = YuvarlakYol(kr, yaricap))
            {
                using (SolidBrush zb = new SolidBrush(InciBeyaz)) g.FillPath(zb, gp);
                g.SetClip(gp);
                using (LinearGradientBrush ust = new LinearGradientBrush(
                    new Rectangle(0, 0, r.Width, 5), c1, c2, LinearGradientMode.Horizontal))
                {
                    g.FillRectangle(ust, 0, 0, r.Width, 5);
                }
                g.ResetClip();
                using (Pen p = new Pen(KenarOrkide, 1.3f)) g.DrawPath(p, gp);
            }
        }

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

            string metin = cmb.Items[e.Index].ToString();
            Rectangle mr = new Rectangle(e.Bounds.X + 8, e.Bounds.Y, e.Bounds.Width - 12, e.Bounds.Height);
            TextRenderer.DrawText(g, metin, cmb.Font, mr, secili ? Color.White : YaziMurdum,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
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
                using (GraphicsPath gp = YuvarlakYol(br, 12))
                {
                    using (LinearGradientBrush gb = UcRenkFirca(br,
                        hover ? Color.FromArgb(255, 77, 174) : CtaPembe,
                        hover ? Color.FromArgb(192, 68, 248) : CtaOrkide,
                        hover ? Color.FromArgb(139, 47, 201) : CtaMor, 0f))
                    {
                        g.FillPath(gb, gp);
                    }
                    Rectangle parlak = new Rectangle(br.X + 2, br.Y + 1, br.Width - 4, br.Height / 2);
                    using (GraphicsPath pp = YuvarlakYol(parlak, 9))
                    using (LinearGradientBrush pb = new LinearGradientBrush(parlak,
                        Color.FromArgb(hover ? 95 : 62, 255, 255, 255), Color.FromArgb(0, 255, 255, 255), LinearGradientMode.Vertical))
                    {
                        g.FillPath(pb, pp);
                    }
                    using (Pen p = new Pen(hover ? Color.White : Color.FromArgb(245, 196, 250), 1.2f)) g.DrawPath(p, gp);
                }

                YildizCiz(g, 18, br.Height / 2f, hover ? 5f : 4f, SimBeyaz, hover);
                TextRenderer.DrawText(g, btn.Text, btn.Font, new Rectangle(12, 0, br.Width - 18, br.Height), Color.White,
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

        private static string SureMetni(int saniye)
        {
            TimeSpan ts = TimeSpan.FromSeconds(Math.Max(0, saniye));
            return $"{(int)ts.TotalMinutes:00}:{ts.Seconds:00}";
        }

        private static string CsvKacis(string deger)
        {
            if (string.IsNullOrEmpty(deger)) return string.Empty;
            string temiz = deger.Replace("\"", "\"\"");
            if (temiz.IndexOfAny(new char[] { ';', '"', '\r', '\n' }) >= 0)
            {
                return "\"" + temiz + "\"";
            }
            return temiz;
        }

        private static string Kisalt(string metin, int maxUzunluk)
        {
            if (string.IsNullOrEmpty(metin)) return string.Empty;
            return metin.Length <= maxUzunluk ? metin : metin.Substring(0, maxUzunluk - 1) + "…";
        }

        private static string DosyaAdiTemizle(string ad)
        {
            if (string.IsNullOrWhiteSpace(ad)) return "Oyuncu";
            string sonuc = ad.Trim();
            foreach (char c in Path.GetInvalidFileNameChars())
            {
                sonuc = sonuc.Replace(c, '_');
            }
            return sonuc.Replace(' ', '_');
        }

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