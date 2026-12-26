namespace RbmkCekirdek
{
    public class NotronKinetigi
    {
        private readonly int _altAdim;

        public NotronKinetigi(int altAdim = 20)
        {
            this._altAdim = altAdim < 1 ? 1 : altAdim;
        }

        public void AdimAt(ReaktorVerileri veri, double netReaktivite, double dt)
        {
            double h = dt / _altAdim;
            int n = ReaktorSabitleri.GrupSayisi;

            double p = veri.GucMw;
            double[] c = veri.GecikmeliOnculer;

            double[] cGecici = new double[n];
            double[] k1c = new double[n];
            double[] k2c = new double[n];
            double[] k3c = new double[n];
            double[] k4c = new double[n];

            for (int adim = 0; adim < _altAdim; adim++)
            {
                double k1p, k2p, k3p, k4p;

                TurevAl(p, c, netReaktivite, out k1p, k1c);

                double p2 = p + 0.5 * h * k1p;
                for (int i = 0; i < n; i++) cGecici[i] = c[i] + 0.5 * h * k1c[i];
                TurevAl(p2, cGecici, netReaktivite, out k2p, k2c);

                double p3 = p + 0.5 * h * k2p;
                for (int i = 0; i < n; i++) cGecici[i] = c[i] + 0.5 * h * k2c[i];
                TurevAl(p3, cGecici, netReaktivite, out k3p, k3c);

                double p4 = p + h * k3p;
                for (int i = 0; i < n; i++) cGecici[i] = c[i] + h * k3c[i];
                TurevAl(p4, cGecici, netReaktivite, out k4p, k4c);

                p += (h / 6.0) * (k1p + 2.0 * k2p + 2.0 * k3p + k4p);

                for (int i = 0; i < n; i++)
                {
                    c[i] += (h / 6.0) * (k1c[i] + 2.0 * k2c[i] + 2.0 * k3c[i] + k4c[i]);
                    if (c[i] < 0.0 || double.IsNaN(c[i])) c[i] = 0.0;
                }

                if (double.IsNaN(p) || double.IsInfinity(p))
                {
                    p = 35000.0;
                }

                // Reaktor kapatilinca tekrar baslatilabilmesi icin alt taban 1 MW
                p = ReaktorSabitleri.Sinirla(p, 1.0, 35000.0);
            }

            veri.GucMw = p;
            veri.NotronYogunlugu = (p / ReaktorSabitleri.NominalGucMw) * ReaktorSabitleri.NominalNotronYogunlugu;
        }

        private void TurevAl(double p, double[] c, double rho, out double dp, double[] dc)
        {
            double gecikmeliToplam = 0.0;

            for (int i = 0; i < ReaktorSabitleri.GrupSayisi; i++)
            {
                double beta = ReaktorSabitleri.BetaGruplari[i];
                double lambda = ReaktorSabitleri.LambdaGruplari[i];

                gecikmeliToplam += lambda * c[i];
                dc[i] = (beta / ReaktorSabitleri.UretimSuresi) * p - (lambda * c[i]);
            }

            dp = ((rho - ReaktorSabitleri.ToplamBeta) / ReaktorSabitleri.UretimSuresi) * p + gecikmeliToplam;
        }
    }
}