namespace AutoPricerAI.Models;

public class PriceEvaluation : BaseEntity
{
    public int VehicleId { get; set; }
    public Vehicle? Vehicle { get; set; }

    public decimal EstimatedPrice { get; set; }
    public string Method { get; set; } = "Algorithmic";
    public string SummaryNote { get; set; } = string.Empty;
}
