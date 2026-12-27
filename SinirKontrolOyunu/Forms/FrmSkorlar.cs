using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using SinirKontrolOyunu.Database;
using SinirKontrolOyunu.Services;

namespace SinirKontrolOyunu.Forms
{
    public partial class FrmSkorlar : Form
    {
        private bool _veriYuklendi;

        public FrmSkorlar()
        {
            InitializeComponent();
            TemaUygula();
        }

        private void TemaUygula()
        {
            BackColor = SinirTemasi.MasaZemin;
            lblSeviyeFiltre.Font = new Font("Consolas", 9.5F, FontStyle.Bold);
            lblSeviyeFiltre.ForeColor = SinirTemasi.Pirinc;
            cmbSeviyeFiltre.BackColor = SinirTemasi.PasaportKagit;
            cmbSeviyeFiltre.ForeColor = SinirTemasi.MurekkepKoyu;
            btnYenile.Font = new Font("Consolas", 9.5F, FontStyle.Bold);
            UiTema.ButonStille(btnYenile, SinirTemasi.PasaportBordo, Color.FromArgb(124, 48, 48), SinirTemasi.Pirinc, SinirTemasi.BetonKoyu);

            dgvSkorlar.BorderStyle = BorderStyle.FixedSingle;
            dgvSkorlar.BackgroundColor = SinirTemasi.PasaportKagit;
            dgvSkorlar.GridColor = SinirTemasi.PasaportCizgi;
            dgvSkorlar.EnableHeadersVisualStyles = false;
            dgvSkorlar.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvSkorlar.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvSkorlar.RowHeadersVisible = false;
            dgvSkorlar.RowTemplate.Height = 32;
            dgvSkorlar.ColumnHeadersHeight = 36;
            dgvSkorlar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvSkorlar.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = SinirTemasi.BetonKoyu,
                ForeColor = SinirTemasi.Pirinc,
                Font = new Font("Consolas", 9.5F, FontStyle.Bold),
                Padding = new Padding(8, 0, 8, 0)
            };
            dgvSkorlar.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = SinirTemasi.PasaportKagit,
                ForeColor = SinirTemasi.MurekkepKoyu,
                Font = new Font("Consolas", 9.25F),
                SelectionBackColor = Color.FromArgb(204, 190, 158),
                SelectionForeColor = SinirTemasi.MurekkepKoyu,
                Padding = new Padding(8, 0, 8, 0)
            };
            dgvSkorlar.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = SinirTemasi.RehberKagit
            };
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (!_veriYuklendi)
            {
                SkorlariYenile();
            }
        }

        private void cmbSeviyeFiltre_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Visible)
            {
                SkorlariYenile();
            }
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            SkorlariYenile();
        }

        private void SkorlariYenile()
        {
            int? seviye = null;
            if (cmbSeviyeFiltre.SelectedIndex == 1)
            {
                seviye = 1;
            }
            else if (cmbSeviyeFiltre.SelectedIndex == 2)
            {
                seviye = 2;
            }

            try
            {
                DataTable tablo = DbHelper.TumSkorlariGetir(seviye);
                dgvSkorlar.DataSource = tablo;
                SutunBasliklariniAyarla();
                _veriYuklendi = true;
            }
            catch (Exception ex)
            {
                _veriYuklendi = false;
                MessageBox.Show(this, "Skorlar yüklenemedi: " + ex.Message, "Veritabanı Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SutunBasliklariniAyarla()
        {
            if (dgvSkorlar.Columns.Contains("Id"))
            {
                dgvSkorlar.Columns["Id"].Visible = false;
            }

            if (dgvSkorlar.Columns.Contains("KullaniciId"))
            {
                dgvSkorlar.Columns["KullaniciId"].Visible = false;
            }

            SutunBasligiAyarla("KullaniciAdi", "Kullanıcı Adı");
            SutunBasligiAyarla("Seviye", "Seviye");
            SutunBasligiAyarla("Puan", "Puan");
            SutunBasligiAyarla("DogruSayisi", "Doğru Sayısı");
            SutunBasligiAyarla("YanlisSayisi", "Yanlış Sayısı");
            SutunBasligiAyarla("Tarih", "Tarih");
        }

        private void SutunBasligiAyarla(string sutunAdi, string baslik)
        {
            if (dgvSkorlar.Columns.Contains(sutunAdi))
            {
                dgvSkorlar.Columns[sutunAdi].HeaderText = baslik;
            }
        }
    }
}
