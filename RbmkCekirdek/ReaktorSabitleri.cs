namespace RbmkCekirdek
{
    public static class ReaktorSabitleri
    {
        public const int GrupSayisi = 6;
        public const int ToplamCubukSayisi = 211;
        public const int NominalCubukSayisi = 100;

        public const double NominalGucMw = 3200.0;
        public const double NominalNotronYogunlugu = 2.50; // x10^13 n/cm2s
        public const double NominalSuSicakligi = 280.0;     // C
        public const double NominalBoslukOrani = 0.25;      // %25 buhar

        public const double UretimSuresi = 0.001;           // anlik notron suresi (s)
        public const double ToplamBeta = 0.006502;

        // 6 gruplu gecikmeli notron verileri (U-235)
        public static readonly double[] BetaGruplari =
        {
            0.000215, 0.001424, 0.001274, 0.002568, 0.000748, 0.000273
        };

        public static readonly double[] LambdaGruplari =
        {
            0.0124, 0.0305, 0.111, 0.301, 1.14, 3.01
        };

        public const double KritikHasarGucuMw = 25000.0;

        public static double Sinirla(double deger, double min, double max)
        {
            if (deger < min) return min;
            if (deger > max) return max;
            return deger;
        }
    }
}