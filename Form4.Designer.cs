using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace KoreceHafizaOyunu
{
    partial class Form4
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlUst;
        private Label lblBaslik;
        private Label lblAltBaslik;
        private Label lblSiraOzet;
        private Button btnRaporCsv;
        private Button btnRaporTxt;
        private Button btnKapat;

        private Panel pnlGovde;

        // Üst KPI Özet Şeridi
        private Panel pnlOzet;

        // Filtre ve Grafik Kontrolleri
        private Panel pnlFiltre;
        private ComboBox cmbSeviye;
        private ComboBox cmbGrafikTur;
        private ComboBox cmbKapsam;
        private CheckBox chkOrtalama;
        private Button btnYenile;

        // Grafikler
        private Panel pnlGrafikSol;
        private Chart chartPuan;
        private Label lblGrafikBos;

        private Panel pnlGrafikSag;
        private Chart chartDagilim;
        private Label lblDagilimBos;

        // Skor Geçmişi Tablosu
        private Panel pnlTablo;
        private DataGridView dgvSkorlar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.pnlUst = new Panel();
            this.lblBaslik = new Label();
            this.lblAltBaslik = new Label();
            this.lblSiraOzet = new Label();
            this.btnRaporCsv = new Button();
            this.btnRaporTxt = new Button();
            this.btnKapat = new Button();

            this.pnlGovde = new Panel();
            this.pnlOzet = new Panel();

            this.pnlFiltre = new Panel();
            this.cmbSeviye = new ComboBox();
            this.cmbGrafikTur = new ComboBox();
            this.cmbKapsam = new ComboBox();
            this.chkOrtalama = new CheckBox();
            this.btnYenile = new Button();

            this.pnlGrafikSol = new Panel();
            this.chartPuan = new Chart();
            this.lblGrafikBos = new Label();

            this.pnlGrafikSag = new Panel();
            this.chartDagilim = new Chart();
            this.lblDagilimBos = new Label();

            this.pnlTablo = new Panel();
            this.dgvSkorlar = new DataGridView();

            this.pnlUst.SuspendLayout();
            this.pnlGovde.SuspendLayout();
            this.pnlFiltre.SuspendLayout();
            this.pnlGrafikSol.SuspendLayout();
            this.pnlGrafikSag.SuspendLayout();
            this.pnlTablo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartPuan)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartDagilim)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSkorlar)).BeginInit();
            this.SuspendLayout();

            // 
            // pnlUst
            // 
            this.pnlUst.BackColor = Color.FromArgb(147, 51, 234);
            this.pnlUst.Controls.Add(this.lblBaslik);
            this.pnlUst.Controls.Add(this.lblAltBaslik);
            this.pnlUst.Controls.Add(this.lblSiraOzet);
            this.pnlUst.Controls.Add(this.btnRaporCsv);
            this.pnlUst.Controls.Add(this.btnRaporTxt);
            this.pnlUst.Controls.Add(this.btnKapat);
            this.pnlUst.Dock = DockStyle.Top;
            this.pnlUst.Location = new Point(0, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new Size(1040, 82);
            this.pnlUst.TabIndex = 0;

            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = false;
            this.lblBaslik.BackColor = Color.Transparent;
            this.lblBaslik.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblBaslik.ForeColor = Color.White;
            this.lblBaslik.Location = new Point(22, 12);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new Size(380, 32);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "İstatistikler & Grafikler";
            this.lblBaslik.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // lblAltBaslik
            // 
            this.lblAltBaslik.AutoSize = false;
            this.lblAltBaslik.BackColor = Color.Transparent;
            this.lblAltBaslik.Font = new Font("Segoe UI", 9.3F, FontStyle.Regular);
            this.lblAltBaslik.ForeColor = Color.FromArgb(255, 224, 244);
            this.lblAltBaslik.Location = new Point(24, 45);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Size = new Size(420, 22);
            this.lblAltBaslik.TabIndex = 1;
            this.lblAltBaslik.Text = "Performans ve oyun geçmişi analizi";
            this.lblAltBaslik.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // lblSiraOzet
            // 
            this.lblSiraOzet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblSiraOzet.AutoSize = false;
            this.lblSiraOzet.BackColor = Color.Transparent;
            this.lblSiraOzet.Font = new Font("Segoe UI", 9.1F, FontStyle.Bold);
            this.lblSiraOzet.ForeColor = Color.White;
            this.lblSiraOzet.Location = new Point(458, 23);
            this.lblSiraOzet.Name = "lblSiraOzet";
            this.lblSiraOzet.Size = new Size(198, 36);
            this.lblSiraOzet.TabIndex = 2;
            this.lblSiraOzet.Text = "Sıra: — • Bakiye: 0p";
            this.lblSiraOzet.TextAlign = ContentAlignment.MiddleCenter;

            // 
            // btnRaporCsv
            // 
            this.btnRaporCsv.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnRaporCsv.Cursor = Cursors.Hand;
            this.btnRaporCsv.FlatAppearance.BorderSize = 0;
            this.btnRaporCsv.FlatStyle = FlatStyle.Flat;
            this.btnRaporCsv.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnRaporCsv.ForeColor = Color.White;
            this.btnRaporCsv.Location = new Point(668, 24);
            this.btnRaporCsv.Name = "btnRaporCsv";
            this.btnRaporCsv.Size = new Size(118, 34);
            this.btnRaporCsv.TabIndex = 3;
            this.btnRaporCsv.TabStop = false;
            this.btnRaporCsv.Text = "CSV İndir";
            this.btnRaporCsv.UseVisualStyleBackColor = false;

            // 
            // btnRaporTxt
            // 
            this.btnRaporTxt.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnRaporTxt.Cursor = Cursors.Hand;
            this.btnRaporTxt.FlatAppearance.BorderSize = 0;
            this.btnRaporTxt.FlatStyle = FlatStyle.Flat;
            this.btnRaporTxt.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnRaporTxt.ForeColor = Color.White;
            this.btnRaporTxt.Location = new Point(794, 24);
            this.btnRaporTxt.Name = "btnRaporTxt";
            this.btnRaporTxt.Size = new Size(118, 34);
            this.btnRaporTxt.TabIndex = 4;
            this.btnRaporTxt.TabStop = false;
            this.btnRaporTxt.Text = "TXT Rapor";
            this.btnRaporTxt.UseVisualStyleBackColor = false;

            // 
            // btnKapat
            // 
            this.btnKapat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnKapat.Cursor = Cursors.Hand;
            this.btnKapat.FlatAppearance.BorderSize = 0;
            this.btnKapat.FlatStyle = FlatStyle.Flat;
            this.btnKapat.Font = new Font("Segoe UI", 9.1F, FontStyle.Bold);
            this.btnKapat.ForeColor = Color.FromArgb(91, 10, 145);
            this.btnKapat.Location = new Point(920, 24);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new Size(100, 34);
            this.btnKapat.TabIndex = 5;
            this.btnKapat.TabStop = false;
            this.btnKapat.Text = "← Menü";
            this.btnKapat.UseVisualStyleBackColor = false;

            // 
            // pnlGovde
            // 
            this.pnlGovde.BackColor = Color.FromArgb(255, 214, 235);
            this.pnlGovde.Controls.Add(this.pnlOzet);
            this.pnlGovde.Controls.Add(this.pnlFiltre);
            this.pnlGovde.Controls.Add(this.pnlGrafikSol);
            this.pnlGovde.Controls.Add(this.pnlGrafikSag);
            this.pnlGovde.Controls.Add(this.pnlTablo);
            this.pnlGovde.Dock = DockStyle.Fill;
            this.pnlGovde.Location = new Point(0, 82);
            this.pnlGovde.Name = "pnlGovde";
            this.pnlGovde.Size = new Size(1040, 638);
            this.pnlGovde.TabIndex = 1;

            // 
            // pnlOzet
            // 
            this.pnlOzet.BackColor = Color.Transparent;
            this.pnlOzet.Location = new Point(20, 12);
            this.pnlOzet.Name = "pnlOzet";
            this.pnlOzet.Size = new Size(1000, 84);
            this.pnlOzet.TabIndex = 0;

            // 
            // pnlFiltre
            // 
            this.pnlFiltre.BackColor = Color.White;
            this.pnlFiltre.Controls.Add(this.cmbSeviye);
            this.pnlFiltre.Controls.Add(this.cmbGrafikTur);
            this.pnlFiltre.Controls.Add(this.cmbKapsam);
            this.pnlFiltre.Controls.Add(this.chkOrtalama);
            this.pnlFiltre.Controls.Add(this.btnYenile);
            this.pnlFiltre.Location = new Point(20, 106);
            this.pnlFiltre.Name = "pnlFiltre";
            this.pnlFiltre.Size = new Size(1000, 62);
            this.pnlFiltre.TabIndex = 1;

            // 
            // cmbSeviye
            // 
            this.cmbSeviye.BackColor = Color.FromArgb(255, 245, 252);
            this.cmbSeviye.Cursor = Cursors.Hand;
            this.cmbSeviye.DrawMode = DrawMode.OwnerDrawFixed;
            this.cmbSeviye.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbSeviye.FlatStyle = FlatStyle.Flat;
            this.cmbSeviye.Font = new Font("Segoe UI", 9.1F, FontStyle.Bold);
            this.cmbSeviye.ForeColor = Color.FromArgb(59, 7, 100);
            this.cmbSeviye.ItemHeight = 22;
            this.cmbSeviye.Location = new Point(16, 25);
            this.cmbSeviye.Name = "cmbSeviye";
            this.cmbSeviye.Size = new Size(218, 28);
            this.cmbSeviye.TabIndex = 0;

            // 
            // cmbGrafikTur
            // 
            this.cmbGrafikTur.BackColor = Color.FromArgb(255, 245, 252);
            this.cmbGrafikTur.Cursor = Cursors.Hand;
            this.cmbGrafikTur.DrawMode = DrawMode.OwnerDrawFixed;
            this.cmbGrafikTur.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbGrafikTur.FlatStyle = FlatStyle.Flat;
            this.cmbGrafikTur.Font = new Font("Segoe UI", 9.1F, FontStyle.Bold);
            this.cmbGrafikTur.ForeColor = Color.FromArgb(59, 7, 100);
            this.cmbGrafikTur.ItemHeight = 22;
            this.cmbGrafikTur.Location = new Point(248, 25);
            this.cmbGrafikTur.Name = "cmbGrafikTur";
            this.cmbGrafikTur.Size = new Size(156, 28);
            this.cmbGrafikTur.TabIndex = 1;

            // 
            // cmbKapsam
            // 
            this.cmbKapsam.BackColor = Color.FromArgb(255, 245, 252);
            this.cmbKapsam.Cursor = Cursors.Hand;
            this.cmbKapsam.DrawMode = DrawMode.OwnerDrawFixed;
            this.cmbKapsam.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbKapsam.FlatStyle = FlatStyle.Flat;
            this.cmbKapsam.Font = new Font("Segoe UI", 9.1F, FontStyle.Bold);
            this.cmbKapsam.ForeColor = Color.FromArgb(59, 7, 100);
            this.cmbKapsam.ItemHeight = 22;
            this.cmbKapsam.Location = new Point(418, 25);
            this.cmbKapsam.Name = "cmbKapsam";
            this.cmbKapsam.Size = new Size(176, 28);
            this.cmbKapsam.TabIndex = 2;

            // 
            // chkOrtalama
            // 
            this.chkOrtalama.AutoSize = false;
            this.chkOrtalama.BackColor = Color.White;
            this.chkOrtalama.Checked = true;
            this.chkOrtalama.CheckState = CheckState.Checked;
            this.chkOrtalama.Cursor = Cursors.Hand;
            this.chkOrtalama.Font = new Font("Segoe UI", 9.1F, FontStyle.Bold);
            this.chkOrtalama.ForeColor = Color.FromArgb(59, 7, 100);
            this.chkOrtalama.Location = new Point(612, 26);
            this.chkOrtalama.Name = "chkOrtalama";
            this.chkOrtalama.Size = new Size(192, 26);
            this.chkOrtalama.TabIndex = 3;
            this.chkOrtalama.Text = "Ortalama Çizgisi";
            this.chkOrtalama.UseVisualStyleBackColor = false;

            // 
            // btnYenile
            // 
            this.btnYenile.Cursor = Cursors.Hand;
            this.btnYenile.FlatAppearance.BorderSize = 0;
            this.btnYenile.FlatStyle = FlatStyle.Flat;
            this.btnYenile.Font = new Font("Segoe UI", 9.3F, FontStyle.Bold);
            this.btnYenile.ForeColor = Color.White;
            this.btnYenile.Location = new Point(854, 15);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new Size(130, 34);
            this.btnYenile.TabIndex = 4;
            this.btnYenile.TabStop = false;
            this.btnYenile.Text = "Yenile";
            this.btnYenile.UseVisualStyleBackColor = false;

            // 
            // pnlGrafikSol
            // 
            this.pnlGrafikSol.BackColor = Color.White;
            this.pnlGrafikSol.Controls.Add(this.lblGrafikBos);
            this.pnlGrafikSol.Controls.Add(this.chartPuan);
            this.pnlGrafikSol.Location = new Point(20, 180);
            this.pnlGrafikSol.Name = "pnlGrafikSol";
            this.pnlGrafikSol.Size = new Size(646, 240);
            this.pnlGrafikSol.TabIndex = 2;

            // 
            // chartPuan
            // 
            this.chartPuan.BackColor = Color.White;
            this.chartPuan.Location = new Point(12, 38);
            this.chartPuan.Name = "chartPuan";
            this.chartPuan.Size = new Size(622, 190);
            this.chartPuan.TabIndex = 0;

            // 
            // lblGrafikBos
            // 
            this.lblGrafikBos.AutoSize = false;
            this.lblGrafikBos.BackColor = Color.FromArgb(255, 248, 253);
            this.lblGrafikBos.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblGrafikBos.ForeColor = Color.FromArgb(130, 72, 156);
            this.lblGrafikBos.Location = new Point(18, 44);
            this.lblGrafikBos.Name = "lblGrafikBos";
            this.lblGrafikBos.Size = new Size(610, 180);
            this.lblGrafikBos.TabIndex = 1;
            this.lblGrafikBos.Text = "Seçilen filtreye ait puan verisi henüz bulunmuyor.\nBir oyun tamamladığında gelişim grafiğin burada görünecek!";
            this.lblGrafikBos.TextAlign = ContentAlignment.MiddleCenter;
            this.lblGrafikBos.Visible = false;

            // 
            // pnlGrafikSag
            // 
            this.pnlGrafikSag.BackColor = Color.White;
            this.pnlGrafikSag.Controls.Add(this.lblDagilimBos);
            this.pnlGrafikSag.Controls.Add(this.chartDagilim);
            this.pnlGrafikSag.Location = new Point(678, 180);
            this.pnlGrafikSag.Name = "pnlGrafikSag";
            this.pnlGrafikSag.Size = new Size(342, 240);
            this.pnlGrafikSag.TabIndex = 3;

            // 
            // chartDagilim
            // 
            this.chartDagilim.BackColor = Color.White;
            this.chartDagilim.Location = new Point(10, 38);
            this.chartDagilim.Name = "chartDagilim";
            this.chartDagilim.Size = new Size(322, 190);
            this.chartDagilim.TabIndex = 0;

            // 
            // lblDagilimBos
            // 
            this.lblDagilimBos.AutoSize = false;
            this.lblDagilimBos.BackColor = Color.FromArgb(255, 248, 253);
            this.lblDagilimBos.Font = new Font("Segoe UI", 9.6F, FontStyle.Bold);
            this.lblDagilimBos.ForeColor = Color.FromArgb(130, 72, 156);
            this.lblDagilimBos.Location = new Point(16, 44);
            this.lblDagilimBos.Name = "lblDagilimBos";
            this.lblDagilimBos.Size = new Size(310, 180);
            this.lblDagilimBos.TabIndex = 1;
            this.lblDagilimBos.Text = "Seviye dağılımı için\nhenüz oyun kaydı yok.";
            this.lblDagilimBos.TextAlign = ContentAlignment.MiddleCenter;
            this.lblDagilimBos.Visible = false;

            // 
            // pnlTablo
            // 
            this.pnlTablo.BackColor = Color.White;
            this.pnlTablo.Controls.Add(this.dgvSkorlar);
            this.pnlTablo.Location = new Point(20, 432);
            this.pnlTablo.Name = "pnlTablo";
            this.pnlTablo.Size = new Size(1000, 194);
            this.pnlTablo.TabIndex = 4;

            // 
            // dgvSkorlar
            // 
            this.dgvSkorlar.AllowUserToAddRows = false;
            this.dgvSkorlar.AllowUserToDeleteRows = false;
            this.dgvSkorlar.AllowUserToResizeRows = false;
            this.dgvSkorlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSkorlar.BackgroundColor = Color.White;
            this.dgvSkorlar.BorderStyle = BorderStyle.None;
            this.dgvSkorlar.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvSkorlar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvSkorlar.EnableHeadersVisualStyles = false;
            this.dgvSkorlar.Location = new Point(14, 38);
            this.dgvSkorlar.MultiSelect = false;
            this.dgvSkorlar.Name = "dgvSkorlar";
            this.dgvSkorlar.ReadOnly = true;
            this.dgvSkorlar.RowHeadersVisible = false;
            this.dgvSkorlar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvSkorlar.Size = new Size(972, 144);
            this.dgvSkorlar.TabIndex = 0;

            // 
            // Form4
            // 
            this.AutoScaleMode = AutoScaleMode.None;
            this.BackColor = Color.FromArgb(255, 214, 235);
            this.ClientSize = new Size(1040, 720);
            this.Controls.Add(this.pnlGovde);
            this.Controls.Add(this.pnlUst);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form4";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Korece Hafıza Oyunu - İstatistikler & Grafikler";

            this.pnlUst.ResumeLayout(false);
            this.pnlGovde.ResumeLayout(false);
            this.pnlFiltre.ResumeLayout(false);
            this.pnlGrafikSol.ResumeLayout(false);
            this.pnlGrafikSag.ResumeLayout(false);
            this.pnlTablo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartPuan)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartDagilim)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSkorlar)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion
    }
}