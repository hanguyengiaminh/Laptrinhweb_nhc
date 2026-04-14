namespace ASM5.Models
{
    public class GasCar
    {
        public int Id { get; set; }
        public double FuelEff { get; set; }
        public string Model { get; set; } = string.Empty;
        public int BranchId { get; set; }
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }

        public Branch? Branch { get; set; }
    }
}
