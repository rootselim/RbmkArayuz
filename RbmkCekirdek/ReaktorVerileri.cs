namespace RbmkCekirdek
{
    public class ReaktorVerileri
    {
        public double Zaman { get; set; }
        public double GucMw { get; set; }
        public double NotronYogunlugu { get; set; }
        public double[] GecikmeliOnculer { get; private set; }

        // Sogutma ve bosluk verileri
        public double SogutmaSuyuSicakligi { get; set; }
        public double BuharBoslukOrani { get; set; }
        public double PompaDebisi { get; set; } // %0 - %120 arasi
        public double PozitifBoslukKatsayisi { get; set; } // Beta birimi cinsinden
        public double VoidReaktivitesiPcm { get; set; }

        // Kontrol cubuklari
        public int ToplamCubukSayisi { get; private set; }
        public double IceridekiCubukSayisi { get; set; }
        public int HedefCubukSayisi { get; set; }
        public int IceridekiCubukTamSayi
        {
            get { return (int)System.Math.Round(IceridekiCubukSayisi); }
        }

        // Ksenon-135 (1.0 = nominal denge miktari)
        public double IyotMiktari { get; set; }
        public double KsenonMiktari { get; set; }
        public double KsenonReaktivitesiPcm { get; set; }

        // Toplam reaktivite
        public double NetReaktivite { get; set; }
        public double NetReaktivitePcm
        {
            get { return NetReaktivite * 100000.0; }
        }
        public double NetReaktiviteDolar
        {
            get { return NetReaktivite / ReaktorSabitleri.ToplamBeta; }
        }

        // Guvenlik durumu
        public bool Az5Aktif { get; set; }
        public double Az5Sure { get; set; }
        public bool CekirdekHasarli { get; set; }
        public string DurumMesaji { get; set; }

        public ReaktorVerileri()
        {
            this.ToplamCubukSayisi = ReaktorSabitleri.ToplamCubukSayisi;
            this.GecikmeliOnculer = new double[ReaktorSabitleri.GrupSayisi];
            Sifirla();
        }

        public void Sifirla()
        {
            this.Zaman = 0.0;
            this.GucMw = ReaktorSabitleri.NominalGucMw;
            this.NotronYogunlugu = ReaktorSabitleri.NominalNotronYogunlugu;

            this.SogutmaSuyuSicakligi = ReaktorSabitleri.NominalSuSicakligi;
            this.BuharBoslukOrani = ReaktorSabitleri.NominalBoslukOrani;
            this.PompaDebisi = 100.0;
            this.PozitifBoslukKatsayisi = 3.80;
            this.VoidReaktivitesiPcm = 0.0;

            this.IceridekiCubukSayisi = ReaktorSabitleri.NominalCubukSayisi;
            this.HedefCubukSayisi = ReaktorSabitleri.NominalCubukSayisi;

            this.IyotMiktari = 1.0;
            this.KsenonMiktari = 1.0;
            this.KsenonReaktivitesiPcm = 0.0;

            this.NetReaktivite = 0.0;
            this.Az5Aktif = false;
            this.Az5Sure = 0.0;
            this.CekirdekHasarli = false;
            this.DurumMesaji = "NORMAL CALISMA";

            // Baslangicta gucun sabit durmasi icin denge oncu hesabi
            for (int i = 0; i < ReaktorSabitleri.GrupSayisi; i++)
            {
                double beta = ReaktorSabitleri.BetaGruplari[i];
                double lambda = ReaktorSabitleri.LambdaGruplari[i];
                this.GecikmeliOnculer[i] = (beta / (ReaktorSabitleri.UretimSuresi * lambda)) * this.GucMw;
            }
        }
    }
}