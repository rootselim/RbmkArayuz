namespace RbmkCekirdek
{
    public abstract class ReaktorBileseni : IReaktiviteKaynagi
    {
        public string Ad { get; protected set; }
        public bool AktifMi { get; set; }

        protected ReaktorBileseni(string ad)
        {
            this.Ad = ad;
            this.AktifMi = true;
        }

        public virtual void Guncelle(ReaktorVerileri veri, double dt)
        {
        }

        public abstract double ReaktiviteHesapla(ReaktorVerileri veri);
    }
}