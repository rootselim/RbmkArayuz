using System;
using System.Drawing;
using System.Windows.Forms;
using RbmkCekirdek;

namespace RbmkArayuz
{
    public partial class Form1 : Form
    {
        private const double AdimDt = 0.05; // 50 ms

        private readonly RbmkReaktor _reaktor;
        private readonly System.Windows.Forms.Timer _zamanlayici;

        private bool _arayuzGuncelleniyor;
        private string _sonDurum;

        // Ust bar
        private Label _sureLabel;
        private Label _durumRozeti;

        // 6 ana telemetri karti
        private VeriKarti _gucKarti;
        private VeriKarti _notronKarti;
        private VeriKarti _suKarti;
        private VeriKarti _cubukKarti;
        private VeriKarti _voidKarti;
        private VeriKarti _ksenonKarti;

        // Orta gorsel paneller
        private CanliGrafikPaneli _grafikPaneli;
        private CekirdekGorselPaneli _cekirdekPaneli;

        // Alt operator kontrolleri
        private TrackBar _cubukKaydirici;
        private Label _cubukDegerLabel;
        private TrackBar _pompaKaydirici;
        private Label _pompaDegerLabel;
        private Button _baslatBtn;
        private Button _az5Btn;
        private ListBox _olayGunlugu;

        public Form1()
        {
            InitializeComponent();

            this._reaktor = new RbmkReaktor();
            this._sonDurum = "";

            ArayuzuKur();

            this._zamanlayici = new System.Windows.Forms.Timer();
            this._zamanlayici.Interval = (int)(AdimDt * 1000);
            this._zamanlayici.Tick += Zamanlayici_Tick;

            _grafikPaneli.Temizle(_reaktor.Veriler.GucMw, _reaktor.Veriler.SogutmaSuyuSicakligi);
            EkraniGuncelle();
            LogEkle("Sistem nominal dengede hazir (3200 MW).");
        }

        private void ArayuzuKur()
        {
            this.Text = "RBMK-1000 Reaktor Kontrol Odasi";
            this.ClientSize = new Size(1220, 740);
            this.BackColor = Color.FromArgb(15, 20, 27);
            this.ForeColor = Color.FromArgb(241, 245, 249);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            // --- UST BASLIK BARI ---
            Panel ustBar = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(1220, 52),
                BackColor = Color.FromArgb(22, 28, 38)
            };

            Label baslikLbl = new Label
            {
                Text = "RBMK-1000 KONTROL ODASI  //  UNITE 4",
                Font = new Font("Segoe UI", 12.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(241, 245, 249),
                Location = new Point(18, 14),
                AutoSize = true
            };

            _sureLabel = new Label
            {
                Text = "SURE: 00:00.0",
                Font = new Font("Consolas", 10.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(148, 163, 184),
                Location = new Point(770, 17),
                AutoSize = true
            };

            _durumRozeti = new Label
            {
                Text = "NORMAL CALISMA",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(22, 163, 74),
                Location = new Point(925, 11),
                Size = new Size(275, 30),
                TextAlign = ContentAlignment.MiddleCenter
            };

            ustBar.Controls.AddRange(new Control[] { baslikLbl, _sureLabel, _durumRozeti });
            this.Controls.Add(ustBar);

            // --- 6 TELEMETRI KARTI ---
            int kartW = 188;
            int kartH = 102;
            int aralik = 12;
            int baslangicX = 16;
            int kartY = 66;

            _gucKarti = KartOlustur("TERMAL GUC", baslangicX + (kartW + aralik) * 0, kartY, kartW, kartH);
            _notronKarti = KartOlustur("NOTRON YOGUNLUGU", baslangicX + (kartW + aralik) * 1, kartY, kartW, kartH);
            _suKarti = KartOlustur("SOGUTMA SUYU", baslangicX + (kartW + aralik) * 2, kartY, kartW, kartH);
            _cubukKarti = KartOlustur("KONTROL CUBUKLARI", baslangicX + (kartW + aralik) * 3, kartY, kartW, kartH);
            _voidKarti = KartOlustur("POZITIF VOID KATS.", baslangicX + (kartW + aralik) * 4, kartY, kartW, kartH);
            _ksenonKarti = KartOlustur("KSENON-135", baslangicX + (kartW + aralik) * 5, kartY, kartW, kartH);

            this.Controls.AddRange(new Control[]
            {
                _gucKarti, _notronKarti, _suKarti, _cubukKarti, _voidKarti, _ksenonKarti
            });

            // --- ORTA GORSEL ALAN ---
            _grafikPaneli = new CanliGrafikPaneli
            {
                Location = new Point(16, 182),
                Size = new Size(760, 336)
            };

            _cekirdekPaneli = new CekirdekGorselPaneli
            {
                Location = new Point(788, 182),
                Size = new Size(416, 336)
            };

            this.Controls.Add(_grafikPaneli);
            this.Controls.Add(_cekirdekPaneli);

            // --- ALT OPERATOR KONSOLU ---
            Panel altPanel = new Panel
            {
                Location = new Point(16, 530),
                Size = new Size(1188, 194),
                BackColor = Color.FromArgb(22, 28, 38)
            };

            // 1. Sutun: Kontrol Cubuklari
            Label cubukBaslik = new Label
            {
                Text = "KONTROL CUBUGU AYARI (0 - 211)",
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(148, 163, 184),
                Location = new Point(16, 14),
                AutoSize = true
            };

            _cubukDegerLabel = new Label
            {
                Text = "Hedef: 100 / 211",
                Font = new Font("Consolas", 10f, FontStyle.Bold),
                ForeColor = Color.FromArgb(241, 245, 249),
                Location = new Point(16, 36),
                AutoSize = true
            };

            _cubukKaydirici = new TrackBar
            {
                Location = new Point(12, 60),
                Size = new Size(275, 42),
                Minimum = 0,
                Maximum = ReaktorSabitleri.ToplamCubukSayisi,
                Value = ReaktorSabitleri.NominalCubukSayisi,
                TickFrequency = 25
            };
            _cubukKaydirici.ValueChanged += CubukKaydirici_ValueChanged;

            Button cubukAzalt5 = KucukButon("-5", 16, 112, 60);
            Button cubukAzalt1 = KucukButon("-1", 82, 112, 60);
            Button cubukArtir1 = KucukButon("+1", 150, 112, 60);
            Button cubukArtir5 = KucukButon("+5", 216, 112, 60);

            cubukAzalt5.Click += (s, e) => CubukKaydir(-5);
            cubukAzalt1.Click += (s, e) => CubukKaydir(-1);
            cubukArtir1.Click += (s, e) => CubukKaydir(1);
            cubukArtir5.Click += (s, e) => CubukKaydir(5);

            // 2. Sutun: Sogutma Pompasi
            Label pompaBaslik = new Label
            {
                Text = "SOGUTMA POMPASI DEBISI",
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(148, 163, 184),
                Location = new Point(320, 14),
                AutoSize = true
            };

            _pompaDegerLabel = new Label
            {
                Text = "Debi: %100",
                Font = new Font("Consolas", 10f, FontStyle.Bold),
                ForeColor = Color.FromArgb(56, 189, 248),
                Location = new Point(320, 36),
                AutoSize = true
            };

            _pompaKaydirici = new TrackBar
            {
                Location = new Point(316, 60),
                Size = new Size(255, 42),
                Minimum = 15,
                Maximum = 120,
                Value = 100,
                TickFrequency = 15
            };
            _pompaKaydirici.ValueChanged += PompaKaydirici_ValueChanged;

            Button pompaArizaBtn = IslemButonu("Pompa Arizasi (%30)", 320, 112, 142, 34, Color.FromArgb(180, 83, 9));
            pompaArizaBtn.Click += (s, e) =>
            {
                _pompaKaydirici.Value = 30;
                LogEkle("Sogutma pompasi debisi %30 seviyesine dustu!");
            };

            Button ksenonTestBtn = IslemButonu("Dusuk Guc Testi", 468, 112, 122, 34, Color.FromArgb(107, 33, 168));
            ksenonTestBtn.Click += (s, e) =>
            {
                _cubukKaydirici.Value = 148;
                LogEkle("Dusuk guc rejimi: Ksenon birikimi izleniyor.");
            };

            // 3. Sutun: Baslat / Sifirla / AZ-5
            _baslatBtn = IslemButonu("BASLAT", 622, 18, 126, 44, Color.FromArgb(22, 163, 74));
            _baslatBtn.Click += BaslatBtn_Click;

            Button sifirlaBtn = IslemButonu("SIFIRLA", 756, 18, 110, 44, Color.FromArgb(51, 65, 85));
            sifirlaBtn.Click += SifirlaBtn_Click;

            _az5Btn = IslemButonu("AZ-5  (ACIL DURDURMA)", 622, 74, 244, 72, Color.FromArgb(185, 28, 28));
            _az5Btn.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            _az5Btn.Click += Az5Btn_Click;

            // 4. Sutun: Olay Gunlugu
            Label logBaslik = new Label
            {
                Text = "SISTEM OLAY GUNLUGU",
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(148, 163, 184),
                Location = new Point(892, 14),
                AutoSize = true
            };

            _olayGunlugu = new ListBox
            {
                Location = new Point(892, 36),
                Size = new Size(280, 140),
                BackColor = Color.FromArgb(15, 20, 27),
                ForeColor = Color.FromArgb(203, 213, 225),
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Consolas", 8.2f)
            };

            altPanel.Controls.AddRange(new Control[]
            {
                cubukBaslik, _cubukDegerLabel, _cubukKaydirici,
                cubukAzalt5, cubukAzalt1, cubukArtir1, cubukArtir5,
                pompaBaslik, _pompaDegerLabel, _pompaKaydirici,
                pompaArizaBtn, ksenonTestBtn,
                _baslatBtn, sifirlaBtn, _az5Btn,
                logBaslik, _olayGunlugu
            });

            this.Controls.Add(altPanel);
        }

        private VeriKarti KartOlustur(string baslik, int x, int y, int w, int h)
        {
            return new VeriKarti
            {
                Baslik = baslik,
                Location = new Point(x, y),
                Size = new Size(w, h)
            };
        }

        private Button KucukButon(string metin, int x, int y, int w)
        {
            return IslemButonu(metin, x, y, w, 34, Color.FromArgb(40, 51, 68));
        }

        private Button IslemButonu(string metin, int x, int y, int w, int h, Color arkaRenk)
        {
            Button btn = new Button
            {
                Text = metin,
                Location = new Point(x, y),
                Size = new Size(w, h),
                BackColor = arkaRenk,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void CubukKaydir(int fark)
        {
            int yeni = _cubukKaydirici.Value + fark;
            if (yeni < _cubukKaydirici.Minimum) yeni = _cubukKaydirici.Minimum;
            if (yeni > _cubukKaydirici.Maximum) yeni = _cubukKaydirici.Maximum;
            _cubukKaydirici.Value = yeni;
        }

        private void CubukKaydirici_ValueChanged(object sender, EventArgs e)
        {
            if (_arayuzGuncelleniyor) return;

            _reaktor.CubukAyarla(_cubukKaydirici.Value);
            _cubukDegerLabel.Text = string.Format("Hedef: {0} / {1}", _cubukKaydirici.Value, ReaktorSabitleri.ToplamCubukSayisi);
        }

        private void PompaKaydirici_ValueChanged(object sender, EventArgs e)
        {
            if (_arayuzGuncelleniyor) return;

            _reaktor.PompaAyarla(_pompaKaydirici.Value);
            _pompaDegerLabel.Text = string.Format("Debi: %{0}", _pompaKaydirici.Value);
        }

        private void BaslatBtn_Click(object sender, EventArgs e)
        {
            if (_zamanlayici.Enabled)
            {
                _zamanlayici.Stop();
                _baslatBtn.Text = "BASLAT";
                _baslatBtn.BackColor = Color.FromArgb(22, 163, 74);
                LogEkle("Simulasyon duraklatildi.");
            }
            else
            {
                _zamanlayici.Start();
                _baslatBtn.Text = "DURDUR";
                _baslatBtn.BackColor = Color.FromArgb(217, 119, 6);
                LogEkle("Simulasyon baslatildi.");
            }
        }

        private void Az5Btn_Click(object sender, EventArgs e)
        {
            if (_reaktor.Veriler.Az5Aktif) return;

            _reaktor.Az5Baslat();
            _arayuzGuncelleniyor = true;
            _cubukKaydirici.Value = ReaktorSabitleri.ToplamCubukSayisi;
            _cubukDegerLabel.Text = "Hedef: 211 / 211 (AZ-5)";
            _arayuzGuncelleniyor = false;

            LogEkle("AZ-5 TETIKLENDI! Tum cubuklar indiriliyor.");
            EkraniGuncelle();
        }

        private void SifirlaBtn_Click(object sender, EventArgs e)
        {
            _zamanlayici.Stop();
            _baslatBtn.Text = "BASLAT";
            _baslatBtn.BackColor = Color.FromArgb(22, 163, 74);

            _reaktor.Sifirla();
            _sonDurum = "";

            _arayuzGuncelleniyor = true;
            _cubukKaydirici.Value = ReaktorSabitleri.NominalCubukSayisi;
            _cubukDegerLabel.Text = "Hedef: 100 / 211";
            _pompaKaydirici.Value = 100;
            _pompaDegerLabel.Text = "Debi: %100";
            _arayuzGuncelleniyor = false;

            _olayGunlugu.Items.Clear();
            _grafikPaneli.Temizle(_reaktor.Veriler.GucMw, _reaktor.Veriler.SogutmaSuyuSicakligi);
            EkraniGuncelle();
            LogEkle("Reaktor nominal degerlere sifirlandi.");
        }

        private void Zamanlayici_Tick(object sender, EventArgs e)
        {
            _reaktor.AdimAt(AdimDt);
            _grafikPaneli.VeriEkle(_reaktor.Veriler.GucMw, _reaktor.Veriler.SogutmaSuyuSicakligi);
            EkraniGuncelle();

            if (_reaktor.Veriler.CekirdekHasarli)
            {
                _zamanlayici.Stop();
                _baslatBtn.Text = "BASLAT";
                _baslatBtn.BackColor = Color.FromArgb(22, 163, 74);
            }
        }

        private void EkraniGuncelle()
        {
            ReaktorVerileri v = _reaktor.Veriler;

            int dk = (int)(v.Zaman / 60.0);
            double sn = v.Zaman % 60.0;
            _sureLabel.Text = string.Format("SURE: {0:00}:{1:00.0}", dk, sn);

            // Durum rozeti
            _durumRozeti.Text = v.DurumMesaji;
            if (v.CekirdekHasarli || v.Az5Aktif)
            {
                _durumRozeti.BackColor = Color.FromArgb(185, 28, 28);
            }
            else if (v.DurumMesaji.StartsWith("TEHLIKE"))
            {
                _durumRozeti.BackColor = Color.FromArgb(220, 38, 38);
            }
            else if (v.DurumMesaji.StartsWith("UYARI"))
            {
                _durumRozeti.BackColor = Color.FromArgb(217, 119, 6);
            }
            else
            {
                _durumRozeti.BackColor = Color.FromArgb(22, 163, 74);
            }

            if (v.DurumMesaji != _sonDurum)
            {
                _sonDurum = v.DurumMesaji;
                if (v.Zaman > 0.1)
                {
                    LogEkle("Durum: " + v.DurumMesaji);
                }
            }

            // 1. Termal Guc
            Color gucRenk = v.GucMw > 4500.0
                ? Color.FromArgb(239, 68, 68)
                : (v.GucMw > 3600.0 ? Color.FromArgb(245, 158, 11) : Color.FromArgb(34, 197, 94));
            _gucKarti.DegerGuncelle(
                string.Format("{0:0.0} MW", v.GucMw),
                string.Format("Nominalin %{0:0.0}", (v.GucMw / ReaktorSabitleri.NominalGucMw) * 100.0),
                v.GucMw / 6400.0,
                gucRenk
            );

            // 2. Notron Yogunlugu
            _notronKarti.DegerGuncelle(
                string.Format("{0:0.00} x10¹³", v.NotronYogunlugu),
                string.Format("Reaktivite: {0:+0;-0;0} pcm", v.NetReaktivitePcm),
                v.NotronYogunlugu / 5.0,
                Color.FromArgb(56, 189, 248)
            );

            // 3. Sogutma Suyu Sicakligi
            Color suRenk = v.SogutmaSuyuSicakligi > 305.0
                ? Color.FromArgb(239, 68, 68)
                : (v.SogutmaSuyuSicakligi > 290.0 ? Color.FromArgb(245, 158, 11) : Color.FromArgb(56, 189, 248));
            _suKarti.DegerGuncelle(
                string.Format("{0:0.0} °C", v.SogutmaSuyuSicakligi),
                string.Format("Buhar: %{0:0.0}  |  Debi: %{1:0}", v.BuharBoslukOrani * 100.0, v.PompaDebisi),
                (v.SogutmaSuyuSicakligi - 200.0) / 200.0,
                suRenk
            );

            // 4. Kontrol Cubuklari
            Color cubukRenk = v.IceridekiCubukSayisi < 30.0
                ? Color.FromArgb(239, 68, 68)
                : Color.FromArgb(203, 213, 225);
            _cubukKarti.DegerGuncelle(
                string.Format("{0} / {1}", v.IceridekiCubukTamSayi, v.ToplamCubukSayisi),
                string.Format("Iceride (%{0:0.0})", (v.IceridekiCubukSayisi / v.ToplamCubukSayisi) * 100.0),
                v.IceridekiCubukSayisi / v.ToplamCubukSayisi,
                cubukRenk
            );

            // 5. Pozitif Void Katsayisi
            Color voidRenk = v.VoidReaktivitesiPcm > 150.0
                ? Color.FromArgb(239, 68, 68)
                : Color.FromArgb(245, 158, 11);
            _voidKarti.DegerGuncelle(
                string.Format("+{0:0.00} β", v.PozitifBoslukKatsayisi),
                string.Format("Etki: {0:+0;-0;0} pcm", v.VoidReaktivitesiPcm),
                v.PozitifBoslukKatsayisi / 5.5,
                voidRenk
            );

            // 6. Ksenon Zehirlenmesi
            Color ksenonRenk = v.KsenonMiktari > 1.35
                ? Color.FromArgb(192, 132, 252)
                : Color.FromArgb(168, 85, 247);
            _ksenonKarti.DegerGuncelle(
                string.Format("%{0:0.0}", v.KsenonMiktari * 100.0),
                string.Format("Etki: {0:+0;-0;0} pcm", v.KsenonReaktivitesiPcm),
                v.KsenonMiktari / 2.2,
                ksenonRenk
            );

            _cekirdekPaneli.Guncelle(v);
        }

        private void LogEkle(string mesaj)
        {
            int dk = (int)(_reaktor.Veriler.Zaman / 60.0);
            double sn = _reaktor.Veriler.Zaman % 60.0;
            string satir = string.Format("[{0:00}:{1:00}] {2}", dk, (int)sn, mesaj);

            _olayGunlugu.Items.Insert(0, satir);
            if (_olayGunlugu.Items.Count > 30)
            {
                _olayGunlugu.Items.RemoveAt(_olayGunlugu.Items.Count - 1);
            }
        }
    }
}