using Microsoft.EntityFrameworkCore;

namespace ASM5.Models
{
    public class ASM5Context : DbContext
    {
        public ASM5Context(DbContextOptions<ASM5Context> options) : base(options)
        {
        }

        public DbSet<Branch> Branches => Set<Branch>();
        public DbSet<GasCar> GasCars => Set<GasCar>();
        public DbSet<ElectricCar> ElectricCars => Set<ElectricCar>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Branch>(entity =>
            {
                entity.ToTable("Branch");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
                entity.Property(e => e.Country).HasColumnName("country").HasMaxLength(100).IsRequired();
            });

            modelBuilder.Entity<GasCar>(entity =>
            {
                entity.ToTable("GasCar");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.FuelEff).HasColumnName("fuel_eff");
                entity.Property(e => e.Model).HasColumnName("model").HasMaxLength(100).IsRequired();
                entity.Property(e => e.BranchId).HasColumnName("branch_id");
                entity.Property(e => e.Price).HasColumnName("price").HasColumnType("decimal(10,2)");
                entity.Property(e => e.ImageUrl).HasColumnName("ImageUrl").HasMaxLength(500);

                entity.HasOne(e => e.Branch)
                    .WithMany(b => b.GasCars)
                    .HasForeignKey(e => e.BranchId);
            });

            modelBuilder.Entity<ElectricCar>(entity =>
            {
                entity.ToTable("ElectricCar");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Battery).HasColumnName("battery");
                entity.Property(e => e.RangeKm).HasColumnName("range_km");
                entity.Property(e => e.Model).HasColumnName("model").HasMaxLength(100).IsRequired();
                entity.Property(e => e.BranchId).HasColumnName("branch_id");
                entity.Property(e => e.Price).HasColumnName("price").HasColumnType("decimal(10,2)");
                entity.Property(e => e.ImageUrl).HasColumnName("ImageUrl").HasMaxLength(500);

                entity.HasOne(e => e.Branch)
                    .WithMany(b => b.ElectricCars)
                    .HasForeignKey(e => e.BranchId);
            });
        }
    }
}
