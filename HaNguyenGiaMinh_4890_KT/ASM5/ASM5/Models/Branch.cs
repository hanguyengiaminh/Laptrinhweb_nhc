namespace ASM5.Models
{
    public class Branch
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;

        public ICollection<GasCar> GasCars { get; set; } = new List<GasCar>();
        public ICollection<ElectricCar> ElectricCars { get; set; } = new List<ElectricCar>();
    }
}
