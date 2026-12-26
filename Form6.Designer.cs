using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace KoreceHafizaOyunu
{
    partial class Form6
    {
        private IContainer components = null;

        private Panel pnlUst;
        private Label lblBaslik;
        private Label lblAltBaslik;
        private Label lblBakiyeRozet;
        private Button btnYenile;
        private Button btnKapat;

        private Panel pnlGovde;
        private Panel pnlSekmeler;
        private Button btnTabKutular;
        private Button btnTabAlbum;
        private Button btnTabMagaza;

        // Sekme 1: Şans Kutuları
        private Panel pnlKutular;
        private Panel pnlKutuUst;
        private Button btnKutuGul;
        private Button btnKutuOrkide;
        private Button btnKutuElmas;
        private Panel pnlKutuSonuc;

        // Sekme 2: Koleksiyon Albümü
        private Panel pnlAlbum;
        private Panel pnlAlbumUst;
        private Button btnFiltreTumu;
        private Button btnFiltreAcilan;
        private Button btnFiltreKilitli;
        private Label lblAlbumBilgi;
        private Panel pnlAlbumIzgara;

        // Sekme 3: Jokerler & Temalar
        private Panel pnlMagaza;
        private Label lblMagazaBakiye;
        private Button btnJokerZaman;
        private Button btnJokerDikiz;
        private Button btnJokerKalkan;
        private Button btnTema0;
        private Button btnTema1;
        private Button btnTema2;
        private Button btnTema3;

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
            this.lblBakiyeRozet = new Label();
            this.btnYenile = new Button();
            this.btnKapat = new Button();

            this.pnlGovde = new Panel();
            this.pnlSekmeler = new Panel();
            this.btnTabKutular = new Button();
            this.btnTabAlbum = new Button();
            this.btnTabMagaza = new Button();

            // Sekme 1
            this.pnlKutular = new Panel();
            this.pnlKutuUst = new Panel();
            this.btnKutuGul = new Button();
            this.btnKutuOrkide = new Button();
            this.btnKutuElmas = new Button();
            this.pnlKutuSonuc = new Panel();

            // Sekme 2
            this.pnlAlbum = new Panel();
            this.pnlAlbumUst = new Panel();
            this.btnFiltreTumu = new Button();
            this.btnFiltreAcilan = new Button();
            this.btnFiltreKilitli = new Button();
            this.lblAlbumBilgi = new Label();
            this.pnlAlbumIzgara = new Panel();

            // Sekme 3
            this.pnlMagaza = new Panel();
            this.lblMagazaBakiye = new Label();
            this.btnJokerZaman = new Button();
            this.btnJokerDikiz = new Button();
            this.btnJokerKalkan = new Button();
            this.btnTema0 = new Button();
            this.btnTema1 = new Button();
            this.btnTema2 = new Button();
            this.btnTema3 = new Button();

            this.pnlUst.SuspendLayout();
            this.pnlGovde.SuspendLayout();
            this.pnlSekmeler.SuspendLayout();
            this.pnlKutular.SuspendLayout();
            this.pnlAlbum.SuspendLayout();
            this.pnlMagaza.SuspendLayout();
            this.SuspendLayout();

            // ==================== ÜST BAR ====================
            this.pnlUst.Dock = DockStyle.Top;
            this.pnlUst.Location = new Point(0, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new Size(1040, 84);
            this.pnlUst.Controls.Add(this.lblBaslik);
            this.pnlUst.Controls.Add(this.lblAltBaslik);
            this.pnlUst.Controls.Add(this.lblBakiyeRozet);
            this.pnlUst.Controls.Add(this.btnYenile);
            this.pnlUst.Controls.Add(this.btnKapat);

            this.lblBaslik.BackColor = Color.Transparent;
            this.lblBaslik.Font = new Font("Segoe UI", 17.5F, FontStyle.Bold);
            this.lblBaslik.ForeColor = Color.White;
            this.lblBaslik.Location = new Point(26, 13);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new Size(490, 34);
            this.lblBaslik.Text = "Simli Mağaza & Koleksiyon";

            this.lblAltBaslik.BackColor = Color.Transparent;
            this.lblAltBaslik.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblAltBaslik.ForeColor = Color.FromArgb(252, 232, 255);
            this.lblAltBaslik.Location = new Point(28, 48);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Size = new Size(520, 22);
            this.lblAltBaslik.Text = "Şans kutuları, Kore kültürü kart albümü, jokerler ve temalar";

            this.lblBakiyeRozet.BackColor = Color.Transparent;
            this.lblBakiyeRozet.Font = new Font("Segoe UI", 9.1F, FontStyle.Bold);
            this.lblBakiyeRozet.ForeColor = Color.White;
            this.lblBakiyeRozet.Location = new Point(558, 25);
            this.lblBakiyeRozet.Name = "lblBakiyeRozet";
            this.lblBakiyeRozet.Size = new Size(262, 34);
            this.lblBakiyeRozet.Text = "Bakiye: 0 Puan  •  0/16 Kart";

            this.btnYenile.Cursor = Cursors.Hand;
            this.btnYenile.FlatAppearance.BorderSize = 0;
            this.btnYenile.FlatStyle = FlatStyle.Flat;
            this.btnYenile.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold);
            this.btnYenile.ForeColor = Color.White;
            this.btnYenile.Location = new Point(832, 24);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new Size(92, 36);
            this.btnYenile.TabIndex = 0;
            this.btnYenile.Text = "Yenile";
            this.btnYenile.UseVisualStyleBackColor = false;

            this.btnKapat.Cursor = Cursors.Hand;
            this.btnKapat.FlatAppearance.BorderSize = 0;
            this.btnKapat.FlatStyle = FlatStyle.Flat;
            this.btnKapat.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold);
            this.btnKapat.ForeColor = Color.FromArgb(91, 10, 145);
            this.btnKapat.Location = new Point(934, 24);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new Size(82, 36);
            this.btnKapat.TabIndex = 1;
            this.btnKapat.Text = "Kapat";
            this.btnKapat.UseVisualStyleBackColor = false;

            // ==================== GÖVDE & SEKMELER ====================
            this.pnlGovde.Dock = DockStyle.Fill;
            this.pnlGovde.Location = new Point(0, 84);
            this.pnlGovde.Name = "pnlGovde";
            this.pnlGovde.Size = new Size(1040, 644);
            this.pnlGovde.Controls.Add(this.pnlSekmeler);
            this.pnlGovde.Controls.Add(this.pnlKutular);
            this.pnlGovde.Controls.Add(this.pnlAlbum);
            this.pnlGovde.Controls.Add(this.pnlMagaza);

            this.pnlSekmeler.Location = new Point(20, 14);
            this.pnlSekmeler.Name = "pnlSekmeler";
            this.pnlSekmeler.Size = new Size(1000, 56);
            this.pnlSekmeler.Controls.Add(this.btnTabKutular);
            this.pnlSekmeler.Controls.Add(this.btnTabAlbum);
            this.pnlSekmeler.Controls.Add(this.btnTabMagaza);

            this.btnTabKutular.Cursor = Cursors.Hand;
            this.btnTabKutular.FlatAppearance.BorderSize = 0;
            this.btnTabKutular.FlatStyle = FlatStyle.Flat;
            this.btnTabKutular.Font = new Font("Segoe UI", 9.6F, FontStyle.Bold);
            this.btnTabKutular.Location = new Point(16, 10);
            this.btnTabKutular.Name = "btnTabKutular";
            this.btnTabKutular.Size = new Size(314, 38);
            this.btnTabKutular.TabIndex = 0;
            this.btnTabKutular.Text = "Şans Kutuları";
            this.btnTabKutular.UseVisualStyleBackColor = false;

            this.btnTabAlbum.Cursor = Cursors.Hand;
            this.btnTabAlbum.FlatAppearance.BorderSize = 0;
            this.btnTabAlbum.FlatStyle = FlatStyle.Flat;
            this.btnTabAlbum.Font = new Font("Segoe UI", 9.6F, FontStyle.Bold);
            this.btnTabAlbum.Location = new Point(342, 10);
            this.btnTabAlbum.Name = "btnTabAlbum";
            this.btnTabAlbum.Size = new Size(316, 38);
            this.btnTabAlbum.TabIndex = 1;
            this.btnTabAlbum.Text = "Koleksiyon Albümü (16)";
            this.btnTabAlbum.UseVisualStyleBackColor = false;

            this.btnTabMagaza.Cursor = Cursors.Hand;
            this.btnTabMagaza.FlatAppearance.BorderSize = 0;
            this.btnTabMagaza.FlatStyle = FlatStyle.Flat;
            this.btnTabMagaza.Font = new Font("Segoe UI", 9.6F, FontStyle.Bold);
            this.btnTabMagaza.Location = new Point(670, 10);
            this.btnTabMagaza.Name = "btnTabMagaza";
            this.btnTabMagaza.Size = new Size(314, 38);
            this.btnTabMagaza.TabIndex = 2;
            this.btnTabMagaza.Text = "Jokerler & Kart Temaları";
            this.btnTabMagaza.UseVisualStyleBackColor = false;

            // ==================== SEKME 1: ŞANS KUTULARI ====================
            this.pnlKutular.Location = new Point(20, 84);
            this.pnlKutular.Name = "pnlKutular";
            this.pnlKutular.Size = new Size(1000, 540);
            this.pnlKutular.Controls.Add(this.pnlKutuUst);
            this.pnlKutular.Controls.Add(this.btnKutuGul);
            this.pnlKutular.Controls.Add(this.btnKutuOrkide);
            this.pnlKutular.Controls.Add(this.btnKutuElmas);
            this.pnlKutular.Controls.Add(this.pnlKutuSonuc);

            this.pnlKutuUst.Location = new Point(16, 16);
            this.pnlKutuUst.Name = "pnlKutuUst";
            this.pnlKutuUst.Size = new Size(968, 56);

            this.btnKutuGul.Cursor = Cursors.Hand;
            this.btnKutuGul.FlatAppearance.BorderSize = 0;
            this.btnKutuGul.FlatStyle = FlatStyle.Flat;
            this.btnKutuGul.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnKutuGul.ForeColor = Color.White;
            this.btnKutuGul.Location = new Point(40, 286);
            this.btnKutuGul.Name = "btnKutuGul";
            this.btnKutuGul.Size = new Size(264, 38);
            this.btnKutuGul.Text = "Gül Kutusu Aç (50 Puan)";
            this.btnKutuGul.UseVisualStyleBackColor = false;

            this.btnKutuOrkide.Cursor = Cursors.Hand;
            this.btnKutuOrkide.FlatAppearance.BorderSize = 0;
            this.btnKutuOrkide.FlatStyle = FlatStyle.Flat;
            this.btnKutuOrkide.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnKutuOrkide.ForeColor = Color.White;
            this.btnKutuOrkide.Location = new Point(368, 286);
            this.btnKutuOrkide.Name = "btnKutuOrkide";
            this.btnKutuOrkide.Size = new Size(264, 38);
            this.btnKutuOrkide.Text = "Orkide Kutusu Aç (150 Puan)";
            this.btnKutuOrkide.UseVisualStyleBackColor = false;

            this.btnKutuElmas.Cursor = Cursors.Hand;
            this.btnKutuElmas.FlatAppearance.BorderSize = 0;
            this.btnKutuElmas.FlatStyle = FlatStyle.Flat;
            this.btnKutuElmas.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnKutuElmas.ForeColor = Color.White;
            this.btnKutuElmas.Location = new Point(696, 286);
            this.btnKutuElmas.Name = "btnKutuElmas";
            this.btnKutuElmas.Size = new Size(264, 38);
            this.btnKutuElmas.Text = "Elmas Kutusu Aç (350 Puan)";
            this.btnKutuElmas.UseVisualStyleBackColor = false;

            this.pnlKutuSonuc.Location = new Point(16, 352);
            this.pnlKutuSonuc.Name = "pnlKutuSonuc";
            this.pnlKutuSonuc.Size = new Size(968, 172);

            // ==================== SEKME 2: KOLEKSİYON ALBÜMÜ ====================
            this.pnlAlbum.Location = new Point(20, 84);
            this.pnlAlbum.Name = "pnlAlbum";
            this.pnlAlbum.Size = new Size(1000, 540);
            this.pnlAlbum.Visible = false;
            this.pnlAlbum.Controls.Add(this.pnlAlbumUst);
            this.pnlAlbum.Controls.Add(this.btnFiltreTumu);
            this.pnlAlbum.Controls.Add(this.btnFiltreAcilan);
            this.pnlAlbum.Controls.Add(this.btnFiltreKilitli);
            this.pnlAlbum.Controls.Add(this.lblAlbumBilgi);
            this.pnlAlbum.Controls.Add(this.pnlAlbumIzgara);

            this.pnlAlbumUst.Location = new Point(16, 16);
            this.pnlAlbumUst.Name = "pnlAlbumUst";
            this.pnlAlbumUst.Size = new Size(968, 62);

            this.btnFiltreTumu.Cursor = Cursors.Hand;
            this.btnFiltreTumu.FlatAppearance.BorderSize = 0;
            this.btnFiltreTumu.FlatStyle = FlatStyle.Flat;
            this.btnFiltreTumu.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.btnFiltreTumu.Location = new Point(16, 86);
            this.btnFiltreTumu.Name = "btnFiltreTumu";
            this.btnFiltreTumu.Size = new Size(102, 28);
            this.btnFiltreTumu.Text = "Tümü (16)";
            this.btnFiltreTumu.UseVisualStyleBackColor = false;

            this.btnFiltreAcilan.Cursor = Cursors.Hand;
            this.btnFiltreAcilan.FlatAppearance.BorderSize = 0;
            this.btnFiltreAcilan.FlatStyle = FlatStyle.Flat;
            this.btnFiltreAcilan.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.btnFiltreAcilan.Location = new Point(126, 86);
            this.btnFiltreAcilan.Name = "btnFiltreAcilan";
            this.btnFiltreAcilan.Size = new Size(112, 28);
            this.btnFiltreAcilan.Text = "Açılanlar (0)";
            this.btnFiltreAcilan.UseVisualStyleBackColor = false;

            this.btnFiltreKilitli.Cursor = Cursors.Hand;
            this.btnFiltreKilitli.FlatAppearance.BorderSize = 0;
            this.btnFiltreKilitli.FlatStyle = FlatStyle.Flat;
            this.btnFiltreKilitli.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.btnFiltreKilitli.Location = new Point(246, 86);
            this.btnFiltreKilitli.Name = "btnFiltreKilitli";
            this.btnFiltreKilitli.Size = new Size(102, 28);
            this.btnFiltreKilitli.Text = "Kilitli (16)";
            this.btnFiltreKilitli.UseVisualStyleBackColor = false;

            this.lblAlbumBilgi.BackColor = Color.Transparent;
            this.lblAlbumBilgi.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
            this.lblAlbumBilgi.ForeColor = Color.FromArgb(130, 72, 156);
            this.lblAlbumBilgi.Location = new Point(360, 86);
            this.lblAlbumBilgi.Name = "lblAlbumBilgi";
            this.lblAlbumBilgi.Size = new Size(624, 28);
            this.lblAlbumBilgi.Text = "Kartların üzerine tıklayarak detaylarını ve tekrar bonus puanını görebilirsin.";
            this.lblAlbumBilgi.TextAlign = ContentAlignment.MiddleRight;

            this.pnlAlbumIzgara.Cursor = Cursors.Hand;
            this.pnlAlbumIzgara.Location = new Point(16, 122);
            this.pnlAlbumIzgara.Name = "pnlAlbumIzgara";
            this.pnlAlbumIzgara.Size = new Size(968, 402);

            // ==================== SEKME 3: JOKERLER & TEMALAR ====================
            this.pnlMagaza.Location = new Point(20, 84);
            this.pnlMagaza.Name = "pnlMagaza";
            this.pnlMagaza.Size = new Size(1000, 540);
            this.pnlMagaza.Visible = false;
            this.pnlMagaza.Controls.Add(this.lblMagazaBakiye);
            this.pnlMagaza.Controls.Add(this.btnJokerZaman);
            this.pnlMagaza.Controls.Add(this.btnJokerDikiz);
            this.pnlMagaza.Controls.Add(this.btnJokerKalkan);
            this.pnlMagaza.Controls.Add(this.btnTema0);
            this.pnlMagaza.Controls.Add(this.btnTema1);
            this.pnlMagaza.Controls.Add(this.btnTema2);
            this.pnlMagaza.Controls.Add(this.btnTema3);

            this.lblMagazaBakiye.BackColor = Color.Transparent;
            this.lblMagazaBakiye.Font = new Font("Segoe UI", 9.4F, FontStyle.Bold);
            this.lblMagazaBakiye.ForeColor = Color.FromArgb(147, 51, 234);
            this.lblMagazaBakiye.Location = new Point(620, 14);
            this.lblMagazaBakiye.Name = "lblMagazaBakiye";
            this.lblMagazaBakiye.Size = new Size(364, 24);
            this.lblMagazaBakiye.Text = "Mevcut Bakiye: 0 Puan";
            this.lblMagazaBakiye.TextAlign = ContentAlignment.MiddleRight;

            this.btnJokerZaman.Cursor = Cursors.Hand;
            this.btnJokerZaman.FlatAppearance.BorderSize = 0;
            this.btnJokerZaman.FlatStyle = FlatStyle.Flat;
            this.btnJokerZaman.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold);
            this.btnJokerZaman.ForeColor = Color.White;
            this.btnJokerZaman.Location = new Point(40, 158);
            this.btnJokerZaman.Name = "btnJokerZaman";
            this.btnJokerZaman.Size = new Size(264, 34);
            this.btnJokerZaman.Text = "Satın Al (80 Puan)";
            this.btnJokerZaman.UseVisualStyleBackColor = false;

            this.btnJokerDikiz.Cursor = Cursors.Hand;
            this.btnJokerDikiz.FlatAppearance.BorderSize = 0;
            this.btnJokerDikiz.FlatStyle = FlatStyle.Flat;
            this.btnJokerDikiz.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold);
            this.btnJokerDikiz.ForeColor = Color.White;
            this.btnJokerDikiz.Location = new Point(368, 158);
            this.btnJokerDikiz.Name = "btnJokerDikiz";
            this.btnJokerDikiz.Size = new Size(264, 34);
            this.btnJokerDikiz.Text = "Satın Al (120 Puan)";
            this.btnJokerDikiz.UseVisualStyleBackColor = false;

            this.btnJokerKalkan.Cursor = Cursors.Hand;
            this.btnJokerKalkan.FlatAppearance.BorderSize = 0;
            this.btnJokerKalkan.FlatStyle = FlatStyle.Flat;
            this.btnJokerKalkan.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold);
            this.btnJokerKalkan.ForeColor = Color.White;
            this.btnJokerKalkan.Location = new Point(696, 158);
            this.btnJokerKalkan.Name = "btnJokerKalkan";
            this.btnJokerKalkan.Size = new Size(264, 34);
            this.btnJokerKalkan.Text = "Satın Al (150 Puan)";
            this.btnJokerKalkan.UseVisualStyleBackColor = false;

            this.btnTema0.Cursor = Cursors.Hand;
            this.btnTema0.FlatAppearance.BorderSize = 0;
            this.btnTema0.FlatStyle = FlatStyle.Flat;
            this.btnTema0.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnTema0.Location = new Point(32, 472);
            this.btnTema0.Name = "btnTema0";
            this.btnTema0.Size = new Size(199, 34);
            this.btnTema0.Text = "Seçili Tema";
            this.btnTema0.UseVisualStyleBackColor = false;

            this.btnTema1.Cursor = Cursors.Hand;
            this.btnTema1.FlatAppearance.BorderSize = 0;
            this.btnTema1.FlatStyle = FlatStyle.Flat;
            this.btnTema1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnTema1.Location = new Point(277, 472);
            this.btnTema1.Name = "btnTema1";
            this.btnTema1.Size = new Size(199, 34);
            this.btnTema1.Text = "200 Puan";
            this.btnTema1.UseVisualStyleBackColor = false;

            this.btnTema2.Cursor = Cursors.Hand;
            this.btnTema2.FlatAppearance.BorderSize = 0;
            this.btnTema2.FlatStyle = FlatStyle.Flat;
            this.btnTema2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnTema2.Location = new Point(522, 472);
            this.btnTema2.Name = "btnTema2";
            this.btnTema2.Size = new Size(199, 34);
            this.btnTema2.Text = "250 Puan";
            this.btnTema2.UseVisualStyleBackColor = false;

            this.btnTema3.Cursor = Cursors.Hand;
            this.btnTema3.FlatAppearance.BorderSize = 0;
            this.btnTema3.FlatStyle = FlatStyle.Flat;
            this.btnTema3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnTema3.Location = new Point(767, 472);
            this.btnTema3.Name = "btnTema3";
            this.btnTema3.Size = new Size(199, 34);
            this.btnTema3.Text = "400 Puan";
            this.btnTema3.UseVisualStyleBackColor = false;

            // ==================== FORM6 ====================
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(247, 214, 255);
            this.ClientSize = new Size(1040, 728);
            this.Controls.Add(this.pnlGovde);
            this.Controls.Add(this.pnlUst);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form6";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Korece Hafıza Oyunu — Simli Mağaza & Koleksiyon";

            this.pnlUst.ResumeLayout(false);
            this.pnlGovde.ResumeLayout(false);
            this.pnlSekmeler.ResumeLayout(false);
            this.pnlKutular.ResumeLayout(false);
            this.pnlAlbum.ResumeLayout(false);
            this.pnlMagaza.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}