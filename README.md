# AutoPricerAI

Fırat Üniversitesi Teknoloji Fakültesi Yazılım Mühendisliği **YMH219 - Nesne Tabanlı Programlama** dersi final projesi.

## Öğrenci ve Teslim Bilgileri
- **Öğrenci:** Nisanur Kırtepe (250541079)
- **Depo:** `Nisa060805/AutoPricerAI` (`main`)
- **Rapor:** `AutoPricer_AI_Final_Proje_Raporu_Nisanur_Kirtepe.docx` (7 bölümlük final raporu)

## Proje Özeti
İkinci el araç fiyatlama ve ilan yönetim sistemi. Katmanlı OOP yapısı, SQLite/EF Core veri erişimi, deterministik fiyatlama servisi (`AlgorithmicPricingService`) ve destekleyici Gemini AI entegrasyon kurgusunu içerir.

## Mimari ve Yapı
- `Models/`: Varlık sınıfları (`BaseEntity`, `Brand`, `Vehicle`, `PriceEvaluation`)
- `Interfaces/`: Servis sözleşmeleri (`IPricingService` vb.)
- `Data/`: EF Core / SQLite bağlamı (`AutoPricerContext`) ve seed verileri
- `Services/`: `AlgorithmicPricingService` ve iş mantığı
- `AutoPricerAI.slnx` / `AutoPricerAI.csproj`: Çözüm ve proje dosyaları
- `Program.cs`: Uygulama giriş noktası

## Veri Kalıcılığı ve Fiyatlama Notu
- `0 TL` sorununu önlemek için seed verilerine `Mileage` ve `BasePrice` alanları eklenmiştir.
- Kayıtların her açılışta silinmemesi için `EnsureDeleted()` satırı kapalı tutulmuştur.
- Ana hesaplama `AlgorithmicPricingService` ile deterministik yapılır; yapay zekâ destekleyici/açıklayıcı katman olarak konumlandırılır.

## Çalıştırma
- Windows üzerinde Visual Studio ile `AutoPricerAI.slnx` açılır, paketler geri yüklenir ve `Build / Start` ile çalıştırılır.
