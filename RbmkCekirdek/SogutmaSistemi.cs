using System;

namespace RbmkCekirdek
{
    public class SogutmaSistemi : ReaktorBileseni
    {
        public SogutmaSistemi() : base("Sogutma ve Void Sistemi")
        {
        }

        public override void Guncelle(ReaktorVerileri veri, double dt)
        {
            double gucOrani = veri.GucMw / ReaktorSabitleri.NominalGucMw;
            double debiOrani = Math.Max(veri.PompaDebisi / 100.0, 0.15);

            // Guc artar veya pompa yavaslarsa su isinir ve buhar boslugu buyur
            double isiYuku = gucOrani / debiOrani;

            double hedefSicaklik = 262.0 + (18.0 * isiYuku);
            if (isiYuku > 1.25)
            {
                hedefSicaklik += (isiYuku - 1.25) * 42.0;
            }
            hedefSicaklik = ReaktorSabitleri.Sinirla(hedefSicaklik, 180.0, 620.0);
            veri.SogutmaSuyuSicakligi += (hedefSicaklik - veri.SogutmaSuyuSicakligi) * (dt / 2.8);

            double hedefBosluk = ReaktorSabitleri.Sinirla(
                ReaktorSabitleri.NominalBoslukOrani * isiYuku,
                0.0,
                0.96
            );
            veri.BuharBoslukOrani += (hedefBosluk - veri.BuharBoslukOrani) * (dt / 3.2);

            // Cekirdekteki cubuk sayisi azaldikca pozitif bosluk katsayisi artar
            double cubukFarki = ReaktorSabitleri.NominalCubukSayisi - veri.IceridekiCubukSayisi;
            double voidBeta = 3.80 + (cubukFarki * 0.015);
            veri.PozitifBoslukKatsayisi = ReaktorSabitleri.Sinirla(voidBeta, 2.20, 5.20);
        }

        public override double ReaktiviteHesapla(ReaktorVerileri veri)
        {
            if (!this.AktifMi) return 0.0;

            double voidKatsayisi = veri.PozitifBoslukKatsayisi * ReaktorSabitleri.ToplamBeta;
            double boslukFarki = veri.BuharBoslukOrani - ReaktorSabitleri.NominalBoslukOrani;
            double voidKatkisi = voidKatsayisi * boslukFarki;

            // Kucuk negatif Doppler geri beslemesi (normal gucte dengelemeye yardimci)
            double gucOrani = veri.GucMw / ReaktorSabitleri.NominalGucMw;
            double dopplerKatkisi = -0.0014 * (gucOrani - 1.0);

            veri.VoidReaktivitesiPcm = voidKatkisi * 100000.0;

            return voidKatkisi + dopplerKatkisi;
        }
    }
}