using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SinirKontrolOyunu.Services
{
    public static class UiTema
    {
        public static readonly Color KoyuLacivert = Color.FromArgb(22, 34, 49);
        public static readonly Color OrtaLacivert = Color.FromArgb(30, 47, 68);
        public static readonly Color AcikLacivert = Color.FromArgb(46, 68, 94);
        public static readonly Color ArkaPlan = Color.FromArgb(238, 242, 246);
        public static readonly Color KartYuzeyi = Color.White;
        public static readonly Color KartCerceve = Color.FromArgb(203, 213, 225);
        public static readonly Color AlanArkaPlan = Color.FromArgb(248, 250, 252);
        public static readonly Color BirincilMavi = Color.FromArgb(37, 99, 141);
        public static readonly Color BirincilMaviHover = Color.FromArgb(45, 118, 166);
        public static readonly Color Seviye2Mor = Color.FromArgb(79, 70, 126);
        public static readonly Color Seviye2MorHover = Color.FromArgb(96, 86, 148);
        public static readonly Color OnayYesil = Color.FromArgb(21, 128, 61);
        public static readonly Color OnayYesilHover = Color.FromArgb(22, 163, 74);
        public static readonly Color OnayAcikZemin = Color.FromArgb(220, 252, 231);
        public static readonly Color RedKirmizi = Color.FromArgb(185, 28, 28);
        public static readonly Color RedKirmiziHover = Color.FromArgb(220, 38, 38);
        public static readonly Color RedAcikZemin = Color.FromArgb(254, 226, 226);
        public static readonly Color BekleAmber = Color.FromArgb(180, 83, 9);
        public static readonly Color BekleAcikZemin = Color.FromArgb(254, 243, 199);
        public static readonly Color YaziKoyu = Color.FromArgb(15, 23, 42);
        public static readonly Color YaziIkincil = Color.FromArgb(71, 85, 105);
        public static readonly Color YaziSoluk = Color.FromArgb(100, 116, 139);
        public static readonly Color AltinVurgu = Color.FromArgb(217, 164, 65);

        public static void KartCercevesiUygula(Control panel, Color? ustSeritRengi = null, int seritKalinligi = 4)
        {
            panel.BackColor = KartYuzeyi;
            panel.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                Rectangle rect = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);

                using (Pen cerceve = new Pen(KartCerceve, 1f))
                {
                    g.DrawRectangle(cerceve, rect);
                }

                if (ustSeritRengi.HasValue)
                {
                    using (SolidBrush firca = new SolidBrush(ustSeritRengi.Value))
                    {
                        g.FillRectangle(firca, 0, 0, panel.Width, seritKalinligi);
                    }
                }
            };
        }

        public static void ButonStille(Button buton, Color arkaPlan, Color hoverRenk, Color yaziRengi, Color? cerceve = null)
        {
            buton.FlatStyle = FlatStyle.Flat;
            buton.UseVisualStyleBackColor = false;
            buton.BackColor = arkaPlan;
            buton.ForeColor = yaziRengi;
            buton.Cursor = Cursors.Hand;
            buton.FlatAppearance.BorderSize = cerceve.HasValue ? 1 : 0;
            if (cerceve.HasValue)
            {
                buton.FlatAppearance.BorderColor = cerceve.Value;
            }
            buton.FlatAppearance.MouseOverBackColor = hoverRenk;
            buton.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(arkaPlan, 0.12f);
        }

        public static void MenuStille(MenuStrip menu)
        {
            menu.BackColor = KoyuLacivert;
            menu.ForeColor = Color.FromArgb(226, 232, 240);
            menu.Renderer = new KoyuMenuRenderer();
            menu.Padding = new Padding(8, 4, 8, 4);

            foreach (ToolStripItem item in menu.Items)
            {
                item.ForeColor = Color.FromArgb(226, 232, 240);
            }
        }

        public static void DurumCubuguStille(StatusStrip status)
        {
            status.BackColor = KoyuLacivert;
            status.ForeColor = Color.FromArgb(203, 213, 225);
            status.SizingGrip = false;
            status.Padding = new Padding(8, 2, 8, 2);

            foreach (ToolStripItem item in status.Items)
            {
                item.ForeColor = Color.FromArgb(203, 213, 225);
            }
        }

        public static void DossierMetinKutusuStille(TextBox kutu)
        {
            kutu.BackColor = AlanArkaPlan;
            kutu.ForeColor = YaziKoyu;
            kutu.BorderStyle = BorderStyle.FixedSingle;
            kutu.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
        }

        public static void CiftTamponAc(Control kontrol)
        {
            System.Reflection.PropertyInfo prop = typeof(Control).GetProperty(
                "DoubleBuffered",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            prop?.SetValue(kontrol, true, null);
        }

        public static void BaslikBannerCiz(object sender, PaintEventArgs e)
        {
            Panel pnl = sender as Panel;
            if (pnl == null || pnl.Width <= 0 || pnl.Height <= 0)
            {
                return;
            }

            Graphics g = e.Graphics;
            using (LinearGradientBrush bg = new LinearGradientBrush(
                new Rectangle(0, 0, pnl.Width, pnl.Height),
                KoyuLacivert,
                OrtaLacivert,
                LinearGradientMode.Horizontal))
            {
                g.FillRectangle(bg, 0, 0, pnl.Width, pnl.Height);
            }

            // İnce altın alt vurgu çizgisi
            using (SolidBrush alt = new SolidBrush(AltinVurgu))
            {
                g.FillRectangle(alt, 0, pnl.Height - 3, pnl.Width, 3);
            }
        }

        public static void MuhurStille(Label lblMuhur, bool? onaylandiMi)
        {
            if (!onaylandiMi.HasValue)
            {
                lblMuhur.Text = "MÜHÜR BEKLENİYOR";
                lblMuhur.ForeColor = BekleAmber;
                lblMuhur.BackColor = BekleAcikZemin;
            }
            else if (onaylandiMi.Value)
            {
                lblMuhur.Text = "✓  GİRİŞ ONAYLANDI";
                lblMuhur.ForeColor = OnayYesil;
                lblMuhur.BackColor = OnayAcikZemin;
            }
            else
            {
                lblMuhur.Text = "✕  GİRİŞ REDDEDİLDİ";
                lblMuhur.ForeColor = RedKirmizi;
                lblMuhur.BackColor = RedAcikZemin;
            }
        }

        public static void TabControlStille(TabControl tab)
        {
            tab.DrawMode = TabDrawMode.OwnerDrawFixed;
            tab.SizeMode = TabSizeMode.Fixed;
            tab.ItemSize = new Size(160, 34);
            tab.Padding = new Point(12, 4);

            tab.DrawItem += (s, e) =>
            {
                TabPage sayfa = tab.TabPages[e.Index];
                bool secili = tab.SelectedIndex == e.Index;
                Rectangle rect = e.Bounds;
                Graphics g = e.Graphics;

                using (SolidBrush bg = new SolidBrush(secili ? ModernTema.Kart : ModernTema.UstBar))
                {
                    g.FillRectangle(bg, rect);
                }

                if (secili)
                {
                    using (SolidBrush ust = new SolidBrush(ModernTema.CyanVurgu))
                    {
                        g.FillRectangle(ust, rect.X, rect.Bottom - 3, rect.Width, 3);
                    }
                }

                TextRenderer.DrawText(
                    g,
                    sayfa.Text,
                    new Font("Segoe UI", 9.5F, secili ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Point),
                    rect,
                    secili ? ModernTema.YaziBeyaz : ModernTema.YaziSoluk,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };
        }

        public static void DataGridStille(DataGridView dgv)
        {
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.BackgroundColor = KartYuzeyi;
            dgv.GridColor = Color.FromArgb(226, 232, 240);
            dgv.EnableHeadersVisualStyles = false;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.RowTemplate.Height = 32;
            dgv.ColumnHeadersHeight = 36;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = KoyuLacivert,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point),
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 8, 0)
            };

            dgv.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = KartYuzeyi,
                ForeColor = YaziKoyu,
                Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point),
                SelectionBackColor = Color.FromArgb(219, 234, 254),
                SelectionForeColor = KoyuLacivert,
                Padding = new Padding(8, 0, 8, 0)
            };

            dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = AlanArkaPlan
            };
        }

        private sealed class KoyuMenuRenderer : ToolStripProfessionalRenderer
        {
            public KoyuMenuRenderer() : base(new KoyuMenuColorTable())
            {
            }

            protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
            {
                if (e.Item.IsOnDropDown)
                {
                    e.TextColor = YaziKoyu;
                }
                else
                {
                    e.TextColor = e.Item.Selected || e.Item.Pressed
                        ? Color.White
                        : Color.FromArgb(226, 232, 240);
                }

                base.OnRenderItemText(e);
            }
        }

        private sealed class KoyuMenuColorTable : ProfessionalColorTable
        {
            public override Color MenuStripGradientBegin => KoyuLacivert;
            public override Color MenuStripGradientEnd => KoyuLacivert;
            public override Color MenuItemSelected => AcikLacivert;
            public override Color MenuItemSelectedGradientBegin => Color.FromArgb(219, 234, 254);
            public override Color MenuItemSelectedGradientEnd => Color.FromArgb(219, 234, 254);
            public override Color MenuItemPressedGradientBegin => AcikLacivert;
            public override Color MenuItemPressedGradientEnd => AcikLacivert;
            public override Color MenuItemBorder => Color.Transparent;
            public override Color MenuBorder => KartCerceve;
            public override Color ToolStripDropDownBackground => KartYuzeyi;
            public override Color ImageMarginGradientBegin => AlanArkaPlan;
            public override Color ImageMarginGradientMiddle => AlanArkaPlan;
            public override Color ImageMarginGradientEnd => AlanArkaPlan;
        }
    }
}
