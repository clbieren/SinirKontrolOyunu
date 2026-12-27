using System.Drawing;
using System.Windows.Forms;

namespace SinirKontrolOyunu.Forms
{
    partial class FrmOyunRehberi
    {
        private System.ComponentModel.IContainer components = null;
        private Panel pnlBaslik;
        private Label lblBaslik;
        private Label lblAltBaslik;
        private Panel pnlBelgeler;
        private Label lblBelgelerBaslik;
        private Label lblBelgelerMetin;
        private Panel pnlEkKontroller;
        private Label lblEkKontrollerBaslik;
        private Label lblEkKontrollerMetin;
        private Panel pnlKarar;
        private Label lblKararBaslik;
        private Label lblKararMetin;
        private Label lblSureBilgi;
        private Button btnBasla;
        private Button btnVazgec;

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
            this.pnlBaslik = new Panel();
            this.lblBaslik = new Label();
            this.lblAltBaslik = new Label();
            this.pnlBelgeler = new Panel();
            this.lblBelgelerBaslik = new Label();
            this.lblBelgelerMetin = new Label();
            this.pnlEkKontroller = new Panel();
            this.lblEkKontrollerBaslik = new Label();
            this.lblEkKontrollerMetin = new Label();
            this.pnlKarar = new Panel();
            this.lblKararBaslik = new Label();
            this.lblKararMetin = new Label();
            this.lblSureBilgi = new Label();
            this.btnBasla = new Button();
            this.btnVazgec = new Button();
            this.pnlBaslik.SuspendLayout();
            this.pnlBelgeler.SuspendLayout();
            this.pnlEkKontroller.SuspendLayout();
            this.pnlKarar.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBaslik
            // 
            this.pnlBaslik.BackColor = Color.FromArgb(36, 57, 78);
            this.pnlBaslik.Controls.Add(this.lblBaslik);
            this.pnlBaslik.Controls.Add(this.lblAltBaslik);
            this.pnlBaslik.Location = new Point(0, 0);
            this.pnlBaslik.Name = "pnlBaslik";
            this.pnlBaslik.Size = new Size(620, 82);
            this.pnlBaslik.TabIndex = 0;
            // 
            // lblBaslik
            // 
            this.lblBaslik.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point);
            this.lblBaslik.ForeColor = Color.White;
            this.lblBaslik.Location = new Point(20, 10);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new Size(580, 35);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "VARDİYA BRİFİNGİ";
            this.lblBaslik.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblAltBaslik
            // 
            this.lblAltBaslik.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            this.lblAltBaslik.ForeColor = Color.FromArgb(222, 231, 238);
            this.lblAltBaslik.Location = new Point(22, 48);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Size = new Size(578, 22);
            this.lblAltBaslik.TabIndex = 1;
            this.lblAltBaslik.Text = "Oyuna başlamadan önce kontrol sırasını gözden geçirin.";
            this.lblAltBaslik.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlBelgeler
            // 
            this.pnlBelgeler.BackColor = Color.White;
            this.pnlBelgeler.BorderStyle = BorderStyle.FixedSingle;
            this.pnlBelgeler.Controls.Add(this.lblBelgelerBaslik);
            this.pnlBelgeler.Controls.Add(this.lblBelgelerMetin);
            this.pnlBelgeler.Location = new Point(18, 96);
            this.pnlBelgeler.Name = "pnlBelgeler";
            this.pnlBelgeler.Size = new Size(584, 94);
            this.pnlBelgeler.TabIndex = 1;
            // 
            // lblBelgelerBaslik
            // 
            this.lblBelgelerBaslik.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            this.lblBelgelerBaslik.ForeColor = Color.FromArgb(36, 57, 78);
            this.lblBelgelerBaslik.Location = new Point(13, 8);
            this.lblBelgelerBaslik.Name = "lblBelgelerBaslik";
            this.lblBelgelerBaslik.Size = new Size(550, 22);
            this.lblBelgelerBaslik.TabIndex = 0;
            this.lblBelgelerBaslik.Text = "1  |  PASAPORT VE ÜLKE";
            // 
            // lblBelgelerMetin
            // 
            this.lblBelgelerMetin.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            this.lblBelgelerMetin.ForeColor = Color.FromArgb(55, 65, 75);
            this.lblBelgelerMetin.Location = new Point(14, 34);
            this.lblBelgelerMetin.Name = "lblBelgelerMetin";
            this.lblBelgelerMetin.Size = new Size(550, 50);
            this.lblBelgelerMetin.TabIndex = 1;
            this.lblBelgelerMetin.Text = "Pasaport geçerlilik tarihi bugünden önceyse veya yolcu Kolechia vatandaşıysa REDDET. Diğer pasaport alanları bilgi amaçlıdır.";
            // 
            // pnlEkKontroller
            // 
            this.pnlEkKontroller.BackColor = Color.White;
            this.pnlEkKontroller.BorderStyle = BorderStyle.FixedSingle;
            this.pnlEkKontroller.Controls.Add(this.lblEkKontrollerBaslik);
            this.pnlEkKontroller.Controls.Add(this.lblEkKontrollerMetin);
            this.pnlEkKontroller.Location = new Point(18, 198);
            this.pnlEkKontroller.Name = "pnlEkKontroller";
            this.pnlEkKontroller.Size = new Size(584, 148);
            this.pnlEkKontroller.TabIndex = 2;
            // 
            // lblEkKontrollerBaslik
            // 
            this.lblEkKontrollerBaslik.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            this.lblEkKontrollerBaslik.ForeColor = Color.FromArgb(36, 57, 78);
            this.lblEkKontrollerBaslik.Location = new Point(13, 8);
            this.lblEkKontrollerBaslik.Name = "lblEkKontrollerBaslik";
            this.lblEkKontrollerBaslik.Size = new Size(550, 22);
            this.lblEkKontrollerBaslik.TabIndex = 0;
            this.lblEkKontrollerBaslik.Text = "2  |  VİZE VE BAVUL";
            // 
            // lblEkKontrollerMetin
            // 
            this.lblEkKontrollerMetin.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            this.lblEkKontrollerMetin.ForeColor = Color.FromArgb(55, 65, 75);
            this.lblEkKontrollerMetin.Location = new Point(14, 34);
            this.lblEkKontrollerMetin.Name = "lblEkKontrollerMetin";
            this.lblEkKontrollerMetin.Size = new Size(550, 103);
            this.lblEkKontrollerMetin.TabIndex = 1;
            this.lblEkKontrollerMetin.Text = "Seviye 1'de bu kontroller aranmaz.";
            // 
            // pnlKarar
            // 
            this.pnlKarar.BackColor = Color.White;
            this.pnlKarar.BorderStyle = BorderStyle.FixedSingle;
            this.pnlKarar.Controls.Add(this.lblKararBaslik);
            this.pnlKarar.Controls.Add(this.lblKararMetin);
            this.pnlKarar.Location = new Point(18, 354);
            this.pnlKarar.Name = "pnlKarar";
            this.pnlKarar.Size = new Size(584, 80);
            this.pnlKarar.TabIndex = 3;
            // 
            // lblKararBaslik
            // 
            this.lblKararBaslik.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            this.lblKararBaslik.ForeColor = Color.FromArgb(36, 57, 78);
            this.lblKararBaslik.Location = new Point(13, 7);
            this.lblKararBaslik.Name = "lblKararBaslik";
            this.lblKararBaslik.Size = new Size(550, 22);
            this.lblKararBaslik.TabIndex = 0;
            this.lblKararBaslik.Text = "3  |  KARARINI VER";
            // 
            // lblKararMetin
            // 
            this.lblKararMetin.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            this.lblKararMetin.ForeColor = Color.FromArgb(55, 65, 75);
            this.lblKararMetin.Location = new Point(14, 32);
            this.lblKararMetin.Name = "lblKararMetin";
            this.lblKararMetin.Size = new Size(550, 40);
            this.lblKararMetin.TabIndex = 1;
            this.lblKararMetin.Text = "Doğru karar +100 puan; yanlış karar -50 puan ve 1 hata hakkı. Puan sıfırın altına düşmez.";
            // 
            // lblSureBilgi
            // 
            this.lblSureBilgi.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            this.lblSureBilgi.ForeColor = Color.FromArgb(36, 57, 78);
            this.lblSureBilgi.Location = new Point(20, 448);
            this.lblSureBilgi.Name = "lblSureBilgi";
            this.lblSureBilgi.Size = new Size(250, 30);
            this.lblSureBilgi.TabIndex = 4;
            this.lblSureBilgi.Text = "90 saniye  |  3 hata hakkı";
            this.lblSureBilgi.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnBasla
            // 
            this.btnBasla.BackColor = Color.FromArgb(30, 132, 73);
            this.btnBasla.DialogResult = DialogResult.OK;
            this.btnBasla.FlatStyle = FlatStyle.Flat;
            this.btnBasla.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            this.btnBasla.ForeColor = Color.White;
            this.btnBasla.Location = new Point(414, 447);
            this.btnBasla.Name = "btnBasla";
            this.btnBasla.Size = new Size(188, 34);
            this.btnBasla.TabIndex = 5;
            this.btnBasla.Text = "Vardiyaya Başla";
            this.btnBasla.UseVisualStyleBackColor = false;
            // 
            // btnVazgec
            // 
            this.btnVazgec.DialogResult = DialogResult.Cancel;
            this.btnVazgec.Location = new Point(310, 447);
            this.btnVazgec.Name = "btnVazgec";
            this.btnVazgec.Size = new Size(92, 34);
            this.btnVazgec.TabIndex = 6;
            this.btnVazgec.Text = "Vazgeç";
            this.btnVazgec.UseVisualStyleBackColor = true;
            // 
            // FrmOyunRehberi
            // 
            this.AcceptButton = this.btnBasla;
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(244, 246, 249);
            this.CancelButton = this.btnVazgec;
            this.ClientSize = new Size(620, 500);
            this.Controls.Add(this.btnVazgec);
            this.Controls.Add(this.btnBasla);
            this.Controls.Add(this.lblSureBilgi);
            this.Controls.Add(this.pnlKarar);
            this.Controls.Add(this.pnlEkKontroller);
            this.Controls.Add(this.pnlBelgeler);
            this.Controls.Add(this.pnlBaslik);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmOyunRehberi";
            this.ShowInTaskbar = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Vardiya Brifingi";
            this.pnlBaslik.ResumeLayout(false);
            this.pnlBelgeler.ResumeLayout(false);
            this.pnlEkKontroller.ResumeLayout(false);
            this.pnlKarar.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
