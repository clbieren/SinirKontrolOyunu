using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SinirKontrolOyunu.Services
{
    public static class ModernTema
    {
        public static readonly Color Zemin = Color.FromArgb(11, 17, 32);          // #0B1120
        public static readonly Color UstBar = Color.FromArgb(15, 23, 42);         // #0F172A
        public static readonly Color Kart = Color.FromArgb(19, 28, 46);           // #131C2E
        public static readonly Color KartHover = Color.FromArgb(26, 38, 61);      // #1A263D
        public static readonly Color Kenarlik = Color.FromArgb(38, 52, 77);       // #26344D
        public static readonly Color KenarlikParlak = Color.FromArgb(56, 78, 112);

        public static readonly Color CyanVurgu = Color.FromArgb(56, 189, 248);    // #38BDF8
        public static readonly Color Altin = Color.FromArgb(217, 164, 65);        // #D9A441
        public static readonly Color MorVurgu = Color.FromArgb(129, 140, 248);    // #818CF8

        public static readonly Color Yesil = Color.FromArgb(5, 150, 105);         // #059669
        public static readonly Color YesilHover = Color.FromArgb(16, 185, 129);   // #10B981
        public static readonly Color YesilKoyu = Color.FromArgb(6, 78, 59);

        public static readonly Color Kirmizi = Color.FromArgb(220, 38, 38);       // #DC2626
        public static readonly Color KirmiziHover = Color.FromArgb(239, 68, 68);  // #EF4444
        public static readonly Color KirmiziKoyu = Color.FromArgb(127, 29, 29);

        public static readonly Color Kehribar = Color.FromArgb(245, 158, 11);     // #F59E0B

        public static readonly Color YaziBeyaz = Color.FromArgb(241, 245, 249);   // #F1F5F9
        public static readonly Color YaziAcik = Color.FromArgb(203, 213, 225);    // #CBD5E1
        public static readonly Color YaziSoluk = Color.FromArgb(100, 116, 139);   // #64748B

        // Gerçekçi kağıt pasaport tonları
        public static readonly Color Kagit = Color.FromArgb(250, 247, 240);       // #FAF7F0
        public static readonly Color KagitCizgi = Color.FromArgb(224, 217, 202);
        public static readonly Color PasaportBaslik = Color.FromArgb(26, 43, 69); // #1A2B45
        public static readonly Color KagitYazi = Color.FromArgb(22, 30, 44);
        public static readonly Color KagitEtiket = Color.FromArgb(118, 110, 96);

        public static GraphicsPath YuvarlatilmisDikdortgen(Rectangle rect, int yaricap)
        {
            GraphicsPath path = new GraphicsPath();
            int cap = Math.Max(2, yaricap * 2);
            if (cap > rect.Width) cap = rect.Width;
            if (cap > rect.Height) cap = rect.Height;

            path.AddArc(rect.X, rect.Y, cap, cap, 180, 90);
            path.AddArc(rect.Right - cap, rect.Y, cap, cap, 270, 90);
            path.AddArc(rect.Right - cap, rect.Bottom - cap, cap, cap, 0, 90);
            path.AddArc(rect.X, rect.Bottom - cap, cap, cap, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    public class KartPanel : Panel
    {
        public int KoseYaricapi { get; set; } = 12;
        public Color ArkaRenk { get; set; } = ModernTema.Kart;
        public Color KenarRenk { get; set; } = ModernTema.Kenarlik;
        public Color? UstVurguRengi { get; set; } = null;
        public int UstVurguYukseklik { get; set; } = 3;

        public KartPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);

            using (GraphicsPath yol = ModernTema.YuvarlatilmisDikdortgen(rect, KoseYaricapi))
            {
                using (SolidBrush firca = new SolidBrush(ArkaRenk))
                {
                    e.Graphics.FillPath(firca, yol);
                }

                if (UstVurguRengi.HasValue)
                {
                    e.Graphics.SetClip(yol);
                    using (SolidBrush vurgu = new SolidBrush(UstVurguRengi.Value))
                    {
                        e.Graphics.FillRectangle(vurgu, 0, 0, Width, UstVurguYukseklik);
                    }
                    e.Graphics.ResetClip();
                }

                using (Pen kalem = new Pen(KenarRenk, 1f))
                {
                    e.Graphics.DrawPath(kalem, yol);
                }
            }
        }
    }

    public class ModernButon : Button
    {
        private bool _uzerinde;
        private bool _basili;

        public int KoseYaricapi { get; set; } = 10;
        public Color NormalRenk { get; set; } = ModernTema.Yesil;
        public Color HoverRenk { get; set; } = ModernTema.YesilHover;
        public Color PasifRenk { get; set; } = Color.FromArgb(40, 50, 68);
        public Color? KenarRenk { get; set; } = null;

        public ModernButon()
        {
            DoubleBuffered = true;
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            _uzerinde = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _uzerinde = false;
            _basili = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            _basili = true;
            Invalidate();
            base.OnMouseDown(mevent);
        }

        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            _basili = false;
            Invalidate();
            base.OnMouseUp(mevent);
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            Color parentBg = Parent != null ? Parent.BackColor : ModernTema.Zemin;
            if (parentBg == Color.Transparent) parentBg = ModernTema.Zemin;
            using (SolidBrush bgClear = new SolidBrush(parentBg))
            {
                g.FillRectangle(bgClear, ClientRectangle);
            }

            Color dolgu;
            if (!Enabled)
            {
                dolgu = PasifRenk;
            }
            else if (_basili)
            {
                dolgu = ControlPaint.Dark(NormalRenk, 0.14f);
            }
            else if (_uzerinde)
            {
                dolgu = HoverRenk;
            }
            else
            {
                dolgu = NormalRenk;
            }

            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath yol = ModernTema.YuvarlatilmisDikdortgen(rect, KoseYaricapi))
            {
                using (SolidBrush firca = new SolidBrush(dolgu))
                {
                    g.FillPath(firca, yol);
                }

                if (KenarRenk.HasValue)
                {
                    using (Pen kalem = new Pen(KenarRenk.Value, 1f))
                    {
                        g.DrawPath(kalem, yol);
                    }
                }
            }

            Color yaziRengi = Enabled ? ForeColor : Color.FromArgb(130, 145, 165);
            TextRenderer.DrawText(
                g,
                Text,
                Font,
                ClientRectangle,
                yaziRengi,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }

    public class ModernSureCubugu : Control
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

        public ModernSureCubugu()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            Height = 10;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color parentBg = Parent != null ? Parent.BackColor : ModernTema.UstBar;
            if (parentBg == Color.Transparent) parentBg = ModernTema.UstBar;
            using (SolidBrush clr = new SolidBrush(parentBg))
            {
                g.FillRectangle(clr, ClientRectangle);
            }

            Rectangle dis = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath disYol = ModernTema.YuvarlatilmisDikdortgen(dis, Height / 2))
            {
                using (SolidBrush bg = new SolidBrush(Color.FromArgb(30, 41, 59)))
                {
                    g.FillPath(bg, disYol);
                }

                float oran = (float)_deger / _maksimum;
                int dolguGenislik = (int)Math.Round((Width - 1) * oran);
                if (dolguGenislik > 2)
                {
                    Rectangle ic = new Rectangle(0, 0, dolguGenislik, Height - 1);
                    Color baslangic = oran > 0.45f
                        ? Color.FromArgb(16, 185, 129)
                        : oran > 0.22f
                            ? Color.FromArgb(245, 158, 11)
                            : Color.FromArgb(239, 68, 68);
                    Color bitis = oran > 0.45f
                        ? Color.FromArgb(56, 189, 248)
                        : oran > 0.22f
                            ? Color.FromArgb(251, 191, 36)
                            : Color.FromArgb(248, 113, 113);

                    using (GraphicsPath icYol = ModernTema.YuvarlatilmisDikdortgen(ic, Height / 2))
                    using (LinearGradientBrush gr = new LinearGradientBrush(ic, baslangic, bitis, LinearGradientMode.Horizontal))
                    {
                        g.FillPath(gr, icYol);
                    }
                }
            }
        }
    }

    public class MuhurRozeti : Control
    {
        private bool? _onaylandi;

        public void DurumAyarla(bool? onaylandi)
        {
            _onaylandi = onaylandi;
            Invalidate();
        }

        public MuhurRozeti()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            Color yaziRengi;
            Color zeminRengi;
            string metin;

            if (!_onaylandi.HasValue)
            {
                yaziRengi = Color.FromArgb(180, 83, 9);
                zeminRengi = Color.FromArgb(254, 243, 199);
                metin = "MÜHÜR BEKLENİYOR";
            }
            else if (_onaylandi.Value)
            {
                yaziRengi = Color.FromArgb(21, 128, 61);
                zeminRengi = Color.FromArgb(220, 252, 231);
                metin = "✓  GİRİŞ ONAYLANDI";
            }
            else
            {
                yaziRengi = Color.FromArgb(185, 28, 28);
                zeminRengi = Color.FromArgb(254, 226, 226);
                metin = "✕  GİRİŞ REDDEDİLDİ";
            }

            Rectangle rect = new Rectangle(1, 1, Width - 3, Height - 3);
            using (GraphicsPath yol = ModernTema.YuvarlatilmisDikdortgen(rect, 8))
            using (SolidBrush bg = new SolidBrush(zeminRengi))
            using (Pen disKalem = new Pen(yaziRengi, 2f))
            {
                g.FillPath(bg, yol);
                disKalem.DashStyle = !_onaylandi.HasValue ? DashStyle.Dash : DashStyle.Solid;
                g.DrawPath(disKalem, yol);
            }

            using (Font f = new Font("Segoe UI", 12.5F, FontStyle.Bold, GraphicsUnit.Point))
            {
                TextRenderer.DrawText(
                    g,
                    metin,
                    f,
                    ClientRectangle,
                    yaziRengi,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }
    }
}
