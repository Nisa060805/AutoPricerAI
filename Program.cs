using AutoPricerAI.Data;
using AutoPricerAI.Interfaces;
using AutoPricerAI.Models;
using AutoPricerAI.Services;
using Microsoft.EntityFrameworkCore;

using var db = new AutoPricerContext();
db.Database.EnsureCreated();

while (true)
{
    Console.WriteLine("\n=== AutoPricer AI ===");
    Console.WriteLine("1 - Araç Ekle ve Fiyat Tahmin Et");
    Console.WriteLine("2 - Kayıtlı Araçları ve Tahminleri Listele");
    Console.WriteLine("3 - Araç Bilgisini Güncelle");
    Console.WriteLine("4 - Araç Sil");
    Console.WriteLine("0 - Çıkış");
    Console.Write("Seçiminiz: ");
    var choice = Console.ReadLine();

    try
    {
        if (choice == "0") break;
        if (choice == "1") await AddVehicleAsync(db);
        else if (choice == "2") ListVehicles(db);
        else if (choice == "3") await UpdateVehicleAsync(db);
        else if (choice == "4") DeleteVehicle(db);
        else Console.WriteLine("Geçersiz seçim.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Hata: {ex.Message}");
    }
}

static async Task AddVehicleAsync(AutoPricerContext db)
{
    Console.Write("Marka: ");
    var brandName = (Console.ReadLine() ?? "").Trim();
    if (string.IsNullOrWhiteSpace(brandName))
        throw new ArgumentException("Marka boş olamaz.");

    var brand = db.Brands.FirstOrDefault(b => b.Name.ToLower() == brandName.ToLower());
    if (brand == null)
    {
        brand = new Brand { Name = brandName };
        db.Brands.Add(brand);
        db.SaveChanges();
    }

    Console.Write("Model: ");
    var model = (Console.ReadLine() ?? "").Trim();
    Console.Write("Yıl: ");
    int year = int.Parse(Console.ReadLine() ?? "0");
    Console.Write("KM: ");
    int mileage = int.Parse(Console.ReadLine() ?? "0");
    Console.Write("Yakıt Tipi (Benzin/Dizel/Hibrit/Elektrik): ");
    var fuel = (Console.ReadLine() ?? "Benzin").Trim();
    Console.Write("Vites (Otomatik/Manuel): ");
    var transmission = (Console.ReadLine() ?? "Otomatik").Trim();
    Console.Write("Baz Fiyat (TL): ");
    decimal basePrice = decimal.Parse(Console.ReadLine() ?? "0");

    var vehicle = new Vehicle
    {
        BrandId = brand.Id,
        Brand = brand,
        Model = model,
        Year = year,
        Mileage = mileage,
        FuelType = string.IsNullOrWhiteSpace(fuel) ? "Benzin" : fuel,
        Transmission = string.IsNullOrWhiteSpace(transmission) ? "Otomatik" : transmission,
        BasePrice = basePrice
    };

    db.Vehicles.Add(vehicle);
    db.SaveChanges();

    Console.WriteLine("Değerleme yöntemi: 1- Algoritmik | 2- Google Gemini AI");
    Console.Write("Seçim: ");
    var methodChoice = Console.ReadLine();

    IPricingService service = methodChoice == "2"
        ? new GeminiPricingService()
        : new AlgorithmicPricingService();

    PriceEvaluation eval;
    try
    {
        eval = await service.EvaluateAsync(vehicle);
    }
    catch (Exception ex) when (service is GeminiPricingService)
    {
        Console.WriteLine($"AI servisi kullanılamadı ({ex.Message}). Algoritmik tahmine geçiliyor...");
        eval = await new AlgorithmicPricingService().EvaluateAsync(vehicle);
    }

    db.PriceEvaluations.Add(eval);
    db.SaveChanges();

    Console.WriteLine($"Kaydedildi -> Tahmini Fiyat: {eval.EstimatedPrice:N2} TL ({eval.Method})");
    Console.WriteLine($"Not: {eval.SummaryNote}");
}

static void ListVehicles(AutoPricerContext db)
{
    var vehicles = db.Vehicles
        .Include(v => v.Brand)
        .Include(v => v.Evaluations)
        .ToList();

    if (vehicles.Count == 0)
    {
        Console.WriteLine("Kayıtlı araç bulunmuyor.");
        return;
    }

    foreach (var v in vehicles)
    {
        var lastEval = v.Evaluations.OrderByDescending(e => e.CreatedAt).FirstOrDefault();
        Console.WriteLine($"[{v.Id}] {v.Brand?.Name} {v.Model} ({v.Year}) | {v.Mileage:N0} km | {v.FuelType}/{v.Transmission} | Baz: {v.BasePrice:N0} TL");
        if (lastEval != null)
            Console.WriteLine($"    -> Son Tahmin: {lastEval.EstimatedPrice:N2} TL ({lastEval.Method}) - {lastEval.SummaryNote}");
    }
}

static async Task UpdateVehicleAsync(AutoPricerContext db)
{
    ListVehicles(db);
    Console.Write("Güncellenecek araç ID: ");
    int id = int.Parse(Console.ReadLine() ?? "0");
    var vehicle = db.Vehicles.Include(v => v.Brand).FirstOrDefault(v => v.Id == id);
    if (vehicle == null)
    {
        Console.WriteLine("Araç bulunamadı.");
        return;
    }

    Console.Write($"Yeni KM (Mevcut {vehicle.Mileage}): ");
    var kmInput = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(kmInput)) vehicle.Mileage = int.Parse(kmInput);

    Console.Write($"Yeni Baz Fiyat (Mevcut {vehicle.BasePrice}): ");
    var priceInput = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(priceInput)) vehicle.BasePrice = decimal.Parse(priceInput);

    var eval = await new AlgorithmicPricingService().EvaluateAsync(vehicle);
    db.PriceEvaluations.Add(eval);
    db.SaveChanges();

    Console.WriteLine($"Güncellendi. Yeni Tahmini Fiyat: {eval.EstimatedPrice:N2} TL");
}

static void DeleteVehicle(AutoPricerContext db)
{
    ListVehicles(db);
    Console.Write("Silinecek araç ID: ");
    int id = int.Parse(Console.ReadLine() ?? "0");
    var vehicle = db.Vehicles.Find(id);
    if (vehicle == null)
    {
        Console.WriteLine("Araç bulunamadı.");
        return;
    }

    db.Vehicles.Remove(vehicle);
    db.SaveChanges();
    Console.WriteLine("Araç ve bağlı fiyat geçmişi silindi.");
}
