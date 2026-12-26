using System.Collections.Generic;

namespace RbmkCekirdek
{
    public class RbmkReaktor
    {
        private readonly NotronKinetigi _kinetik;
        private readonly List<ReaktorBileseni> _bilesenler;

        public ReaktorVerileri Veriler { get; private set; }
        public KontrolCubuklari Cubuklar { get; private set; }
        public SogutmaSistemi Sogutma { get; private set; }
        public KsenonZehirlenmesi Ksenon { get; private set; }

        public RbmkReaktor()
        {
            this.Veriler = new ReaktorVerileri();
            this._kinetik = new NotronKinetigi(20);

            this.Cubuklar = new KontrolCubuklari();
            this.Sogutma = new SogutmaSistemi();
            this.Ksenon = new KsenonZehirlenmesi();

            this._bilesenler = new List<ReaktorBileseni>
            {
                this.Cubuklar,
                this.Sogutma,
                this.Ksenon
            };
        }

        public void AdimAt(double dt)
        {
            if (this.Veriler.CekirdekHasarli) return;

            for (int i = 0; i < _bilesenler.Count; i++)
            {
                _bilesenler[i].Guncelle(this.Veriler, dt);
            }

            double toplamReaktivite = 0.0;
            for (int i = 0; i < _bilesenler.Count; i++)
            {
                toplamReaktivite += _bilesenler[i].ReaktiviteHesapla(this.Veriler);
            }

            this.Veriler.NetReaktivite = toplamReaktivite;
            this._kinetik.AdimAt(this.Veriler, toplamReaktivite, dt);
            this.Veriler.Zaman += dt;

            DurumGuncelle();
        }

        public void CubukAyarla(int hedefAdet)
        {
            if (this.Veriler.Az5Aktif || this.Veriler.CekirdekHasarli) return;

            if (hedefAdet < 0) hedefAdet = 0;
            if (hedefAdet > ReaktorSabitleri.ToplamCubukSayisi) hedefAdet = ReaktorSabitleri.ToplamCubukSayisi;
            this.Veriler.HedefCubukSayisi = hedefAdet;
        }

        public void PompaAyarla(double debiYuzde)
        {
            if (this.Veriler.CekirdekHasarli) return;
            this.Veriler.PompaDebisi = ReaktorSabitleri.Sinirla(debiYuzde, 15.0, 120.0);
        }

        public void Az5Baslat()
        {
            if (this.Veriler.CekirdekHasarli) return;
            this.Cubuklar.AcilDurdur(this.Veriler);
        }

        public void Sifirla()
        {
            this.Veriler.Sifirla();
            this.Cubuklar.Sifirla();
        }

        private void DurumGuncelle()
        {
            if (this.Veriler.GucMw >= ReaktorSabitleri.KritikHasarGucuMw)
            {
                this.Veriler.CekirdekHasarli = true;
                this.Veriler.DurumMesaji = "KRITIK - CEKIRDEK HASARI";
            }
            else if (this.Veriler.Az5Aktif)
            {
                this.Veriler.DurumMesaji = "AZ-5 ACIL DURDURMA AKTIF";
            }
            else if (this.Veriler.GucMw > 4500.0 || this.Veriler.SogutmaSuyuSicakligi > 305.0)
            {
                this.Veriler.DurumMesaji = "TEHLIKE - YUKSEK GUC / ISI";
            }
            else if (this.Veriler.IceridekiCubukSayisi < 30.0)
            {
                this.Veriler.DurumMesaji = "UYARI - DUSUK CUBUK MARJI";
            }
            else if (this.Veriler.KsenonMiktari > 1.35)
            {
                this.Veriler.DurumMesaji = "UYARI - KSENON ZEHIRLENMESI";
            }
            else if (this.Veriler.GucMw < 300.0)
            {
                this.Veriler.DurumMesaji = "DUSUK GUC / BEKLEME";
            }
            else
            {
                this.Veriler.DurumMesaji = "NORMAL CALISMA";
            }
        }
    }
}