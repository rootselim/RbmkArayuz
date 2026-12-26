namespace RbmkCekirdek
{
    public interface IReaktiviteKaynagi
    {
        string Ad { get; }
        double ReaktiviteHesapla(ReaktorVerileri veri);
    }

    public interface IAcilDurdurulabilir
    {
        bool Az5AktifMi { get; }
        void AcilDurdur(ReaktorVerileri veri);
    }
}