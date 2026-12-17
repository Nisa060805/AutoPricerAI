# AutoPricer AI

Nesne Tabanlı Programlama (OOP) dönem projesi kapsamında geliştirilmiş; katmanlı mimari, ilişkili SQLite veritabanı (Entity Framework Core) ve Google Gemini AI entegrasyonuna sahip C# (.NET 10) uygulamasıdır.

## Özellikler
- Tam CRUD İşlemleri (Ekle, Listele, Güncelle, Sil)
- İlişkili Veritabanı: Brands (1) -> (N) Vehicles (1) -> (N) PriceEvaluations
- Yapay Zeka & Algoritmik Değerleme (IPricingService arayüzü üzerinden)
- Güvenlik: API anahtarı GEMINI_API_KEY ortam değişkeninden okunur

## Kullanılan Teknolojiler
- C#, .NET 10
- SQLite, Entity Framework Core
- Google Gemini API (HttpClient)
- Git & GitHub

## Proje Mimarisi
- Models/: BaseEntity, Brand, Vehicle, PriceEvaluation
- Interfaces/: IPricingService
- Services/: AlgorithmicPricingService, GeminiPricingService
- Data/: AutoPricerContext
- Program.cs: Konsol menüsü ve uygulama akışı

## Kurulum ve Çalıştırma
1. git clone [https://github.com/Nisa060805/AutoPricerAI.git](https://github.com/Nisa060805/AutoPricerAI.git)
2. cd AutoPricerAI
3. dotnet restore
4. dotnet run

*(Opsiyonel) Google Gemini AI için:*
export GEMINI_API_KEY="BURAYA_API_ANAHTARINIZ" && dotnet run
