namespace ASM5.Models
{
    public class CarCreateViewModel
    {
        public string VehicleType { get; set; } = "GasCar";
        public string Model { get; set; } = string.Empty;
        public int BranchId { get; set; }
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }

        public double? FuelEff { get; set; }
        public double? Battery { get; set; }
        public int? RangeKm { get; set; }
    }
}
