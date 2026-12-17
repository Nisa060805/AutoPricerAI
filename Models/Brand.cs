namespace AutoPricerAI.Models;

public class Brand : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public List<Vehicle> Vehicles { get; set; } = new();
}
