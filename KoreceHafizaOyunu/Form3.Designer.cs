using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace KoreceHafizaOyunu
{
    partial class Form3
    {
        private IContainer components = null;

        private Panel pnlUst;
        private Label lblBaslik;
        private Label lblAltBaslik;
        private Label lblPuan;
        private Label lblHamle;
        private Label lblSure;
        private Label lblBilgi;
        private Button btnYeniden;
        private Button btnKapat;

        private Panel pnlGovde;
        private Panel pnlAraclar;
        private Label lblDurum;
        private Button btnJokerZaman;
        private Button btnJokerDikiz;
        private Button btnJokerKalkan;

        private Panel pnlTahtaSarici;
        private TableLayoutPanel tblTahta;
        private Panel pnlBasliyor;

        private Timer timerOyun;
        private Timer timerEslesme;
        private Timer timerOnizleme;
        private Timer timerBasliyor;
        private Timer timerDikiz;
        private Timer timerParilti;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new Container();

            this.pnlUst = new Panel();
            this.lblBaslik = new Label();
            this.lblAltBaslik = new Label();
            this.lblPuan = new Label();
            this.lblHamle = new Label();
            this.lblSure = new Label();
            this.lblBilgi = new Label();
            this.btnYeniden = new Button();
            this.btnKapat = new Button();

            this.pnlGovde = new Panel();
            this.pnlAraclar = new Panel();
            this.lblDurum = new Label();
            this.btnJokerZaman = new Button();
            this.btnJokerDikiz = new Button();
            this.btnJokerKalkan = new Button();

            this.pnlTahtaSarici = new Panel();
            this.tblTahta = new TableLayoutPanel();
            this.pnlBasliyor = new Panel();

            this.timerOyun = new Timer(this.components);
            this.timerEslesme = new Timer(this.components);
            this.timerOnizleme = new Timer(this.components);
            this.timerBasliyor = new Timer(this.components);
            this.timerDikiz = new Timer(this.components);
            this.timerParilti = new Timer(this.components);

            this.pnlUst.SuspendLayout();
            this.pnlGovde.SuspendLayout();
            this.pnlAraclar.SuspendLayout();
            this.pnlTahtaSarici.SuspendLayout();
            this.SuspendLayout();

            // ==================== ÜST BAR ====================
            this.pnlUst.Dock = DockStyle.Top;
            this.pnlUst.Location = new Point(0, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new Size(1040, 82);
            this.pnlUst.Controls.Add(this.lblBaslik);
            this.pnlUst.Controls.Add(this.lblAltBaslik);
            this.pnlUst.Controls.Add(this.lblPuan);
            this.pnlUst.Controls.Add(this.lblHamle);
            this.pnlUst.Controls.Add(this.lblSure);
            this.pnlUst.Controls.Add(this.lblBilgi);
            this.pnlUst.Controls.Add(this.btnYeniden);
            this.pnlUst.Controls.Add(this.btnKapat);

            this.lblBaslik.BackColor = Color.Transparent;
            this.lblBaslik.Font = new Font("Segoe UI", 16.5F, FontStyle.Bold);
            this.lblBaslik.ForeColor = Color.White;
            this.lblBaslik.Location = new Point(22, 13);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new Size(300, 32);
            this.lblBaslik.Text = "Korece Hafıza Oyunu";

            this.lblAltBaslik.BackColor = Color.Transparent;
            this.lblAltBaslik.Font = new Font("Segoe UI", 8.8F, FontStyle.Regular);
            this.lblAltBaslik.ForeColor = Color.FromArgb(252, 232, 255);
            this.lblAltBaslik.Location = new Point(24, 46);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Size = new Size(300, 22);
            this.lblAltBaslik.Text = "Seviye 1 • Misafir";

            this.lblPuan.BackColor = Color.Transparent;
            this.lblPuan.Font = new Font("Segoe UI", 8.8F, FontStyle.Bold);
            this.lblPuan.ForeColor = Color.White;
            this.lblPuan.Location = new Point(332, 22);
            this.lblPuan.Name = "lblPuan";
            this.lblPuan.Size = new Size(118, 38);
            this.lblPuan.Text = "Puan: 0";

            this.lblHamle.BackColor = Color.Transparent;
            this.lblHamle.Font = new Font("Segoe UI", 8.8F, FontStyle.Bold);
            this.lblHamle.ForeColor = Color.White;
            this.lblHamle.Location = new Point(458, 22);
            this.lblHamle.Name = "lblHamle";
            this.lblHamle.Size = new Size(116, 38);
            this.lblHamle.Text = "Hamle: 0";

            this.lblSure.BackColor = Color.Transparent;
            this.lblSure.Font = new Font("Segoe UI", 8.8F, FontStyle.Bold);
            this.lblSure.ForeColor = Color.White;
            this.lblSure.Location = new Point(582, 22);
            this.lblSure.Name = "lblSure";
            this.lblSure.Size = new Size(122, 38);
            this.lblSure.Text = "Süre: 40 sn";

            this.lblBilgi.BackColor = Color.Transparent;
            this.lblBilgi.Font = new Font("Segoe UI", 8.8F, FontStyle.Bold);
            this.lblBilgi.ForeColor = Color.White;
            this.lblBilgi.Location = new Point(712, 22);
            this.lblBilgi.Name = "lblBilgi";
            this.lblBilgi.Size = new Size(112, 38);
            this.lblBilgi.Text = "Çift: 0/3";

            this.btnYeniden.Cursor = Cursors.Hand;
            this.btnYeniden.FlatAppearance.BorderSize = 0;
            this.btnYeniden.FlatStyle = FlatStyle.Flat;
            this.btnYeniden.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnYeniden.ForeColor = Color.White;
            this.btnYeniden.Location = new Point(836, 23);
            this.btnYeniden.Name = "btnYeniden";
            this.btnYeniden.Size = new Size(92, 36);
            this.btnYeniden.TabStop = false;
            this.btnYeniden.Text = "Yeniden";
            this.btnYeniden.UseVisualStyleBackColor = false;

            this.btnKapat.Cursor = Cursors.Hand;
            this.btnKapat.FlatAppearance.BorderSize = 0;
            this.btnKapat.FlatStyle = FlatStyle.Flat;
            this.btnKapat.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnKapat.ForeColor = Color.FromArgb(91, 10, 145);
            this.btnKapat.Location = new Point(936, 23);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new Size(82, 36);
            this.btnKapat.TabStop = false;
            this.btnKapat.Text = "Kapat";
            this.btnKapat.UseVisualStyleBackColor = false;

            // ==================== ARAÇ ÇUBUĞU (DURUM + JOKERLER) ====================
            this.pnlAraclar.Dock = DockStyle.Top;
            this.pnlAraclar.Location = new Point(0, 0);
            this.pnlAraclar.Name = "pnlAraclar";
            this.pnlAraclar.Size = new Size(1040, 56);
            this.pnlAraclar.Controls.Add(this.lblDurum);
            this.pnlAraclar.Controls.Add(this.btnJokerZaman);
            this.pnlAraclar.Controls.Add(this.btnJokerDikiz);
            this.pnlAraclar.Controls.Add(this.btnJokerKalkan);

            this.lblDurum.BackColor = Color.Transparent;
            this.lblDurum.Font = new Font("Segoe UI", 9.6F, FontStyle.Bold);
            this.lblDurum.ForeColor = Color.FromArgb(91, 10, 145);
            this.lblDurum.Location = new Point(22, 10);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new Size(494, 36);
            this.lblDurum.Text = "Kartlar hazırlanıyor...";

            this.btnJokerZaman.Cursor = Cursors.Hand;
            this.btnJokerZaman.FlatAppearance.BorderSize = 0;
            this.btnJokerZaman.FlatStyle = FlatStyle.Flat;
            this.btnJokerZaman.Font = new Font("Segoe UI", 8.6F, FontStyle.Bold);
            this.btnJokerZaman.ForeColor = Color.White;
            this.btnJokerZaman.Location = new Point(530, 11);
            this.btnJokerZaman.Name = "btnJokerZaman";
            this.btnJokerZaman.Size = new Size(158, 34);
            this.btnJokerZaman.TabStop = false;
            this.btnJokerZaman.Text = "Süre Dondur (0)";
            this.btnJokerZaman.UseVisualStyleBackColor = false;

            this.btnJokerDikiz.Cursor = Cursors.Hand;
            this.btnJokerDikiz.FlatAppearance.BorderSize = 0;
            this.btnJokerDikiz.FlatStyle = FlatStyle.Flat;
            this.btnJokerDikiz.Font = new Font("Segoe UI", 8.6F, FontStyle.Bold);
            this.btnJokerDikiz.ForeColor = Color.White;
            this.btnJokerDikiz.Location = new Point(696, 11);
            this.btnJokerDikiz.Name = "btnJokerDikiz";
            this.btnJokerDikiz.Size = new Size(158, 34);
            this.btnJokerDikiz.TabStop = false;
            this.btnJokerDikiz.Text = "Simli Dikiz (0)";
            this.btnJokerDikiz.UseVisualStyleBackColor = false;

            this.btnJokerKalkan.Cursor = Cursors.Hand;
            this.btnJokerKalkan.FlatAppearance.BorderSize = 0;
            this.btnJokerKalkan.FlatStyle = FlatStyle.Flat;
            this.btnJokerKalkan.Font = new Font("Segoe UI", 8.6F, FontStyle.Bold);
            this.btnJokerKalkan.ForeColor = Color.White;
            this.btnJokerKalkan.Location = new Point(862, 11);
            this.btnJokerKalkan.Name = "btnJokerKalkan";
            this.btnJokerKalkan.Size = new Size(156, 34);
            this.btnJokerKalkan.TabStop = false;
            this.btnJokerKalkan.Text = "Hata Kalkanı (0)";
            this.btnJokerKalkan.UseVisualStyleBackColor = false;

            // ==================== TAHTA ALANI ====================
            this.pnlTahtaSarici.Dock = DockStyle.Fill;
            this.pnlTahtaSarici.Location = new Point(0, 56);
            this.pnlTahtaSarici.Name = "pnlTahtaSarici";
            this.pnlTahtaSarici.Padding = new Padding(18, 22, 18, 18);
            this.pnlTahtaSarici.Size = new Size(1040, 602);
            this.pnlTahtaSarici.Controls.Add(this.pnlBasliyor);
            this.pnlTahtaSarici.Controls.Add(this.tblTahta);

            this.tblTahta.BackColor = Color.Transparent;
            this.tblTahta.Dock = DockStyle.Fill;
            this.tblTahta.Location = new Point(18, 22);
            this.tblTahta.Name = "tblTahta";
            this.tblTahta.Size = new Size(1004, 562);

            this.pnlBasliyor.BackColor = Color.Transparent;
            this.pnlBasliyor.Location = new Point(280, 215);
            this.pnlBasliyor.Name = "pnlBasliyor";
            this.pnlBasliyor.Size = new Size(480, 152);
            this.pnlBasliyor.Visible = false;

            // ==================== GÖVDE ====================
            this.pnlGovde.Dock = DockStyle.Fill;
            this.pnlGovde.Location = new Point(0, 82);
            this.pnlGovde.Name = "pnlGovde";
            this.pnlGovde.Size = new Size(1040, 658);
            this.pnlGovde.Controls.Add(this.pnlAraclar);
            this.pnlGovde.Controls.Add(this.pnlTahtaSarici);

            // ==================== ZAMANLAYICILAR ====================
            this.timerOyun.Interval = 1000;
            this.timerEslesme.Interval = 700;
            this.timerOnizleme.Interval = 100;
            this.timerBasliyor.Interval = 1150;
            this.timerDikiz.Interval = 2500;
            this.timerParilti.Interval = 110;

            // ==================== FORM3 ====================
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(247, 214, 255);
            this.ClientSize = new Size(1040, 740);
            this.Controls.Add(this.pnlGovde);
            this.Controls.Add(this.pnlUst);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form3";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Korece Hafıza Oyunu";

            this.pnlUst.ResumeLayout(false);
            this.pnlGovde.ResumeLayout(false);
            this.pnlAraclar.ResumeLayout(false);
            this.pnlTahtaSarici.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}