using System.Text;
using System.Text.Json;
using AutoPricerAI.Interfaces;
using AutoPricerAI.Models;

namespace AutoPricerAI.Services;

public class GeminiPricingService : IPricingService
{
    private readonly HttpClient _httpClient = new();
    private readonly string? _apiKey;

    public string ServiceName => "Google Gemini AI";

    public GeminiPricingService()
    {
        _apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
    }

    public async Task<PriceEvaluation> EvaluateAsync(Vehicle vehicle)
    {
        if (string.IsNullOrWhiteSpace(_apiKey))
            throw new InvalidOperationException("GEMINI_API_KEY ortam değişkeni tanımlı değil.");

        string brandName = vehicle.Brand?.Name ?? "Bilinmeyen Marka";
        string prompt = $"Türkiye 2. el araç piyasası için kısa bir değerlendirme yap. " +
                        $"Araç: {brandName} {vehicle.Model}, {vehicle.Year} model, {vehicle.Mileage} km, " +
                        $"{vehicle.FuelType}, {vehicle.Transmission}, Baz Fiyat: {vehicle.BasePrice:N0} TL. " +
                        $"2 cümlelik Türkçe yorum yaz ve en sona tahmini fiyat aralığını ekle.";

        var payload = new
        {
            contents = new[]
            {
                new { parts = new[] { new { text = prompt } } }
            }
        };

        string url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.0-flash:generateContent?key={_apiKey}";
        using var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
        using var response = await _httpClient.PostAsync(url, content);

        response.EnsureSuccessStatusCode();
        string json = await response.Content.ReadAsStringAsync();

        using var doc = JsonDocument.Parse(json);
        string aiText = doc.RootElement
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text")
            .GetString() ?? "AI yanıtı alınamadı.";

        var fallback = await new AlgorithmicPricingService().EvaluateAsync(vehicle);

        return new PriceEvaluation
        {
            VehicleId = vehicle.Id,
            EstimatedPrice = fallback.EstimatedPrice,
            Method = ServiceName,
            SummaryNote = aiText.Trim()
        };
    }
}
