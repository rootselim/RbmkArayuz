using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using RbmkCekirdek;

namespace RbmkArayuz
{
    public class VeriKarti : Panel
    {
        public string Baslik { get; set; }
        public string AnaDeger { get; set; }
        public string AltBilgi { get; set; }
        public Color VurguRengi { get; set; }
        public double DolulukOrani { get; set; } // 0.0 - 1.0 arasi

        public VeriKarti()
        {
            this.DoubleBuffered = true;
            this.BackColor = Color.FromArgb(26, 33, 44);
            this.VurguRengi = Color.FromArgb(34, 197, 94);
            this.Baslik = "";
            this.AnaDeger = "-";
            this.AltBilgi = "";
            this.DolulukOrani = 0.0;
        }

        public void DegerGuncelle(string anaDeger, string altBilgi, double doluluk, Color vurgu)
        {
            this.AnaDeger = anaDeger;
            this.AltBilgi = altBilgi;
            this.DolulukOrani = ReaktorSabitleri.Sinirla(doluluk, 0.0, 1.0);
            this.VurguRengi = vurgu;
            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int w = this.ClientSize.Width;
            int h = this.ClientSize.Height;

            // Cerceve ve ust renk seridi
            using (Pen kenar = new Pen(Color.FromArgb(46, 58, 74), 1f))
            {
                g.DrawRectangle(kenar, 0, 0, w - 1, h - 1);
            }
            using (SolidBrush serit = new SolidBrush(this.VurguRengi))
            {
                g.FillRectangle(serit, 0, 0, w, 3);
            }

            using (Font baslikFont = new Font("Segoe UI", 8.5f, FontStyle.Bold))
            using (Font degerFont = new Font("Consolas", 15.5f, FontStyle.Bold))
            using (Font altFont = new Font("Segoe UI", 8.2f, FontStyle.Regular))
            using (SolidBrush griFirca = new SolidBrush(Color.FromArgb(148, 163, 184)))
            using (SolidBrush acikFirca = new SolidBrush(Color.FromArgb(241, 245, 249)))
            using (SolidBrush vurguFirca = new SolidBrush(this.VurguRengi))
            {
                g.DrawString(this.Baslik, baslikFont, griFirca, 12, 10);
                g.DrawString(this.AnaDeger, degerFont, acikFirca, 10, 31);
                g.DrawString(this.AltBilgi, altFont, vurguFirca, 12, 62);
            }

            // Alt gosterge cubugu
            int barX = 12;
            int barY = h - 14;
            int barW = w - 24;
            int barH = 5;

            using (SolidBrush arkaBar = new SolidBrush(Color.FromArgb(40, 50, 65)))
            using (SolidBrush doluBar = new SolidBrush(this.VurguRengi))
            {
                g.FillRectangle(arkaBar, barX, barY, barW, barH);
                int dolulukPx = (int)(barW * this.DolulukOrani);
                if (dolulukPx > 0)
                {
                    g.FillRectangle(doluBar, barX, barY, dolulukPx, barH);
                }
            }
        }
    }

    public class CanliGrafikPaneli : Panel
    {
        private readonly List<double> _gucSerisi;
        private readonly List<double> _sicaklikSerisi;
        private const int MaxNokta = 320;

        public CanliGrafikPaneli()
        {
            this.DoubleBuffered = true;
            this.BackColor = Color.FromArgb(19, 24, 32);
            this._gucSerisi = new List<double>();
            this._sicaklikSerisi = new List<double>();
        }

        public void VeriEkle(double gucMw, double suSicakligi)
        {
            _gucSerisi.Add(gucMw);
            _sicaklikSerisi.Add(suSicakligi);

            if (_gucSerisi.Count > MaxNokta) _gucSerisi.RemoveAt(0);
            if (_sicaklikSerisi.Count > MaxNokta) _sicaklikSerisi.RemoveAt(0);

            this.Invalidate();
        }

        public void Temizle(double baslangicGuc, double baslangicSicaklik)
        {
            _gucSerisi.Clear();
            _sicaklikSerisi.Clear();
            _gucSerisi.Add(baslangicGuc);
            _sicaklikSerisi.Add(baslangicSicaklik);
            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int w = this.ClientSize.Width;
            int h = this.ClientSize.Height;

            int solBosluk = 58;
            int sagBosluk = 18;
            int ustBosluk = 36;
            int altBosluk = 24;

            int grafikW = w - solBosluk - sagBosluk;
            int grafikH = h - ustBosluk - altBosluk;

            using (Pen kenar = new Pen(Color.FromArgb(46, 58, 74), 1f))
            {
                g.DrawRectangle(kenar, 0, 0, w - 1, h - 1);
            }

            // Baslik ve lejant
            using (Font baslikFont = new Font("Segoe UI", 9.5f, FontStyle.Bold))
            using (Font kucukFont = new Font("Consolas", 8f))
            using (SolidBrush beyaz = new SolidBrush(Color.FromArgb(226, 232, 240)))
            using (SolidBrush yesil = new SolidBrush(Color.FromArgb(34, 197, 94)))
            using (SolidBrush mavi = new SolidBrush(Color.FromArgb(56, 189, 248)))
            {
                g.DrawString("CANLI TERMAL GUC & SOGUTMA SUYU GRAFIGI", baslikFont, beyaz, 12, 10);
                g.DrawString("■ Guc (MW)", kucukFont, yesil, w - 210, 12);
                g.DrawString("■ Su Sicakligi (C)", kucukFont, mavi, w - 125, 12);
            }

            double maxGuc = 5000.0;
            for (int i = 0; i < _gucSerisi.Count; i++)
            {
                if (_gucSerisi[i] * 1.15 > maxGuc)
                {
                    maxGuc = _gucSerisi[i] * 1.15;
                }
            }

            // Yatay izgaralar
            using (Pen izgara = new Pen(Color.FromArgb(34, 43, 56), 1f))
            using (Font eksenFont = new Font("Consolas", 8f))
            using (SolidBrush gri = new SolidBrush(Color.FromArgb(130, 145, 165)))
            {
                for (int i = 0; i <= 4; i++)
                {
                    float y = ustBosluk + (grafikH * i / 4f);
                    g.DrawLine(izgara, solBosluk, y, solBosluk + grafikW, y);

                    double etiket = maxGuc * (1.0 - (i / 4.0));
                    g.DrawString(string.Format("{0:0}", etiket), eksenFont, gri, 6, y - 6);
                }
            }

            // 3200 MW nominal cizgisi
            float refY = ustBosluk + grafikH - (float)((ReaktorSabitleri.NominalGucMw / maxGuc) * grafikH);
            if (refY >= ustBosluk && refY <= ustBosluk + grafikH)
            {
                using (Pen refKalem = new Pen(Color.FromArgb(140, 245, 158, 11), 1f))
                {
                    refKalem.DashStyle = DashStyle.Dash;
                    g.DrawLine(refKalem, solBosluk, refY, solBosluk + grafikW, refY);
                }
            }

            if (_gucSerisi.Count < 2) return;

            PointF[] gucNoktalari = new PointF[_gucSerisi.Count];
            PointF[] isiNoktalari = new PointF[_sicaklikSerisi.Count];

            for (int i = 0; i < _gucSerisi.Count; i++)
            {
                float x = solBosluk + (i / (float)(MaxNokta - 1)) * grafikW;

                float gucY = ustBosluk + grafikH - (float)((_gucSerisi[i] / maxGuc) * grafikH);
                gucNoktalari[i] = new PointF(x, gucY);

                // Sicaklik egri olcegi: 180 C - 450 C arasi
                double isiNorm = ReaktorSabitleri.Sinirla((_sicaklikSerisi[i] - 180.0) / 270.0, 0.0, 1.0);
                float isiY = ustBosluk + grafikH - (float)(isiNorm * grafikH);
                isiNoktalari[i] = new PointF(x, isiY);
            }

            // Guc cizgisi alti hafif dolgu
            Color gucRenk = _gucSerisi[_gucSerisi.Count - 1] > 4500.0
                ? Color.FromArgb(239, 68, 68)
                : Color.FromArgb(34, 197, 94);

            using (GraphicsPath yol = new GraphicsPath())
            {
                yol.AddLines(gucNoktalari);
                yol.AddLine(gucNoktalari[gucNoktalari.Length - 1].X, ustBosluk + grafikH, gucNoktalari[0].X, ustBosluk + grafikH);
                yol.CloseFigure();

                using (LinearGradientBrush dolgu = new LinearGradientBrush(
                    new Rectangle(solBosluk, ustBosluk, grafikW, grafikH),
                    Color.FromArgb(65, gucRenk),
                    Color.FromArgb(5, gucRenk),
                    LinearGradientMode.Vertical))
                {
                    g.FillPath(dolgu, yol);
                }
            }

            using (Pen isiKalem = new Pen(Color.FromArgb(190, 56, 189, 248), 1.6f))
            {
                g.DrawLines(isiKalem, isiNoktalari);
            }

            using (Pen gucKalem = new Pen(gucRenk, 2.2f))
            {
                g.DrawLines(gucKalem, gucNoktalari);
            }
        }
    }

    public class CekirdekGorselPaneli : Panel
    {
        private ReaktorVerileri _veri;
        private double _animasyonFaz;

        public CekirdekGorselPaneli()
        {
            this.DoubleBuffered = true;
            this.BackColor = Color.FromArgb(19, 24, 32);
        }

        public void Guncelle(ReaktorVerileri veri)
        {
            this._veri = veri;
            this._animasyonFaz += 0.12 + (veri.BuharBoslukOrani * 0.45);
            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int w = this.ClientSize.Width;
            int h = this.ClientSize.Height;

            using (Pen kenar = new Pen(Color.FromArgb(46, 58, 74), 1f))
            {
                g.DrawRectangle(kenar, 0, 0, w - 1, h - 1);
            }

            using (Font baslikFont = new Font("Segoe UI", 9.5f, FontStyle.Bold))
            using (SolidBrush beyaz = new SolidBrush(Color.FromArgb(226, 232, 240)))
            {
                g.DrawString("CEKIRDEK KESITI & CUBUK KONUMU", baslikFont, beyaz, 12, 10);
            }

            if (_veri == null) return;

            Rectangle cekirdekAlani = new Rectangle(34, 48, w - 68, h - 105);

            // Guc seviyesine gore cekirdek ici parilti
            double gucNorm = ReaktorSabitleri.Sinirla(_veri.GucMw / 6000.0, 0.05, 1.0);
            Color cekirdekRengi;
            if (_veri.CekirdekHasarli || _veri.GucMw > 5000.0)
            {
                cekirdekRengi = Color.FromArgb((int)(140 * gucNorm), 239, 68, 68);
            }
            else if (_veri.GucMw > 3700.0)
            {
                cekirdekRengi = Color.FromArgb((int)(120 * gucNorm), 245, 158, 11);
            }
            else
            {
                cekirdekRengi = Color.FromArgb((int)(110 * gucNorm), 14, 165, 233);
            }

            using (SolidBrush zemin = new SolidBrush(Color.FromArgb(14, 19, 26)))
            using (SolidBrush parlama = new SolidBrush(cekirdekRengi))
            {
                g.FillRectangle(zemin, cekirdekAlani);
                g.FillRectangle(parlama, cekirdekAlani);
            }

            // Buhar kabarciklari (bosluk orani arttikca yogunlasir)
            int kabarcikSayisi = (int)(_veri.BuharBoslukOrani * 28);
            using (SolidBrush kabarcik = new SolidBrush(Color.FromArgb(135, 224, 242, 254)))
            {
                for (int i = 0; i < kabarcikSayisi; i++)
                {
                    float bx = cekirdekAlani.Left + 10 + ((i * 37) % (cekirdekAlani.Width - 20));
                    float kayma = (float)(((_animasyonFaz * 18.0) + (i * 29)) % cekirdekAlani.Height);
                    float by = cekirdekAlani.Bottom - kayma;
                    g.FillEllipse(kabarcik, bx, by, 4, 4);
                }
            }

            // Dikey kontrol cubugu kanallari (10 temsili kanal)
            int kanalSayisi = 10;
            float aralik = cekirdekAlani.Width / (float)(kanalSayisi + 1);
            double dalmaOrani = _veri.IceridekiCubukSayisi / ReaktorSabitleri.ToplamCubukSayisi;

            for (int i = 1; i <= kanalSayisi; i++)
            {
                float cx = cekirdekAlani.Left + (i * aralik);

                // Kanal kilavuzu
                using (Pen kanalKalem = new Pen(Color.FromArgb(65, 80, 100), 1f))
                {
                    g.DrawLine(kanalKalem, cx, cekirdekAlani.Top, cx, cekirdekAlani.Bottom);
                }

                // Inen bor karbur cubugu + altinda kisa grafit ucu
                float cubukBoy = (float)(cekirdekAlani.Height * dalmaOrani);
                if (cubukBoy > 2)
                {
                    Color cubukRenk = _veri.Az5Aktif
                        ? Color.FromArgb(239, 68, 68)
                        : Color.FromArgb(203, 213, 225);

                    float grafitBoy = Math.Min(12f, cubukBoy * 0.25f);
                    float borBoy = cubukBoy - grafitBoy;

                    using (SolidBrush borFirca = new SolidBrush(cubukRenk))
                    using (SolidBrush grafitFirca = new SolidBrush(Color.FromArgb(100, 116, 139)))
                    {
                        g.FillRectangle(borFirca, cx - 3, cekirdekAlani.Top, 6, borBoy);
                        g.FillRectangle(grafitFirca, cx - 3, cekirdekAlani.Top + borBoy, 6, grafitBoy);
                    }
                }
            }

            // Biyolojik kalkan cercevesi
            using (Pen kalkan = new Pen(Color.FromArgb(100, 116, 139), 2.5f))
            {
                g.DrawRectangle(kalkan, cekirdekAlani);
            }

            // Alt ozet bilgisi
            using (Font bilgiFont = new Font("Consolas", 8.5f))
            using (SolidBrush gri = new SolidBrush(Color.FromArgb(180, 195, 212)))
            {
                string ozet = string.Format(
                    "Iceride: {0}/{1}  |  Bosluk: %{2:0.0}  |  Net: {3:+0.00;-0.00;0.00} $",
                    _veri.IceridekiCubukTamSayi,
                    _veri.ToplamCubukSayisi,
                    _veri.BuharBoslukOrani * 100.0,
                    _veri.NetReaktiviteDolar
                );
                g.DrawString(ozet, bilgiFont, gri, 18, h - 38);
            }
        }
    }
}