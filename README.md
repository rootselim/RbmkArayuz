# RBMK-1000 Reaktör Simülasyonu (Prototip / Demo)

![C#](https://img.shields.io/badge/Dil-C%23-239120?style=flat-square)
![Platform](https://img.shields.io/badge/Platform-.NET%20WinForms-512BD4?style=flat-square)
![Mimari](https://img.shields.io/badge/Mimari-Katmanl%C4%B1%20OOP-0284C7?style=flat-square)
![Durum](https://img.shields.io/badge/Durum-Demo%20%2F%20Prototip-F59E0B?style=flat-square)

RBMK-1000 tipi nükleer reaktörlerin temel nötron kinetiği, pozitif boşluk (void) geri beslemesi, Ksenon-135 zehirlenmesi ve AZ-5 grafit uç etkisini gerçek zamanlı olarak modelleyen modüler bir C# / WinForms simülasyonudur.

## Projenin Amacı

Bu çalışma, **daha kapsamlı olarak planlanan gerçek zamanlı ana simülasyon projesine (C++ fizik çekirdeği, gömülü sistem/donanım entegrasyonu ve SCADA kontrol mimarisi) hazırlık amacıyla geliştirilmiş bir ön prototip (demo)** niteliğindedir.

Reaktör fiziği ve sayısal çözümleme üzerine yürütülen bağımsız çalışmaların ilk yazılımsal doğrulaması olarak tasarlanmıştır. Temel hedefleri şunlardır:

- Fizik hesaplamalarını kullanıcı arayüzünden tamamen ayırarak (`RbmkCekirdek` / `RbmkArayuz`) test edilebilir, katmanlı bir nesne yönelimli (OOP) mimari kurmak,
- 6-gruplu nokta reaktör kinetiği denklemlerinin 4. dereceden Runge-Kutta (RK4) yöntemiyle sayısal kararlılığını doğrulamak,
- RBMK tasarımına özgü kararsızlık mekanizmalarını (pozitif boşluk katsayısı, ksenon birikimi ve AZ-5 pozitif reaktivite sıçraması) görsel ve etkileşimli olarak gözlemlemek.

## Arayüz Görünümü

<!-- Programı çalıştırdıktan sonra ekran görüntüsünü docs/ekran-goruntusu.png olarak ekleyebilirsin -->
![RBMK-1000 Kontrol Odası](docs/ekran-goruntusu.png)

## Öne Çıkan Özellikler

- **Canlı Telemetri Kartları:** Termal güç (MW), nötron yoğunluğu ($\times 10^{13}\ \text{n/cm}^2\text{s}$), soğutma suyu sıcaklığı ve buhar boşluk oranı, içerideki kontrol çubuğu adedi (`0–211`), pozitif boşluk katsayısı ($\beta$ cinsinden) ve Ksenon-135 seviyesi.
- **Gerçek Zamanlı Grafik ve Çekirdek Kesiti:** Harici paket kullanmadan GDI+ (`DoubleBuffered`) ile çizilen canlı güç/sıcaklık grafiği, buhar kabarcığı animasyonu ve bor karbür + grafit uçlu hareketli kontrol çubuğu kesiti.
- **Operatör Kontrolleri:** Hassas çubuk adımlama (`-5`, `-1`, `+1`, `+5` ve kaydırıcı), soğutma pompası debi kontrolü, tek tıkla pompa arızası ve düşük güç test senaryoları.
- **AZ-5 Acil Durdurma ve Olay Günlüğü:** Tüm kontrol çubuklarını çekirdeğe indiren acil durdurma sistemi ve zaman damgalı sistem olay kaydı.

## Fiziksel ve Matematiksel Model

Simülasyon çekirdeği, U-235 için 6 gecikmeli nötron grubuna sahip **Nokta Reaktör Kinetiği Denklemlerini (PRKE)** çözer:

$$\frac{dP}{dt} = \frac{\rho(t) - \beta}{\Lambda} P(t) + \sum_{i=1}^{6} \lambda_i C_i(t)$$

$$\frac{dC_i}{dt} = \frac{\beta_i}{\Lambda} P(t) - \lambda_i C_i(t), \quad i = 1, \dots, 6$$

- **Sayısal Çözücü (`NotronKinetigi`):** Arayüz her `50 ms` (`dt = 0.05 s`) adımda bir güncellenir; çekirdek bu aralığı `20` alt adıma (`h = 0.0025 s`) bölerek 4. dereceden Runge-Kutta (RK4) entegrasyonu uygular.
- **Toplam Reaktivite ($\rho$):** Her adımda sisteme kayıtlı tüm `ReaktorBileseni` alt sınıflarının katkıları toplanır:
  - **Kontrol Çubukları (`KontrolCubuklari`):** `100 / 211` nominal konumdan sapmaya göre reaktivite üretir. AZ-5 tetiklendiğinde, dışarıdaki çubuk oranına bağlı olarak ilk `2.5` saniyede grafit uç kaynaklı pozitif sıçrama oluşturur.
  - **Soğutma ve Boşluk Geri Beslemesi (`SogutmaSistemi`):** Güç/debi oranına bağlı olarak soğutma suyu sıcaklığı ile buhar boşluk oranını günceller; içerideki çubuk sayısı azaldıkça pozitif boşluk katsayısı artar. Küçük bir negatif Doppler geri beslemesi içerir.
  - **Ksenon-135 Zehirlenmesi (`KsenonZehirlenmesi`):** İyot-135 bozunması ve Ksenon-135 nötron yakalama/bozunma dengesi üzerinden güç düşüşlerinde oluşan zehirlenme etkisini hesaplar.

### Model Varsayımları ve Basitleştirmeler

Bu proje bir ön prototip olduğu için aşağıdaki mühendislik basitleştirmeleri bilinçli olarak uygulanmıştır:

1. **Nokta Kinetiği Yaklaşımı:** Çekirdek içindeki uzamsal (3B) akı dağılımı yerine tek nokta (lumped) güç modeli kullanılmıştır.
2. **Hızlandırılmış Ksenon Zaman Ölçeği:** Gerçekte saatler süren I-135 (~6,6 saat) ve Xe-135 (~9,1 saat) dinamiklerinin demo sırasında 15–30 saniye içinde gözlemlenebilmesi için bozunma ve yanma sabitleri hızlandırılmıştır.
3. **Basitleştirilmiş Termohidrolik:** İki fazlı kanal basıncı ve türbin çevrimi yerine birinci dereceden gecikmeli ısı yükü/buharlaşma yaklaşımı kullanılmıştır.

## Yazılım Mimarisi

Çözüm (Solution), sorumluluk ayrımı gözetilerek iki bağımsız projeye bölünmüştür. `RbmkCekirdek` herhangi bir arayüz bağımlılığı taşımaz; doğrudan konsol, birim testi veya farklı bir arayüz katmanına bağlanabilir.

```text
RbmkSimulasyon/
├── RbmkCekirdek/                 # Fizik motoru ve OOP katmanı (Class Library)
│   ├── Arayuzler.cs              # IReaktiviteKaynagi, IAcilDurdurulabilir
│   ├── ReaktorSabitleri.cs       # Nominal değerler ve 6-grup nötron sabitleri
│   ├── ReaktorVerileri.cs        # Anlık durum ve telemetri modeli
│   ├── ReaktorBileseni.cs        # Soyut (abstract) temel bileşen sınıfı
│   ├── KontrolCubuklari.cs       # Çubuk hareketi ve AZ-5 grafit uç modeli
│   ├── SogutmaSistemi.cs         # Su sıcaklığı, buhar boşluğu ve void etkisi
│   ├── KsenonZehirlenmesi.cs     # I-135 / Xe-135 zehirlenme dinamiği
│   ├── NotronKinetigi.cs         # Alt adımlı RK4 kinetik çözücü
│   └── RbmkReaktor.cs            # Bileşenleri yöneten ana orkestratör
│
└── RbmkArayuz/                   # SCADA tarzı kontrol odası (WinForms)
    ├── GorselBilesenler.cs       # VeriKarti, CanliGrafikPaneli, CekirdekGorselPaneli
    └── Form1.cs                  # Operatör paneli, zamanlayıcı ve olay günlüğü
```

### Sınıf Diyagramı

```mermaid
classDiagram
    class IReaktiviteKaynagi {
        <<interface>>
        +string Ad
        +ReaktiviteHesapla(ReaktorVerileri) double
    }
    class IAcilDurdurulabilir {
        <<interface>>
        +bool Az5AktifMi
        +AcilDurdur(ReaktorVerileri) void
    }
    class ReaktorBileseni {
        <<abstract>>
        +string Ad
        +bool AktifMi
        +Guncelle(ReaktorVerileri, double) void
        +ReaktiviteHesapla(ReaktorVerileri)* double
    }
    class KontrolCubuklari
    class SogutmaSistemi
    class KsenonZehirlenmesi
    class NotronKinetigi {
        +AdimAt(ReaktorVerileri, double, double) void
    }
    class RbmkReaktor {
        +ReaktorVerileri Veriler
        +AdimAt(double) void
        +CubukAyarla(int) void
        +PompaAyarla(double) void
        +Az5Baslat() void
        +Sifirla() void
    }

    IReaktiviteKaynagi <|.. ReaktorBileseni
    ReaktorBileseni <|-- KontrolCubuklari
    ReaktorBileseni <|-- SogutmaSistemi
    ReaktorBileseni <|-- KsenonZehirlenmesi
    IAcilDurdurulabilir <|.. KontrolCubuklari
    RbmkReaktor --> ReaktorBileseni
    RbmkReaktor --> NotronKinetigi
```

## Kurulum ve Çalıştırma

### Gereksinimler
- Windows 10 / 11
- Visual Studio 2022 veya üzeri (`.NET Desktop Development` iş yükü)
- .NET 8.0 / 10.0 veya .NET Framework 4.7.2 (harici NuGet paketi gerektirmez)

### Adımlar
1. Depoyu klonlayın:
   ```bash
   git clone [https://github.com/kullanici-adi/RbmkSimulasyon.git](https://github.com/kullanici-adi/RbmkSimulasyon.git)
   ```
2. Çözüm dosyasını (`.sln`) Visual Studio ile açın.
3. `RbmkArayuz` projesinin **Başlangıç Projesi (Startup Project)** olarak ayarlı olduğundan emin olun.
4. `Ctrl + Shift + B` ile derleyin ve `F5` ile başlatın.

## Örnek Test Senaryoları

| Senaryo | Uygulama | Beklenen Gözlem |
| :--- | :--- | :--- |
| **1. Nominal Denge** | `BASLAT` butonuna basın, parametrelere dokunmayın. | Güç `3200 MW`, su sıcaklığı `280 °C`, ksenon `%100` seviyesinde sabit kalır. |
| **2. Pompa Arızası & Void Etkisi** | `Pompa Arızası (%30)` butonuna tıklayın. | Debi düşer, buhar boşluğu artar ve pozitif void katsayısı gücü hızla yukarı çeker. |
| **3. Ksenon Çukuru & AZ-5 Etkisi** | `Düşük Güç Testi` ile ksenonun yükselmesini izleyin, ardından çubukları `< 25` seviyesine çekip `AZ-5` butonuna basın. | Düşük çubuk marjında AZ-5 tetiklendiğinde ilk `2.5` saniyede grafit uç kaynaklı ani güç sıçraması gözlenir. |

## Yol Haritası (Ana Projeye Geçiş)

Bu demo üzerinde doğrulanan mimarinin bir sonraki aşamada aşağıdaki yapıya taşınması planlanmaktadır:

- [ ] Gerçek fiziksel zaman sabitleriyle (I-135 / Xe-135) çalışabilen hızlandırma çarpanı (`1x`, `60x`, `600x`)
- [ ] Çekirdek içi eksenel/radyal güç dağılımını yakalayan çok düğümlü (nodal / uzamsal) kinetik model
- [ ] Fizik motorunun deterministik gerçek zamanlı yürütme için C++ katmanına taşınması
- [ ] Donanım destekli (Hardware-in-the-Loop) kontrol paneli ve SCADA telemetri entegrasyonu
