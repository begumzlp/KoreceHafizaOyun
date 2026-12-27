using System.Drawing;
using System.Windows.Forms;

namespace KoreceHafizaOyunu
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlSol;
        private Label lblBaslik;
        private Panel pnlSag;
        private Panel pnlKart;
        private TextBox txtKullaniciAdi;
        private TextBox txtSifre;
        private CheckBox chkSifreGoster;
        private Button btnGiris;
        private Button btnKayit;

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

            this.pnlSol = new Panel();
            this.lblBaslik = new Label();
            this.pnlSag = new Panel();
            this.pnlKart = new Panel();
            this.txtKullaniciAdi = new TextBox();
            this.txtSifre = new TextBox();
            this.chkSifreGoster = new CheckBox();
            this.btnGiris = new Button();
            this.btnKayit = new Button();

            this.pnlSol.SuspendLayout();
            this.pnlSag.SuspendLayout();
            this.pnlKart.SuspendLayout();
            this.SuspendLayout();

            // 
            // pnlSol
            // 
            this.pnlSol.BackColor = Color.FromArgb(147, 51, 234);
            this.pnlSol.Controls.Add(this.lblBaslik);
            this.pnlSol.Location = new Point(0, 0);
            this.pnlSol.Name = "pnlSol";
            this.pnlSol.Size = new Size(400, 560);
            this.pnlSol.TabIndex = 0;

            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = false;
            this.lblBaslik.BackColor = Color.Transparent;
            this.lblBaslik.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
            this.lblBaslik.ForeColor = Color.White;
            this.lblBaslik.Location = new Point(24, 304);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new Size(352, 42);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Korece Hafıza Oyunu";
            this.lblBaslik.TextAlign = ContentAlignment.MiddleCenter;

            // 
            // pnlSag
            // 
            this.pnlSag.BackColor = Color.FromArgb(255, 214, 235);
            this.pnlSag.Controls.Add(this.pnlKart);
            this.pnlSag.Location = new Point(400, 0);
            this.pnlSag.Name = "pnlSag";
            this.pnlSag.Size = new Size(500, 560);
            this.pnlSag.TabIndex = 1;

            // 
            // pnlKart
            // 
            this.pnlKart.BackColor = Color.White;
            this.pnlKart.Controls.Add(this.txtKullaniciAdi);
            this.pnlKart.Controls.Add(this.txtSifre);
            this.pnlKart.Controls.Add(this.chkSifreGoster);
            this.pnlKart.Controls.Add(this.btnGiris);
            this.pnlKart.Controls.Add(this.btnKayit);
            this.pnlKart.Location = new Point(42, 44);
            this.pnlKart.Name = "pnlKart";
            this.pnlKart.Size = new Size(416, 472);
            this.pnlKart.TabIndex = 0;

            // 
            // txtKullaniciAdi
            // 
            this.txtKullaniciAdi.BackColor = Color.FromArgb(255, 248, 253);
            this.txtKullaniciAdi.BorderStyle = BorderStyle.None;
            this.txtKullaniciAdi.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            this.txtKullaniciAdi.ForeColor = Color.FromArgb(59, 7, 100);
            this.txtKullaniciAdi.Location = new Point(48, 148);
            this.txtKullaniciAdi.MaxLength = 30;
            this.txtKullaniciAdi.Name = "txtKullaniciAdi";
            this.txtKullaniciAdi.Size = new Size(320, 20);
            this.txtKullaniciAdi.TabIndex = 0;

            // 
            // txtSifre
            // 
            this.txtSifre.BackColor = Color.FromArgb(255, 248, 253);
            this.txtSifre.BorderStyle = BorderStyle.None;
            this.txtSifre.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            this.txtSifre.ForeColor = Color.FromArgb(59, 7, 100);
            this.txtSifre.Location = new Point(48, 232);
            this.txtSifre.MaxLength = 50;
            this.txtSifre.Name = "txtSifre";
            this.txtSifre.PasswordChar = '*';
            this.txtSifre.Size = new Size(320, 20);
            this.txtSifre.TabIndex = 1;

            // 
            // chkSifreGoster
            // 
            this.chkSifreGoster.AutoSize = false;
            this.chkSifreGoster.BackColor = Color.White;
            this.chkSifreGoster.Cursor = Cursors.Hand;
            this.chkSifreGoster.Font = new Font("Segoe UI", 8.9F, FontStyle.Regular);
            this.chkSifreGoster.ForeColor = Color.FromArgb(74, 20, 96);
            this.chkSifreGoster.Location = new Point(36, 272);
            this.chkSifreGoster.Name = "chkSifreGoster";
            this.chkSifreGoster.Size = new Size(140, 22);
            this.chkSifreGoster.TabIndex = 2;
            this.chkSifreGoster.Text = "Şifreyi göster";
            this.chkSifreGoster.UseVisualStyleBackColor = false;

            // 
            // btnGiris
            // 
            this.btnGiris.Cursor = Cursors.Hand;
            this.btnGiris.FlatAppearance.BorderSize = 0;
            this.btnGiris.FlatStyle = FlatStyle.Flat;
            this.btnGiris.Font = new Font("Segoe UI", 10.6F, FontStyle.Bold);
            this.btnGiris.ForeColor = Color.White;
            this.btnGiris.Location = new Point(34, 308);
            this.btnGiris.Name = "btnGiris";
            this.btnGiris.Size = new Size(348, 46);
            this.btnGiris.TabIndex = 3;
            this.btnGiris.Text = "Giriş Yap";
            this.btnGiris.UseVisualStyleBackColor = false;

            // 
            // btnKayit
            // 
            this.btnKayit.Cursor = Cursors.Hand;
            this.btnKayit.FlatAppearance.BorderSize = 0;
            this.btnKayit.FlatStyle = FlatStyle.Flat;
            this.btnKayit.Font = new Font("Segoe UI", 9.8F, FontStyle.Bold);
            this.btnKayit.ForeColor = Color.FromArgb(59, 7, 100);
            this.btnKayit.Location = new Point(34, 366);
            this.btnKayit.Name = "btnKayit";
            this.btnKayit.Size = new Size(348, 42);
            this.btnKayit.TabIndex = 4;
            this.btnKayit.Text = "Yeni Hesap Oluştur";
            this.btnKayit.UseVisualStyleBackColor = false;

            // 
            // Form1
            // 
            this.AcceptButton = this.btnGiris;
            this.AutoScaleMode = AutoScaleMode.None;
            this.BackColor = Color.FromArgb(255, 214, 235);
            this.ClientSize = new Size(900, 560);
            this.Controls.Add(this.pnlSag);
            this.Controls.Add(this.pnlSol);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Korece Hafıza Oyunu - Giriş";

            this.pnlSol.ResumeLayout(false);
            this.pnlSag.ResumeLayout(false);
            this.pnlKart.ResumeLayout(false);
            this.pnlKart.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion
    }
}