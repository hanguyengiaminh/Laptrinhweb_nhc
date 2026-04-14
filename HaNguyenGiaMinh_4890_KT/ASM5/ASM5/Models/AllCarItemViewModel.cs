namespace ASM5.Models
{
    public class AllCarItemViewModel
    {
        public int Id { get; set; }
        public string Model { get; set; } = string.Empty;
        public int BranchId { get; set; }
        public string BranchName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }
        public string VehicleType { get; set; } = string.Empty;
    }
}
