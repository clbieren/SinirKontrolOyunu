using System.Drawing;
using System.Windows.Forms;

namespace SinirKontrolOyunu.Forms
{
    partial class FrmSkorlar
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblSeviyeFiltre;
        private ComboBox cmbSeviyeFiltre;
        private Button btnYenile;
        private DataGridView dgvSkorlar;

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
            this.lblSeviyeFiltre = new Label();
            this.cmbSeviyeFiltre = new ComboBox();
            this.btnYenile = new Button();
            this.dgvSkorlar = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSkorlar)).BeginInit();
            this.SuspendLayout();
            // 
            // lblSeviyeFiltre
            // 
            this.lblSeviyeFiltre.AutoSize = true;
            this.lblSeviyeFiltre.Location = new Point(18, 22);
            this.lblSeviyeFiltre.Name = "lblSeviyeFiltre";
            this.lblSeviyeFiltre.Size = new Size(78, 15);
            this.lblSeviyeFiltre.TabIndex = 0;
            this.lblSeviyeFiltre.Text = "Seviye Filtresi:";
            // 
            // cmbSeviyeFiltre
            // 
            this.cmbSeviyeFiltre.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbSeviyeFiltre.FormattingEnabled = true;
            this.cmbSeviyeFiltre.Items.AddRange(new object[] {
                "Tümü",
                "Seviye 1",
                "Seviye 2"});
            this.cmbSeviyeFiltre.Location = new Point(110, 18);
            this.cmbSeviyeFiltre.Name = "cmbSeviyeFiltre";
            this.cmbSeviyeFiltre.Size = new Size(150, 23);
            this.cmbSeviyeFiltre.TabIndex = 1;
            this.cmbSeviyeFiltre.SelectedIndex = 0;
            this.cmbSeviyeFiltre.SelectedIndexChanged += new System.EventHandler(this.cmbSeviyeFiltre_SelectedIndexChanged);
            // 
            // btnYenile
            // 
            this.btnYenile.Location = new Point(276, 17);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new Size(100, 26);
            this.btnYenile.TabIndex = 2;
            this.btnYenile.Text = "Yenile";
            this.btnYenile.UseVisualStyleBackColor = true;
            this.btnYenile.Click += new System.EventHandler(this.btnYenile_Click);
            // 
            // dgvSkorlar
            // 
            this.dgvSkorlar.AllowUserToAddRows = false;
            this.dgvSkorlar.AllowUserToDeleteRows = false;
            this.dgvSkorlar.AllowUserToOrderColumns = true;
            this.dgvSkorlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSkorlar.BackgroundColor = Color.White;
            this.dgvSkorlar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSkorlar.Location = new Point(18, 60);
            this.dgvSkorlar.MultiSelect = false;
            this.dgvSkorlar.Name = "dgvSkorlar";
            this.dgvSkorlar.ReadOnly = true;
            this.dgvSkorlar.RowHeadersVisible = false;
            this.dgvSkorlar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvSkorlar.Size = new Size(698, 350);
            this.dgvSkorlar.TabIndex = 3;
            // 
            // FrmSkorlar
            // 
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(734, 431);
            this.Controls.Add(this.dgvSkorlar);
            this.Controls.Add(this.btnYenile);
            this.Controls.Add(this.cmbSeviyeFiltre);
            this.Controls.Add(this.lblSeviyeFiltre);
            this.Name = "FrmSkorlar";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Sınır Kontrol - Skor Tablosu";
            ((System.ComponentModel.ISupportInitialize)(this.dgvSkorlar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
