using System.Drawing;
using System.Windows.Forms;

namespace KoreceHafizaOyunu
{
    partial class Form5
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlUst;
        private Label lblBaslik;
        private Label lblAltBaslik;
        private Label lblOzetRozet;
        private Button btnYenile;
        private Button btnKapat;

        private Panel pnlGovde;

        // Özel Sekme Şeridi
        private Panel pnlSekmeler;
        private Button btnTabKursu;
        private Button btnTabRozet;
        private Button btnTabSozluk;
        private Button btnTabKurallar;

        // Sekme 1: Şampiyonlar Kürsüsü
        private Panel pnlKursu;
        private ComboBox cmbKursuSeviye;
        private Label lblKursuBilgi;
        private Panel pnlPodyum;
        private DataGridView dgvKursu;

        // Sekme 2: Başarım Rozetleri
        private Panel pnlRozetler;
        private Panel pnlRozetUst;
        private Panel pnlRozetIzgara;

        // Sekme 3: Kelime Sözlüğü
        private Panel pnlSozluk;
        private TextBox txtAra;
        private Label lblKelimeSayisi;
        private Button btnSozlukDisaAktar;
        private Button btnKelimeSil;
        private TextBox txtKorece;
        private TextBox txtTurkce;
        private TextBox txtOkunus;
        private TextBox txtKategori;
        private Button btnKelimeEkle;
        private DataGridView dgvSozluk;

        // Sekme 4: Kurallar & Rehber
        private Panel pnlKurallar;
        private Panel pnlKurallarIcerik;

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
            this.lblOzetRozet = new Label();
            this.btnYenile = new Button();
            this.btnKapat = new Button();

            this.pnlGovde = new Panel();

            this.pnlSekmeler = new Panel();
            this.btnTabKursu = new Button();
            this.btnTabRozet = new Button();
            this.btnTabSozluk = new Button();
            this.btnTabKurallar = new Button();

            this.pnlKursu = new Panel();
            this.cmbKursuSeviye = new ComboBox();
            this.lblKursuBilgi = new Label();
            this.pnlPodyum = new Panel();
            this.dgvKursu = new DataGridView();

            this.pnlRozetler = new Panel();
            this.pnlRozetUst = new Panel();
            this.pnlRozetIzgara = new Panel();

            this.pnlSozluk = new Panel();
            this.txtAra = new TextBox();
            this.lblKelimeSayisi = new Label();
            this.btnSozlukDisaAktar = new Button();
            this.btnKelimeSil = new Button();
            this.txtKorece = new TextBox();
            this.txtTurkce = new TextBox();
            this.txtOkunus = new TextBox();
            this.txtKategori = new TextBox();
            this.btnKelimeEkle = new Button();
            this.dgvSozluk = new DataGridView();

            this.pnlKurallar = new Panel();
            this.pnlKurallarIcerik = new Panel();

            this.pnlUst.SuspendLayout();
            this.pnlGovde.SuspendLayout();
            this.pnlSekmeler.SuspendLayout();
            this.pnlKursu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKursu)).BeginInit();
            this.pnlRozetler.SuspendLayout();
            this.pnlSozluk.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSozluk)).BeginInit();
            this.pnlKurallar.SuspendLayout();
            this.SuspendLayout();

            // 
            // pnlUst
            // 
            this.pnlUst.BackColor = Color.FromArgb(147, 51, 234);
            this.pnlUst.Controls.Add(this.lblBaslik);
            this.pnlUst.Controls.Add(this.lblAltBaslik);
            this.pnlUst.Controls.Add(this.lblOzetRozet);
            this.pnlUst.Controls.Add(this.btnYenile);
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
            this.lblBaslik.Font = new Font("Segoe UI", 15.5F, FontStyle.Bold);
            this.lblBaslik.ForeColor = Color.White;
            this.lblBaslik.Location = new Point(22, 12);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new Size(460, 32);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Kürsü, Rozetler & Sözlük";
            this.lblBaslik.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // lblAltBaslik
            // 
            this.lblAltBaslik.AutoSize = false;
            this.lblAltBaslik.BackColor = Color.Transparent;
            this.lblAltBaslik.Font = new Font("Segoe UI", 9.2F, FontStyle.Regular);
            this.lblAltBaslik.ForeColor = Color.FromArgb(255, 224, 244);
            this.lblAltBaslik.Location = new Point(24, 45);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Size = new Size(500, 22);
            this.lblAltBaslik.TabIndex = 1;
            this.lblAltBaslik.Text = "Liderlik sıralaması, başarımlar, kelime yönetimi ve oyun kuralları";
            this.lblAltBaslik.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // lblOzetRozet
            // 
            this.lblOzetRozet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblOzetRozet.AutoSize = false;
            this.lblOzetRozet.BackColor = Color.Transparent;
            this.lblOzetRozet.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblOzetRozet.ForeColor = Color.White;
            this.lblOzetRozet.Location = new Point(552, 23);
            this.lblOzetRozet.Name = "lblOzetRozet";
            this.lblOzetRozet.Size = new Size(248, 36);
            this.lblOzetRozet.TabIndex = 2;
            this.lblOzetRozet.Text = "Rozet: 0/8 • Kelime: 0";
            this.lblOzetRozet.TextAlign = ContentAlignment.MiddleCenter;

            // 
            // btnYenile
            // 
            this.btnYenile.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnYenile.Cursor = Cursors.Hand;
            this.btnYenile.FlatAppearance.BorderSize = 0;
            this.btnYenile.FlatStyle = FlatStyle.Flat;
            this.btnYenile.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnYenile.ForeColor = Color.White;
            this.btnYenile.Location = new Point(812, 24);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new Size(102, 34);
            this.btnYenile.TabIndex = 3;
            this.btnYenile.TabStop = false;
            this.btnYenile.Text = "Yenile";
            this.btnYenile.UseVisualStyleBackColor = false;

            // 
            // btnKapat
            // 
            this.btnKapat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnKapat.Cursor = Cursors.Hand;
            this.btnKapat.FlatAppearance.BorderSize = 0;
            this.btnKapat.FlatStyle = FlatStyle.Flat;
            this.btnKapat.Font = new Font("Segoe UI", 9.1F, FontStyle.Bold);
            this.btnKapat.ForeColor = Color.FromArgb(91, 10, 145);
            this.btnKapat.Location = new Point(922, 24);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new Size(98, 34);
            this.btnKapat.TabIndex = 4;
            this.btnKapat.TabStop = false;
            this.btnKapat.Text = "← Menü";
            this.btnKapat.UseVisualStyleBackColor = false;

            // 
            // pnlGovde
            // 
            this.pnlGovde.BackColor = Color.FromArgb(255, 214, 235);
            this.pnlGovde.Controls.Add(this.pnlSekmeler);
            this.pnlGovde.Controls.Add(this.pnlKursu);
            this.pnlGovde.Controls.Add(this.pnlRozetler);
            this.pnlGovde.Controls.Add(this.pnlSozluk);
            this.pnlGovde.Controls.Add(this.pnlKurallar);
            this.pnlGovde.Dock = DockStyle.Fill;
            this.pnlGovde.Location = new Point(0, 82);
            this.pnlGovde.Name = "pnlGovde";
            this.pnlGovde.Size = new Size(1040, 638);
            this.pnlGovde.TabIndex = 1;

            // 
            // pnlSekmeler
            // 
            this.pnlSekmeler.BackColor = Color.White;
            this.pnlSekmeler.Controls.Add(this.btnTabKursu);
            this.pnlSekmeler.Controls.Add(this.btnTabRozet);
            this.pnlSekmeler.Controls.Add(this.btnTabSozluk);
            this.pnlSekmeler.Controls.Add(this.btnTabKurallar);
            this.pnlSekmeler.Location = new Point(20, 14);
            this.pnlSekmeler.Name = "pnlSekmeler";
            this.pnlSekmeler.Size = new Size(1000, 54);
            this.pnlSekmeler.TabIndex = 0;

            // 
            // btnTabKursu
            // 
            this.btnTabKursu.Cursor = Cursors.Hand;
            this.btnTabKursu.FlatAppearance.BorderSize = 0;
            this.btnTabKursu.FlatStyle = FlatStyle.Flat;
            this.btnTabKursu.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnTabKursu.Location = new Point(12, 8);
            this.btnTabKursu.Name = "btnTabKursu";
            this.btnTabKursu.Size = new Size(236, 38);
            this.btnTabKursu.TabIndex = 0;
            this.btnTabKursu.TabStop = false;
            this.btnTabKursu.Text = "Şampiyonlar Kürsüsü";
            this.btnTabKursu.UseVisualStyleBackColor = false;

            // 
            // btnTabRozet
            // 
            this.btnTabRozet.Cursor = Cursors.Hand;
            this.btnTabRozet.FlatAppearance.BorderSize = 0;
            this.btnTabRozet.FlatStyle = FlatStyle.Flat;
            this.btnTabRozet.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnTabRozet.Location = new Point(258, 8);
            this.btnTabRozet.Name = "btnTabRozet";
            this.btnTabRozet.Size = new Size(236, 38);
            this.btnTabRozet.TabIndex = 1;
            this.btnTabRozet.TabStop = false;
            this.btnTabRozet.Text = "Başarım Rozetleri";
            this.btnTabRozet.UseVisualStyleBackColor = false;

            // 
            // btnTabSozluk
            // 
            this.btnTabSozluk.Cursor = Cursors.Hand;
            this.btnTabSozluk.FlatAppearance.BorderSize = 0;
            this.btnTabSozluk.FlatStyle = FlatStyle.Flat;
            this.btnTabSozluk.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnTabSozluk.Location = new Point(504, 8);
            this.btnTabSozluk.Name = "btnTabSozluk";
            this.btnTabSozluk.Size = new Size(236, 38);
            this.btnTabSozluk.TabIndex = 2;
            this.btnTabSozluk.TabStop = false;
            this.btnTabSozluk.Text = "Kelime Sözlüğü";
            this.btnTabSozluk.UseVisualStyleBackColor = false;

            // 
            // btnTabKurallar
            // 
            this.btnTabKurallar.Cursor = Cursors.Hand;
            this.btnTabKurallar.FlatAppearance.BorderSize = 0;
            this.btnTabKurallar.FlatStyle = FlatStyle.Flat;
            this.btnTabKurallar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnTabKurallar.Location = new Point(750, 8);
            this.btnTabKurallar.Name = "btnTabKurallar";
            this.btnTabKurallar.Size = new Size(236, 38);
            this.btnTabKurallar.TabIndex = 3;
            this.btnTabKurallar.TabStop = false;
            this.btnTabKurallar.Text = "Kurallar & Rehber";
            this.btnTabKurallar.UseVisualStyleBackColor = false;

            // 
            // pnlKursu (Sekme 1)
            // 
            this.pnlKursu.BackColor = Color.White;
            this.pnlKursu.Controls.Add(this.cmbKursuSeviye);
            this.pnlKursu.Controls.Add(this.lblKursuBilgi);
            this.pnlKursu.Controls.Add(this.pnlPodyum);
            this.pnlKursu.Controls.Add(this.dgvKursu);
            this.pnlKursu.Location = new Point(20, 78);
            this.pnlKursu.Name = "pnlKursu";
            this.pnlKursu.Size = new Size(1000, 546);
            this.pnlKursu.TabIndex = 1;

            // 
            // cmbKursuSeviye
            // 
            this.cmbKursuSeviye.BackColor = Color.FromArgb(255, 245, 252);
            this.cmbKursuSeviye.Cursor = Cursors.Hand;
            this.cmbKursuSeviye.DrawMode = DrawMode.OwnerDrawFixed;
            this.cmbKursuSeviye.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbKursuSeviye.FlatStyle = FlatStyle.Flat;
            this.cmbKursuSeviye.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold);
            this.cmbKursuSeviye.ForeColor = Color.FromArgb(59, 7, 100);
            this.cmbKursuSeviye.ItemHeight = 22;
            this.cmbKursuSeviye.Location = new Point(122, 16);
            this.cmbKursuSeviye.Name = "cmbKursuSeviye";
            this.cmbKursuSeviye.Size = new Size(236, 28);
            this.cmbKursuSeviye.TabIndex = 0;

            // 
            // lblKursuBilgi
            // 
            this.lblKursuBilgi.AutoSize = false;
            this.lblKursuBilgi.BackColor = Color.White;
            this.lblKursuBilgi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblKursuBilgi.ForeColor = Color.FromArgb(147, 51, 234);
            this.lblKursuBilgi.Location = new Point(380, 18);
            this.lblKursuBilgi.Name = "lblKursuBilgi";
            this.lblKursuBilgi.Size = new Size(604, 24);
            this.lblKursuBilgi.TabIndex = 1;
            this.lblKursuBilgi.Text = "En iyi skorlar hesaplanıyor...";
            this.lblKursuBilgi.TextAlign = ContentAlignment.MiddleRight;

            // 
            // pnlPodyum
            // 
            this.pnlPodyum.BackColor = Color.FromArgb(255, 246, 253);
            this.pnlPodyum.Location = new Point(16, 56);
            this.pnlPodyum.Name = "pnlPodyum";
            this.pnlPodyum.Size = new Size(968, 192);
            this.pnlPodyum.TabIndex = 2;

            // 
            // dgvKursu
            // 
            this.dgvKursu.AllowUserToAddRows = false;
            this.dgvKursu.AllowUserToDeleteRows = false;
            this.dgvKursu.AllowUserToResizeRows = false;
            this.dgvKursu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKursu.BackgroundColor = Color.White;
            this.dgvKursu.BorderStyle = BorderStyle.None;
            this.dgvKursu.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvKursu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvKursu.EnableHeadersVisualStyles = false;
            this.dgvKursu.Location = new Point(16, 260);
            this.dgvKursu.MultiSelect = false;
            this.dgvKursu.Name = "dgvKursu";
            this.dgvKursu.ReadOnly = true;
            this.dgvKursu.RowHeadersVisible = false;
            this.dgvKursu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvKursu.Size = new Size(968, 270);
            this.dgvKursu.TabIndex = 3;

            // 
            // pnlRozetler (Sekme 2)
            // 
            this.pnlRozetler.BackColor = Color.White;
            this.pnlRozetler.Controls.Add(this.pnlRozetUst);
            this.pnlRozetler.Controls.Add(this.pnlRozetIzgara);
            this.pnlRozetler.Location = new Point(20, 78);
            this.pnlRozetler.Name = "pnlRozetler";
            this.pnlRozetler.Size = new Size(1000, 546);
            this.pnlRozetler.TabIndex = 2;
            this.pnlRozetler.Visible = false;

            // 
            // pnlRozetUst
            // 
            this.pnlRozetUst.BackColor = Color.White;
            this.pnlRozetUst.Location = new Point(16, 14);
            this.pnlRozetUst.Name = "pnlRozetUst";
            this.pnlRozetUst.Size = new Size(968, 78);
            this.pnlRozetUst.TabIndex = 0;

            // 
            // pnlRozetIzgara
            // 
            this.pnlRozetIzgara.BackColor = Color.White;
            this.pnlRozetIzgara.Location = new Point(16, 104);
            this.pnlRozetIzgara.Name = "pnlRozetIzgara";
            this.pnlRozetIzgara.Size = new Size(968, 426);
            this.pnlRozetIzgara.TabIndex = 1;

            // 
            // pnlSozluk (Sekme 3)
            // 
            this.pnlSozluk.BackColor = Color.White;
            this.pnlSozluk.Controls.Add(this.txtAra);
            this.pnlSozluk.Controls.Add(this.lblKelimeSayisi);
            this.pnlSozluk.Controls.Add(this.btnSozlukDisaAktar);
            this.pnlSozluk.Controls.Add(this.btnKelimeSil);
            this.pnlSozluk.Controls.Add(this.txtKorece);
            this.pnlSozluk.Controls.Add(this.txtTurkce);
            this.pnlSozluk.Controls.Add(this.txtOkunus);
            this.pnlSozluk.Controls.Add(this.txtKategori);
            this.pnlSozluk.Controls.Add(this.btnKelimeEkle);
            this.pnlSozluk.Controls.Add(this.dgvSozluk);
            this.pnlSozluk.Location = new Point(20, 78);
            this.pnlSozluk.Name = "pnlSozluk";
            this.pnlSozluk.Size = new Size(1000, 546);
            this.pnlSozluk.TabIndex = 3;
            this.pnlSozluk.Visible = false;

            // 
            // txtAra
            // 
            this.txtAra.BackColor = Color.FromArgb(255, 247, 253);
            this.txtAra.BorderStyle = BorderStyle.None;
            this.txtAra.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.txtAra.ForeColor = Color.FromArgb(59, 7, 100);
            this.txtAra.Location = new Point(24, 34);
            this.txtAra.Name = "txtAra";
            this.txtAra.Size = new Size(276, 18);
            this.txtAra.TabIndex = 0;

            // 
            // lblKelimeSayisi
            // 
            this.lblKelimeSayisi.AutoSize = false;
            this.lblKelimeSayisi.BackColor = Color.Transparent;
            this.lblKelimeSayisi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblKelimeSayisi.ForeColor = Color.FromArgb(147, 51, 234);
            this.lblKelimeSayisi.Location = new Point(320, 28);
            this.lblKelimeSayisi.Name = "lblKelimeSayisi";
            this.lblKelimeSayisi.Size = new Size(320, 28);
            this.lblKelimeSayisi.TabIndex = 1;
            this.lblKelimeSayisi.Text = "Toplam: 0 kelime";
            this.lblKelimeSayisi.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // btnSozlukDisaAktar
            // 
            this.btnSozlukDisaAktar.Cursor = Cursors.Hand;
            this.btnSozlukDisaAktar.FlatAppearance.BorderSize = 0;
            this.btnSozlukDisaAktar.FlatStyle = FlatStyle.Flat;
            this.btnSozlukDisaAktar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnSozlukDisaAktar.ForeColor = Color.FromArgb(91, 10, 145);
            this.btnSozlukDisaAktar.Location = new Point(668, 25);
            this.btnSozlukDisaAktar.Name = "btnSozlukDisaAktar";
            this.btnSozlukDisaAktar.Size = new Size(168, 34);
            this.btnSozlukDisaAktar.TabIndex = 2;
            this.btnSozlukDisaAktar.TabStop = false;
            this.btnSozlukDisaAktar.Text = "TXT Dışa Aktar";
            this.btnSozlukDisaAktar.UseVisualStyleBackColor = false;

            // 
            // btnKelimeSil
            // 
            this.btnKelimeSil.Cursor = Cursors.Hand;
            this.btnKelimeSil.FlatAppearance.BorderSize = 0;
            this.btnKelimeSil.FlatStyle = FlatStyle.Flat;
            this.btnKelimeSil.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnKelimeSil.ForeColor = Color.FromArgb(190, 24, 93);
            this.btnKelimeSil.Location = new Point(846, 25);
            this.btnKelimeSil.Name = "btnKelimeSil";
            this.btnKelimeSil.Size = new Size(138, 34);
            this.btnKelimeSil.TabIndex = 3;
            this.btnKelimeSil.TabStop = false;
            this.btnKelimeSil.Text = "Seçiliyi Sil";
            this.btnKelimeSil.UseVisualStyleBackColor = false;

            // 
            // txtKorece
            // 
            this.txtKorece.BackColor = Color.FromArgb(255, 247, 253);
            this.txtKorece.BorderStyle = BorderStyle.None;
            this.txtKorece.Font = new Font("Malgun Gothic", 10F, FontStyle.Bold);
            this.txtKorece.ForeColor = Color.FromArgb(59, 7, 100);
            this.txtKorece.Location = new Point(24, 106);
            this.txtKorece.Name = "txtKorece";
            this.txtKorece.Size = new Size(198, 18);
            this.txtKorece.TabIndex = 4;

            // 
            // txtTurkce
            // 
            this.txtTurkce.BackColor = Color.FromArgb(255, 247, 253);
            this.txtTurkce.BorderStyle = BorderStyle.None;
            this.txtTurkce.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.txtTurkce.ForeColor = Color.FromArgb(59, 7, 100);
            this.txtTurkce.Location = new Point(242, 106);
            this.txtTurkce.Name = "txtTurkce";
            this.txtTurkce.Size = new Size(218, 18);
            this.txtTurkce.TabIndex = 5;

            // 
            // txtOkunus
            // 
            this.txtOkunus.BackColor = Color.FromArgb(255, 247, 253);
            this.txtOkunus.BorderStyle = BorderStyle.None;
            this.txtOkunus.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.txtOkunus.ForeColor = Color.FromArgb(59, 7, 100);
            this.txtOkunus.Location = new Point(480, 106);
            this.txtOkunus.Name = "txtOkunus";
            this.txtOkunus.Size = new Size(172, 18);
            this.txtOkunus.TabIndex = 6;

            // 
            // txtKategori
            // 
            this.txtKategori.BackColor = Color.FromArgb(255, 247, 253);
            this.txtKategori.BorderStyle = BorderStyle.None;
            this.txtKategori.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.txtKategori.ForeColor = Color.FromArgb(59, 7, 100);
            this.txtKategori.Location = new Point(672, 106);
            this.txtKategori.Name = "txtKategori";
            this.txtKategori.Size = new Size(148, 18);
            this.txtKategori.TabIndex = 7;

            // 
            // btnKelimeEkle
            // 
            this.btnKelimeEkle.Cursor = Cursors.Hand;
            this.btnKelimeEkle.FlatAppearance.BorderSize = 0;
            this.btnKelimeEkle.FlatStyle = FlatStyle.Flat;
            this.btnKelimeEkle.Font = new Font("Segoe UI", 9.3F, FontStyle.Bold);
            this.btnKelimeEkle.ForeColor = Color.White;
            this.btnKelimeEkle.Location = new Point(840, 96);
            this.btnKelimeEkle.Name = "btnKelimeEkle";
            this.btnKelimeEkle.Size = new Size(144, 36);
            this.btnKelimeEkle.TabIndex = 8;
            this.btnKelimeEkle.TabStop = false;
            this.btnKelimeEkle.Text = "+ Kelime Ekle";
            this.btnKelimeEkle.UseVisualStyleBackColor = false;

            // 
            // dgvSozluk
            // 
            this.dgvSozluk.AllowUserToAddRows = false;
            this.dgvSozluk.AllowUserToDeleteRows = false;
            this.dgvSozluk.AllowUserToResizeRows = false;
            this.dgvSozluk.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSozluk.BackgroundColor = Color.White;
            this.dgvSozluk.BorderStyle = BorderStyle.None;
            this.dgvSozluk.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvSozluk.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvSozluk.EnableHeadersVisualStyles = false;
            this.dgvSozluk.Location = new Point(16, 152);
            this.dgvSozluk.MultiSelect = false;
            this.dgvSozluk.Name = "dgvSozluk";
            this.dgvSozluk.ReadOnly = true;
            this.dgvSozluk.RowHeadersVisible = false;
            this.dgvSozluk.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvSozluk.Size = new Size(968, 378);
            this.dgvSozluk.TabIndex = 9;

            // 
            // pnlKurallar (Sekme 4)
            // 
            this.pnlKurallar.BackColor = Color.White;
            this.pnlKurallar.Controls.Add(this.pnlKurallarIcerik);
            this.pnlKurallar.Location = new Point(20, 78);
            this.pnlKurallar.Name = "pnlKurallar";
            this.pnlKurallar.Size = new Size(1000, 546);
            this.pnlKurallar.TabIndex = 4;
            this.pnlKurallar.Visible = false;

            // 
            // pnlKurallarIcerik
            // 
            this.pnlKurallarIcerik.BackColor = Color.White;
            this.pnlKurallarIcerik.Location = new Point(16, 16);
            this.pnlKurallarIcerik.Name = "pnlKurallarIcerik";
            this.pnlKurallarIcerik.Size = new Size(968, 514);
            this.pnlKurallarIcerik.TabIndex = 0;

            // 
            // Form5
            // 
            this.AutoScaleMode = AutoScaleMode.None;
            this.BackColor = Color.FromArgb(255, 214, 235);
            this.ClientSize = new Size(1040, 720);
            this.Controls.Add(this.pnlGovde);
            this.Controls.Add(this.pnlUst);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form5";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Korece Hafıza Oyunu - Kürsü, Rozetler & Sözlük";

            this.pnlUst.ResumeLayout(false);
            this.pnlGovde.ResumeLayout(false);
            this.pnlSekmeler.ResumeLayout(false);
            this.pnlKursu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvKursu)).EndInit();
            this.pnlRozetler.ResumeLayout(false);
            this.pnlSozluk.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSozluk)).EndInit();
            this.pnlKurallar.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion
    }
}