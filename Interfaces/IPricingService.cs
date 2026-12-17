using AutoPricerAI.Models;

namespace AutoPricerAI.Interfaces;

public interface IPricingService
{
    string ServiceName { get; }
    Task<PriceEvaluation> EvaluateAsync(Vehicle vehicle);
}
