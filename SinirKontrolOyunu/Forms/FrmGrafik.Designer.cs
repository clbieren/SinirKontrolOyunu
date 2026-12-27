using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace SinirKontrolOyunu.Forms
{
    partial class FrmGrafik
    {
        private System.ComponentModel.IContainer components = null;
        private Chart chartOran;
        private ChartArea areaOran;
        private Legend legendOran;
        private Series seriesOran;
        private Chart chartGelisim;
        private ChartArea areaGelisim;
        private Legend legendGelisim;
        private Series seriesGelisim;
        private Button btnRaporKaydet;
        private Button btnAnaMenu;
        private SaveFileDialog saveRapor;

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
            this.components = new System.ComponentModel.Container();
            this.chartOran = new Chart();
            this.areaOran = new ChartArea();
            this.legendOran = new Legend();
            this.seriesOran = new Series();
            this.chartGelisim = new Chart();
            this.areaGelisim = new ChartArea();
            this.legendGelisim = new Legend();
            this.seriesGelisim = new Series();
            this.btnRaporKaydet = new Button();
            this.btnAnaMenu = new Button();
            this.saveRapor = new SaveFileDialog();
            ((System.ComponentModel.ISupportInitialize)(this.chartOran)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartGelisim)).BeginInit();
            this.SuspendLayout();
            // 
            // chartOran
            // 
            this.chartOran.BackColor = Color.White;
            this.chartOran.BorderlineColor = Color.LightGray;
            this.chartOran.BorderlineDashStyle = ChartDashStyle.Solid;
            this.chartOran.ChartAreas.Add(this.areaOran);
            this.chartOran.Legends.Add(this.legendOran);
            this.chartOran.Location = new Point(15, 18);
            this.chartOran.Name = "chartOran";
            this.chartOran.Series.Add(this.seriesOran);
            this.chartOran.Size = new Size(420, 405);
            this.chartOran.TabIndex = 0;
            this.chartOran.Text = "Karar Oranları";
            this.chartOran.Titles.Add("Doğru / Yanlış Karar Oranları");
            // 
            // areaOran
            // 
            this.areaOran.Name = "areaOran";
            // 
            // legendOran
            // 
            this.legendOran.Docking = Docking.Bottom;
            this.legendOran.Name = "legendOran";
            // 
            // seriesOran
            // 
            this.seriesOran.ChartArea = "areaOran";
            this.seriesOran.ChartType = SeriesChartType.Pie;
            this.seriesOran.IsValueShownAsLabel = true;
            this.seriesOran.Label = "#PERCENT{P0}";
            this.seriesOran.Legend = "legendOran";
            this.seriesOran.LegendText = "#VALX";
            this.seriesOran.Name = "Kararlar";
            this.seriesOran.ToolTip = "#VALX: #VALY (#PERCENT{P1})";
            // 
            // chartGelisim
            // 
            this.chartGelisim.BackColor = Color.White;
            this.chartGelisim.BorderlineColor = Color.LightGray;
            this.chartGelisim.BorderlineDashStyle = ChartDashStyle.Solid;
            this.chartGelisim.ChartAreas.Add(this.areaGelisim);
            this.chartGelisim.Legends.Add(this.legendGelisim);
            this.chartGelisim.Location = new Point(450, 18);
            this.chartGelisim.Name = "chartGelisim";
            this.chartGelisim.Series.Add(this.seriesGelisim);
            this.chartGelisim.Size = new Size(420, 405);
            this.chartGelisim.TabIndex = 1;
            this.chartGelisim.Text = "Puan Gelişimi";
            this.chartGelisim.Titles.Add("Son Oyunlardaki Puan Gelişimi");
            // 
            // areaGelisim
            // 
            this.areaGelisim.AxisX.Interval = 1D;
            this.areaGelisim.AxisX.LabelStyle.Angle = -25;
            this.areaGelisim.AxisX.MajorGrid.Enabled = false;
            this.areaGelisim.AxisY.Minimum = 0D;
            this.areaGelisim.AxisY.Title = "Puan";
            this.areaGelisim.Name = "areaGelisim";
            // 
            // legendGelisim
            // 
            this.legendGelisim.Enabled = false;
            this.legendGelisim.Name = "legendGelisim";
            // 
            // seriesGelisim
            // 
            this.seriesGelisim.ChartArea = "areaGelisim";
            this.seriesGelisim.ChartType = SeriesChartType.Column;
            this.seriesGelisim.IsValueShownAsLabel = true;
            this.seriesGelisim.Legend = "legendGelisim";
            this.seriesGelisim.Name = "Puan";
            this.seriesGelisim.XValueType = ChartValueType.String;
            this.seriesGelisim.YValueType = ChartValueType.Int32;
            // 
            // btnRaporKaydet
            // 
            this.btnRaporKaydet.Location = new Point(220, 447);
            this.btnRaporKaydet.Name = "btnRaporKaydet";
            this.btnRaporKaydet.Size = new Size(260, 38);
            this.btnRaporKaydet.TabIndex = 2;
            this.btnRaporKaydet.Text = "Gümrük Raporunu Kaydet (.txt)";
            this.btnRaporKaydet.UseVisualStyleBackColor = true;
            this.btnRaporKaydet.Click += new System.EventHandler(this.btnRaporKaydet_Click);
            // 
            // btnAnaMenu
            // 
            this.btnAnaMenu.Location = new Point(500, 447);
            this.btnAnaMenu.Name = "btnAnaMenu";
            this.btnAnaMenu.Size = new Size(160, 38);
            this.btnAnaMenu.TabIndex = 3;
            this.btnAnaMenu.Text = "Ana Menüye Dön";
            this.btnAnaMenu.UseVisualStyleBackColor = true;
            this.btnAnaMenu.Click += new System.EventHandler(this.btnAnaMenu_Click);
            // 
            // saveRapor
            // 
            this.saveRapor.AddExtension = true;
            this.saveRapor.DefaultExt = "txt";
            this.saveRapor.Filter = "Metin Dosyası (*.txt)|*.txt";
            this.saveRapor.Title = "Gümrük Raporunu Kaydet";
            // 
            // FrmGrafik
            // 
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(884, 511);
            this.Controls.Add(this.btnAnaMenu);
            this.Controls.Add(this.btnRaporKaydet);
            this.Controls.Add(this.chartGelisim);
            this.Controls.Add(this.chartOran);
            this.Name = "FrmGrafik";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Sınır Kontrol - İstatistikler ve Grafikler";
            ((System.ComponentModel.ISupportInitialize)(this.chartOran)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartGelisim)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
