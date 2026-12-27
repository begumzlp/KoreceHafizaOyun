using System.Drawing;
using System.Windows.Forms;

namespace KoreceHafizaOyunu
{
    partial class Form2
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlUst;
        private Label lblBaslik;
        private Label lblHosgeldin;
        private Label lblBakiye;
        private Button btnCikis;

        private Panel pnlGovde;

        // Sol Sütun: Seviye Seçim ve Başlatma Kartı
        private Panel pnlOyunKarti;
        private ComboBox cmbSeviye;
        private Button btnBasla;

        // Sağ Sütun: Özet & Hızlı Menü
        private Panel pnlOzet;
        private Panel pnlMenu;
        private Button btnMagaza;
        private Button btnIstatistik;
        private Button btnSkorlar;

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
            this.lblHosgeldin = new Label();
            this.lblBakiye = new Label();
            this.btnCikis = new Button();

            this.pnlGovde = new Panel();

            this.pnlOyunKarti = new Panel();
            this.cmbSeviye = new ComboBox();
            this.btnBasla = new Button();

            this.pnlOzet = new Panel();
            this.pnlMenu = new Panel();
            this.btnMagaza = new Button();
            this.btnIstatistik = new Button();
            this.btnSkorlar = new Button();

            this.pnlUst.SuspendLayout();
            this.pnlGovde.SuspendLayout();
            this.pnlOyunKarti.SuspendLayout();
            this.pnlMenu.SuspendLayout();
            this.SuspendLayout();

            // 
            // pnlUst
            // 
            this.pnlUst.BackColor = Color.FromArgb(147, 51, 234);
            this.pnlUst.Controls.Add(this.lblBaslik);
            this.pnlUst.Controls.Add(this.lblHosgeldin);
            this.pnlUst.Controls.Add(this.lblBakiye);
            this.pnlUst.Controls.Add(this.btnCikis);
            this.pnlUst.Dock = DockStyle.Top;
            this.pnlUst.Location = new Point(0, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new Size(980, 82);
            this.pnlUst.TabIndex = 0;

            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = false;
            this.lblBaslik.BackColor = Color.Transparent;
            this.lblBaslik.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblBaslik.ForeColor = Color.White;
            this.lblBaslik.Location = new Point(24, 13);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new Size(540, 32);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Korece Hafıza Oyunu";
            this.lblBaslik.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // lblHosgeldin
            // 
            this.lblHosgeldin.AutoSize = false;
            this.lblHosgeldin.BackColor = Color.Transparent;
            this.lblHosgeldin.Font = new Font("Segoe UI", 9.6F, FontStyle.Regular);
            this.lblHosgeldin.ForeColor = Color.FromArgb(255, 224, 244);
            this.lblHosgeldin.Location = new Point(26, 46);
            this.lblHosgeldin.Name = "lblHosgeldin";
            this.lblHosgeldin.Size = new Size(540, 22);
            this.lblHosgeldin.TabIndex = 1;
            this.lblHosgeldin.Text = "Hoş geldin!";
            this.lblHosgeldin.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // lblBakiye
            // 
            this.lblBakiye.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblBakiye.AutoSize = false;
            this.lblBakiye.BackColor = Color.Transparent;
            this.lblBakiye.Cursor = Cursors.Hand;
            this.lblBakiye.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblBakiye.ForeColor = Color.White;
            this.lblBakiye.Location = new Point(644, 24);
            this.lblBakiye.Name = "lblBakiye";
            this.lblBakiye.Size = new Size(196, 34);
            this.lblBakiye.TabIndex = 2;
            this.lblBakiye.Text = "Bakiye: 0 Puan";
            this.lblBakiye.TextAlign = ContentAlignment.MiddleCenter;

            // 
            // btnCikis
            // 
            this.btnCikis.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnCikis.Cursor = Cursors.Hand;
            this.btnCikis.FlatAppearance.BorderSize = 0;
            this.btnCikis.FlatStyle = FlatStyle.Flat;
            this.btnCikis.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold);
            this.btnCikis.ForeColor = Color.FromArgb(91, 10, 145);
            this.btnCikis.Location = new Point(854, 24);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new Size(104, 34);
            this.btnCikis.TabIndex = 3;
            this.btnCikis.Text = "Çıkış Yap";
            this.btnCikis.UseVisualStyleBackColor = false;

            // 
            // pnlGovde
            // 
            this.pnlGovde.BackColor = Color.FromArgb(255, 214, 235);
            this.pnlGovde.Controls.Add(this.pnlOyunKarti);
            this.pnlGovde.Controls.Add(this.pnlOzet);
            this.pnlGovde.Controls.Add(this.pnlMenu);
            this.pnlGovde.Dock = DockStyle.Fill;
            this.pnlGovde.Location = new Point(0, 82);
            this.pnlGovde.Name = "pnlGovde";
            this.pnlGovde.Size = new Size(980, 568);
            this.pnlGovde.TabIndex = 1;

            // 
            // pnlOyunKarti
            // 
            this.pnlOyunKarti.BackColor = Color.White;
            this.pnlOyunKarti.Controls.Add(this.cmbSeviye);
            this.pnlOyunKarti.Controls.Add(this.btnBasla);
            this.pnlOyunKarti.Location = new Point(22, 18);
            this.pnlOyunKarti.Name = "pnlOyunKarti";
            this.pnlOyunKarti.Size = new Size(496, 532);
            this.pnlOyunKarti.TabIndex = 0;

            // 
            // cmbSeviye
            // 
            this.cmbSeviye.BackColor = Color.FromArgb(255, 245, 252);
            this.cmbSeviye.Cursor = Cursors.Hand;
            this.cmbSeviye.DrawMode = DrawMode.OwnerDrawFixed;
            this.cmbSeviye.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbSeviye.FlatStyle = FlatStyle.Flat;
            this.cmbSeviye.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            this.cmbSeviye.ForeColor = Color.FromArgb(59, 7, 100);
            this.cmbSeviye.ItemHeight = 32;
            this.cmbSeviye.Location = new Point(28, 142);
            this.cmbSeviye.Name = "cmbSeviye";
            this.cmbSeviye.Size = new Size(440, 38);
            this.cmbSeviye.TabIndex = 0;

            // 
            // btnBasla
            // 
            this.btnBasla.Cursor = Cursors.Hand;
            this.btnBasla.FlatAppearance.BorderSize = 0;
            this.btnBasla.FlatStyle = FlatStyle.Flat;
            this.btnBasla.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnBasla.ForeColor = Color.White;
            this.btnBasla.Location = new Point(28, 462);
            this.btnBasla.Name = "btnBasla";
            this.btnBasla.Size = new Size(440, 50);
            this.btnBasla.TabIndex = 1;
            this.btnBasla.Text = "Oyuna Başla";
            this.btnBasla.UseVisualStyleBackColor = false;

            // 
            // pnlOzet
            // 
            this.pnlOzet.BackColor = Color.Transparent;
            this.pnlOzet.Location = new Point(536, 18);
            this.pnlOzet.Name = "pnlOzet";
            this.pnlOzet.Size = new Size(422, 154);
            this.pnlOzet.TabIndex = 1;

            // 
            // pnlMenu
            // 
            this.pnlMenu.BackColor = Color.White;
            this.pnlMenu.Controls.Add(this.btnMagaza);
            this.pnlMenu.Controls.Add(this.btnIstatistik);
            this.pnlMenu.Controls.Add(this.btnSkorlar);
            this.pnlMenu.Location = new Point(536, 188);
            this.pnlMenu.Name = "pnlMenu";
            this.pnlMenu.Size = new Size(422, 362);
            this.pnlMenu.TabIndex = 2;

            // 
            // btnMagaza
            // 
            this.btnMagaza.Cursor = Cursors.Hand;
            this.btnMagaza.FlatAppearance.BorderSize = 0;
            this.btnMagaza.FlatStyle = FlatStyle.Flat;
            this.btnMagaza.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnMagaza.ForeColor = Color.White;
            this.btnMagaza.Location = new Point(20, 50);
            this.btnMagaza.Name = "btnMagaza";
            this.btnMagaza.Size = new Size(382, 86);
            this.btnMagaza.TabIndex = 0;
            this.btnMagaza.Text = "Simli Mağaza & Koleksiyon";
            this.btnMagaza.UseVisualStyleBackColor = false;

            // 
            // btnIstatistik
            // 
            this.btnIstatistik.Cursor = Cursors.Hand;
            this.btnIstatistik.FlatAppearance.BorderSize = 0;
            this.btnIstatistik.FlatStyle = FlatStyle.Flat;
            this.btnIstatistik.Font = new Font("Segoe UI", 10.6F, FontStyle.Bold);
            this.btnIstatistik.ForeColor = Color.FromArgb(59, 7, 100);
            this.btnIstatistik.Location = new Point(20, 148);
            this.btnIstatistik.Name = "btnIstatistik";
            this.btnIstatistik.Size = new Size(382, 76);
            this.btnIstatistik.TabIndex = 1;
            this.btnIstatistik.Text = "İstatistikler & Grafikler";
            this.btnIstatistik.UseVisualStyleBackColor = false;

            // 
            // btnSkorlar
            // 
            this.btnSkorlar.Cursor = Cursors.Hand;
            this.btnSkorlar.FlatAppearance.BorderSize = 0;
            this.btnSkorlar.FlatStyle = FlatStyle.Flat;
            this.btnSkorlar.Font = new Font("Segoe UI", 10.6F, FontStyle.Bold);
            this.btnSkorlar.ForeColor = Color.FromArgb(59, 7, 100);
            this.btnSkorlar.Location = new Point(20, 236);
            this.btnSkorlar.Name = "btnSkorlar";
            this.btnSkorlar.Size = new Size(382, 76);
            this.btnSkorlar.TabIndex = 2;
            this.btnSkorlar.Text = "Kürsü, Rozetler & Sözlük";
            this.btnSkorlar.UseVisualStyleBackColor = false;

            // 
            // Form2
            // 
            this.AcceptButton = this.btnBasla;
            this.AutoScaleMode = AutoScaleMode.None;
            this.BackColor = Color.FromArgb(255, 214, 235);
            this.ClientSize = new Size(980, 650);
            this.Controls.Add(this.pnlGovde);
            this.Controls.Add(this.pnlUst);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form2";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Korece Hafıza Oyunu - Ana Menü";

            this.pnlUst.ResumeLayout(false);
            this.pnlGovde.ResumeLayout(false);
            this.pnlOyunKarti.ResumeLayout(false);
            this.pnlMenu.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion
    }
}