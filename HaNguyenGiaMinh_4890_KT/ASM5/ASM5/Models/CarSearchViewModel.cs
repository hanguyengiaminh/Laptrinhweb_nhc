namespace ASM5.Models
{
    public class CarSearchViewModel
    {
        public int? BranchId { get; set; }
        public string? VehicleType { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public List<AllCarItemViewModel> Results { get; set; } = new();
        public bool HasSearched { get; set; }
    }
}
