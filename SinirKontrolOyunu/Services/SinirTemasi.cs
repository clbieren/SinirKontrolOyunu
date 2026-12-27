using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SinirKontrolOyunu.Services
{
    public static class SinirTemasi
    {
        // 1980'ler Sınır Kapısı — Beton, Zeytin Yeşili, Pirinç, Bordo Pasaport & Damga Mürekkebi
        public static readonly Color BetonKoyu = Color.FromArgb(30, 33, 29);        // #1E211D
        public static readonly Color BetonOrta = Color.FromArgb(44, 47, 41);        // #2C2F29
        public static readonly Color MasaZemin = Color.FromArgb(56, 59, 51);        // #383B33
        public static readonly Color MasaKenar = Color.FromArgb(80, 82, 70);        // #505246
        public static readonly Color DemirCerceve = Color.FromArgb(98, 96, 82);     // #626052

        public static readonly Color Pirinc = Color.FromArgb(196, 158, 84);         // #C49E54
        public static readonly Color PirincSoluk = Color.FromArgb(148, 126, 78);    // #947E4E

        // Gerçekçi resmi belge kağıtları
        public static readonly Color PasaportKagit = Color.FromArgb(236, 226, 202); // #ECE2CA
        public static readonly Color PasaportBordo = Color.FromArgb(96, 36, 36);    // #602424
        public static readonly Color PasaportCizgi = Color.FromArgb(194, 180, 150); // #C2B496

        public static readonly Color VizeKagit = Color.FromArgb(221, 230, 210);     // #DDE6D2
        public static readonly Color VizeYesil = Color.FromArgb(43, 74, 48);        // #2B4A30
        public static readonly Color VizeCizgi = Color.FromArgb(174, 190, 160);

        public static readonly Color RehberKagit = Color.FromArgb(229, 219, 195);   // #E5DBC3
        public static readonly Color MurekkepKoyu = Color.FromArgb(31, 28, 24);     // #1F1C18
        public static readonly Color MurekkepSoluk = Color.FromArgb(105, 96, 80);   // #696050

        // Damga / Mühür renkleri
        public static readonly Color OnayYesil = Color.FromArgb(38, 102, 59);       // #26663B
        public static readonly Color OnayYesilHover = Color.FromArgb(48, 126, 74);
        public static readonly Color RedKirmizi = Color.FromArgb(146, 35, 35);      // #922323
        public static readonly Color RedKirmiziHover = Color.FromArgb(176, 46, 46);
        public static readonly Color UyariKehribar = Color.FromArgb(182, 122, 34);  // #B67A22

        // Koyu terminal (Bavul kontrol manifestosu / CRT)
        public static readonly Color EkranZemin = Color.FromArgb(24, 30, 23);       // #181E17
        public static readonly Color EkranYazi = Color.FromArgb(218, 204, 164);     // #DACCA4
        public static readonly Color AcikYazi = Color.FromArgb(234, 228, 212);      // #EAE4D4
        public static readonly Color SolukYazi = Color.FromArgb(158, 152, 134);     // #9E9886

        public static void MenuStille(MenuStrip menu)
        {
            menu.BackColor = BetonKoyu;
            menu.ForeColor = AcikYazi;
            menu.Renderer = new SinirMenuRenderer();
            menu.Padding = new Padding(8, 3, 8, 3);
            foreach (ToolStripItem item in menu.Items)
            {
                item.ForeColor = AcikYazi;
            }
        }

        public static void DurumCubuguStille(StatusStrip status)
        {
            status.BackColor = BetonKoyu;
            status.ForeColor = SolukYazi;
            status.SizingGrip = false;
            status.Padding = new Padding(8, 2, 8, 2);
            foreach (ToolStripItem item in status.Items)
            {
                item.ForeColor = SolukYazi;
            }
        }

        public static void CiftTamponAc(Control kontrol)
        {
            System.Reflection.PropertyInfo prop = typeof(Control).GetProperty(
                "DoubleBuffered",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            prop?.SetValue(kontrol, true, null);
        }

        private sealed class SinirMenuRenderer : ToolStripProfessionalRenderer
        {
            public SinirMenuRenderer() : base(new SinirMenuColors()) { }

            protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
            {
                if (e.Item.IsOnDropDown)
                {
                    e.TextColor = MurekkepKoyu;
                }
                else
                {
                    e.TextColor = e.Item.Selected || e.Item.Pressed ? Pirinc : AcikYazi;
                }
                base.OnRenderItemText(e);
            }
        }

        private sealed class SinirMenuColors : ProfessionalColorTable
        {
            public override Color MenuStripGradientBegin => BetonKoyu;
            public override Color MenuStripGradientEnd => BetonKoyu;
            public override Color MenuItemSelected => BetonOrta;
            public override Color MenuItemSelectedGradientBegin => Color.FromArgb(214, 200, 168);
            public override Color MenuItemSelectedGradientEnd => Color.FromArgb(214, 200, 168);
            public override Color MenuItemPressedGradientBegin => BetonOrta;
            public override Color MenuItemPressedGradientEnd => BetonOrta;
            public override Color MenuItemBorder => Color.Transparent;
            public override Color MenuBorder => DemirCerceve;
            public override Color ToolStripDropDownBackground => PasaportKagit;
            public override Color ImageMarginGradientBegin => RehberKagit;
            public override Color ImageMarginGradientMiddle => RehberKagit;
            public override Color ImageMarginGradientEnd => RehberKagit;
        }
    }

    public class BelgeKarti : Panel
    {
        public Color KagitRengi { get; set; } = SinirTemasi.PasaportKagit;
        public Color KenarRengi { get; set; } = SinirTemasi.DemirCerceve;
        public bool GolgeVar { get; set; } = true;

        public BelgeKarti()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = KagitRengi;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent != null ? Parent.BackColor : SinirTemasi.MasaZemin);

            int pad = GolgeVar ? 4 : 0;
            Rectangle kart = new Rectangle(0, 0, Width - 1 - pad, Height - 1 - pad);

            if (GolgeVar)
            {
                using (SolidBrush golge = new SolidBrush(Color.FromArgb(75, 10, 12, 9)))
                {
                    g.FillRectangle(golge, pad, pad, kart.Width + 1, kart.Height + 1);
                }
            }

            using (SolidBrush firca = new SolidBrush(KagitRengi))
            {
                g.FillRectangle(firca, kart);
            }

            using (Pen cerceve = new Pen(KenarRengi, 1.5f))
            {
                g.DrawRectangle(cerceve, kart);
            }
        }
    }

    public class MuhurButonu : Button
    {
        private bool _uzerinde;
        private bool _basili;

        public Color AnaRenk { get; set; } = SinirTemasi.OnayYesil;
        public Color HoverRenk { get; set; } = SinirTemasi.OnayYesilHover;
        public Color YaziRengi { get; set; } = Color.FromArgb(245, 240, 228);
        public Color? CiftCerceveRengi { get; set; } = Color.FromArgb(140, 255, 255, 255);

        public MuhurButonu()
        {
            DoubleBuffered = true;
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
            Font = new Font("Consolas", 11F, FontStyle.Bold);
        }

        protected override void OnMouseEnter(EventArgs e) { _uzerinde = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _uzerinde = false; _basili = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { _basili = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _basili = false; Invalidate(); base.OnMouseUp(e); }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            Color bg = !Enabled
                ? Color.FromArgb(62, 62, 56)
                : _basili
                    ? ControlPaint.Dark(AnaRenk, 0.16f)
                    : _uzerinde
                        ? HoverRenk
                        : AnaRenk;

            using (SolidBrush dolgu = new SolidBrush(bg))
            {
                g.FillRectangle(dolgu, ClientRectangle);
            }

            using (Pen dis = new Pen(Color.FromArgb(26, 24, 20), 2f))
            {
                g.DrawRectangle(dis, 0, 0, Width - 1, Height - 1);
            }

            if (CiftCerceveRengi.HasValue && Enabled)
            {
                using (Pen ic = new Pen(CiftCerceveRengi.Value, 1f))
                {
                    g.DrawRectangle(ic, 4, 4, Width - 9, Height - 9);
                }
            }

            Color fg = Enabled ? YaziRengi : Color.FromArgb(145, 140, 128);
            TextRenderer.DrawText(
                g,
                Text,
                Font,
                ClientRectangle,
                fg,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }

    public class MekanikSureCubugu : Control
    {
        private int _maksimum = 100;
        private int _deger = 100;

        public int Maximum
        {
            get => _maksimum;
            set { _maksimum = Math.Max(1, value); if (_deger > _maksimum) _deger = _maksimum; Invalidate(); }
        }

        public int Value
        {
            get => _deger;
            set { _deger = Math.Max(0, Math.Min(value, _maksimum)); Invalidate(); }
        }

        public MekanikSureCubugu()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            Height = 16;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            using (SolidBrush zemin = new SolidBrush(Color.FromArgb(20, 22, 18)))
            {
                g.FillRectangle(zemin, ClientRectangle);
            }

            float oran = (float)_deger / _maksimum;
            int icGen = Math.Max(0, (int)Math.Round((Width - 4) * oran));
            if (icGen > 0)
            {
                Color dolguRengi = oran > 0.45f
                    ? Color.FromArgb(74, 134, 84)
                    : oran > 0.22f
                        ? SinirTemasi.UyariKehribar
                        : Color.FromArgb(172, 42, 42);

                using (SolidBrush dolgu = new SolidBrush(dolguRengi))
                {
                    g.FillRectangle(dolgu, 2, 2, icGen, Height - 4);
                }

                // İnce mekanik segment çizgileri
                using (Pen bolme = new Pen(Color.FromArgb(70, 0, 0, 0), 1f))
                {
                    for (int x = 14; x < icGen + 2; x += 12)
                    {
                        g.DrawLine(bolme, x, 2, x, Height - 3);
                    }
                }
            }

            using (Pen cerceve = new Pen(SinirTemasi.PirincSoluk, 1.5f))
            {
                g.DrawRectangle(cerceve, 0, 0, Width - 1, Height - 1);
            }
        }
    }

    public class DamgaRozeti : Control
    {
        private bool? _onaylandi;

        public void DurumAyarla(bool? onaylandi)
        {
            _onaylandi = onaylandi;
            Invalidate();
        }

        public DamgaRozeti()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

            Color bg = Parent != null ? Parent.BackColor : SinirTemasi.PasaportKagit;
            if (bg == Color.Transparent) bg = SinirTemasi.PasaportKagit;
            g.Clear(bg);

            Color renk;
            string metin;
            float aci;

            if (!_onaylandi.HasValue)
            {
                renk = Color.FromArgb(128, 114, 88);
                metin = "MÜHÜR BEKLENİYOR";
                aci = 0f;
            }
            else if (_onaylandi.Value)
            {
                renk = SinirTemasi.OnayYesil;
                metin = "GİRİŞ ONAYLANDI";
                aci = -4.5f;
            }
            else
            {
                renk = SinirTemasi.RedKirmizi;
                metin = "GİRİŞ REDDEDİLDİ";
                aci = 4.5f;
            }

            g.TranslateTransform(Width / 2f, Height / 2f);
            g.RotateTransform(aci);

            Rectangle rect = new Rectangle(-152, -26, 304, 52);
            using (Pen dis = new Pen(renk, _onaylandi.HasValue ? 3.5f : 1.5f))
            {
                if (!_onaylandi.HasValue) dis.DashStyle = DashStyle.Dash;
                g.DrawRectangle(dis, rect);
            }

            if (_onaylandi.HasValue)
            {
                using (Pen ic = new Pen(renk, 1.5f))
                {
                    g.DrawRectangle(ic, rect.X + 5, rect.Y + 5, rect.Width - 10, rect.Height - 10);
                }
            }

            using (Font f = new Font("Consolas", 15F, FontStyle.Bold))
            using (SolidBrush fb = new SolidBrush(renk))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.DrawString(metin, f, fb, rect, sf);
            }
        }
    }
}
