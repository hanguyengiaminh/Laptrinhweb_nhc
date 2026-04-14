namespace ASM5.Models
{
    public class ElectricCar
    {
        public int Id { get; set; }
        public double Battery { get; set; }
        public int RangeKm { get; set; }
        public string Model { get; set; } = string.Empty;
        public int BranchId { get; set; }
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }

        public Branch? Branch { get; set; }
    }
}
