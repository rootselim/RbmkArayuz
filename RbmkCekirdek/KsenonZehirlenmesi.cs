using System;

namespace RbmkCekirdek
{
    public class KsenonZehirlenmesi : ReaktorBileseni
    {
        // Simulasyonda ksenon cukuru gozlemlenebilsin diye hizlandirilmis sabitler
        private const double IyotBozunma = 0.045;
        private const double KsenonBozunma = 0.012;
        private const double KsenonYanma = 0.036;
        private const double KsenonUretim = KsenonBozunma + KsenonYanma;
        private const double KsenonAgirlik = 0.0045;

        public KsenonZehirlenmesi() : base("Ksenon-135 Zehirlenmesi")
        {
        }

        public override void Guncelle(ReaktorVerileri veri, double dt)
        {
            double gucOrani = veri.GucMw / ReaktorSabitleri.NominalGucMw;

            // Guc dustugunde iyot ksenona donusmeye devam eder, yanma azaldigi icin ksenon birikir
            double dIyot = IyotBozunma * (gucOrani - veri.IyotMiktari);
            double dKsenon = (KsenonUretim * veri.IyotMiktari)
                           - (KsenonBozunma * veri.KsenonMiktari)
                           - (KsenonYanma * gucOrani * veri.KsenonMiktari);

            veri.IyotMiktari = Math.Max(0.0, veri.IyotMiktari + dIyot * dt);
            veri.KsenonMiktari = ReaktorSabitleri.Sinirla(veri.KsenonMiktari + dKsenon * dt, 0.0, 3.0);
        }

        public override double ReaktiviteHesapla(ReaktorVerileri veri)
        {
            if (!this.AktifMi) return 0.0;

            // 1.0 nominal denge seviyesi kabul edildigi icin sapma uzerinden hesaplanir
            double katki = -KsenonAgirlik * (veri.KsenonMiktari - 1.0);
            veri.KsenonReaktivitesiPcm = katki * 100000.0;
            return katki;
        }
    }
}