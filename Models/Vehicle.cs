namespace AutoPricerAI.Models;

public class Vehicle : BaseEntity
{
    private int _year;
    private int _mileage;

    public int BrandId { get; set; }
    public Brand? Brand { get; set; }

    public string Model { get; set; } = string.Empty;

    public int Year
    {
        get => _year;
        set
        {
            if (value < 1950 || value > DateTime.Now.Year + 1)
                throw new ArgumentOutOfRangeException(nameof(Year), "Geçerli bir model yılı giriniz.");
            _year = value;
        }
    }

    public int Mileage
    {
        get => _mileage;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(Mileage), "Kilometre negatif olamaz.");
            _mileage = value;
        }
    }

    public string FuelType { get; set; } = "Benzin";
    public string Transmission { get; set; } = "Otomatik";
    public decimal BasePrice { get; set; }

    public List<PriceEvaluation> Evaluations { get; set; } = new();
}
