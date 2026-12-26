using System;

namespace RbmkCekirdek
{
    public class KontrolCubuklari : ReaktorBileseni, IAcilDurdurulabilir
    {
        private const double CubukBasinaDeger = 0.00018; // 18 pcm / cubuk
        private const double NormalHiz = 14.0;           // cubuk / sn
        private const double Az5Hiz = 22.0;              // acil inis hizi

        private double _az5BaslangicCubuk;

        public bool Az5AktifMi { get; private set; }

        public KontrolCubuklari() : base("Kontrol Cubuklari")
        {
            this.Az5AktifMi = false;
            this._az5BaslangicCubuk = ReaktorSabitleri.NominalCubukSayisi;
        }

        public void Sifirla()
        {
            this.Az5AktifMi = false;
            this._az5BaslangicCubuk = ReaktorSabitleri.NominalCubukSayisi;
        }

        public void AcilDurdur(ReaktorVerileri veri)
        {
            if (veri.Az5Aktif) return;

            this.Az5AktifMi = true;
            this._az5BaslangicCubuk = veri.IceridekiCubukSayisi;
            veri.Az5Aktif = true;
            veri.Az5Sure = 0.0;
            veri.HedefCubukSayisi = ReaktorSabitleri.ToplamCubukSayisi;
        }

        public override void Guncelle(ReaktorVerileri veri, double dt)
        {
            if (veri.Az5Aktif)
            {
                veri.Az5Sure += dt;
                veri.IceridekiCubukSayisi = ReaktorSabitleri.Sinirla(
                    veri.IceridekiCubukSayisi + (Az5Hiz * dt),
                    0.0,
                    ReaktorSabitleri.ToplamCubukSayisi
                );
                return;
            }

            double fark = veri.HedefCubukSayisi - veri.IceridekiCubukSayisi;
            double adim = NormalHiz * dt;

            if (Math.Abs(fark) <= adim)
            {
                veri.IceridekiCubukSayisi = veri.HedefCubukSayisi;
            }
            else
            {
                veri.IceridekiCubukSayisi += Math.Sign(fark) * adim;
            }
        }

        public override double ReaktiviteHesapla(ReaktorVerileri veri)
        {
            if (!this.AktifMi) return 0.0;

            // Nominal cubuk sayisinin uzerine ciktikca negatif reaktivite verir
            double normalEtki = -CubukBasinaDeger * (veri.IceridekiCubukSayisi - ReaktorSabitleri.NominalCubukSayisi);

            // AZ-5 basinca ilk 2.5 saniye grafit uclarin suyu itmesiyle olusan pozitif sicrama
            double grafitUcEtkisi = 0.0;
            if (veri.Az5Aktif && veri.Az5Sure <= 2.5)
            {
                double disaridaKalanOran = (ReaktorSabitleri.ToplamCubukSayisi - _az5BaslangicCubuk) / ReaktorSabitleri.ToplamCubukSayisi;
                double siddet = Math.Pow(ReaktorSabitleri.Sinirla(disaridaKalanOran, 0.0, 1.0), 2.4);
                grafitUcEtkisi = 0.0095 * siddet * Math.Sin((veri.Az5Sure / 2.5) * Math.PI);
            }

            return normalEtki + grafitUcEtkisi;
        }
    }
}