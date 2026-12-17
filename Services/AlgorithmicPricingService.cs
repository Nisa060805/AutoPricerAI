using AutoPricerAI.Interfaces;
using AutoPricerAI.Models;

namespace AutoPricerAI.Services;

public class AlgorithmicPricingService : IPricingService
{
    public string ServiceName => "Algoritmik Değerleme";

    public Task<PriceEvaluation> EvaluateAsync(Vehicle vehicle)
    {
        int age = Math.Max(0, DateTime.Now.Year - vehicle.Year);
        decimal ageDepreciation = age * 0.05m;
        decimal kmDepreciation = (vehicle.Mileage / 10000m) * 0.02m;
        decimal totalDiscount = Math.Min(ageDepreciation + kmDepreciation, 0.70m);

        decimal estimated = Math.Round(vehicle.BasePrice * (1 - totalDiscount), 2);

        var evaluation = new PriceEvaluation
        {
            VehicleId = vehicle.Id,
            EstimatedPrice = estimated,
            Method = ServiceName,
            SummaryNote = $"Yaş ({age} yıl) ve KM ({vehicle.Mileage:N0}) yıpranmasıyla %{totalDiscount * 100:N1} düşüş uygulandı."
        };

        return Task.FromResult(evaluation);
    }
}
