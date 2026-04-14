using HaNguyenGiaMinh_4890_13.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HaNguyenGiaMinh_4890_13.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<IdentityUser>(options)
{
    public DbSet<InventoryProduct> InventoryProducts => Set<InventoryProduct>();
    public DbSet<UploadedDocument> UploadedDocuments => Set<UploadedDocument>();
    public DbSet<EmployeeProfile> EmployeeProfiles => Set<EmployeeProfile>();
    public DbSet<EmploymentContract> EmploymentContracts => Set<EmploymentContract>();
    public DbSet<PayrollRecord> PayrollRecords => Set<PayrollRecord>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<InventoryProduct>(entity =>
        {
            entity.ToTable("InventoryProducts");
            entity.HasKey(product => product.Id);
            entity.Property(product => product.Code).IsRequired().HasMaxLength(30);
            entity.Property(product => product.Name).IsRequired().HasMaxLength(200);
            entity.Property(product => product.Category).IsRequired().HasMaxLength(120);
            entity.Property(product => product.UnitPrice).HasPrecision(18, 2);
            entity.HasIndex(product => product.Code).IsUnique();
        });

        builder.Entity<UploadedDocument>(entity =>
        {
            entity.ToTable("UploadedDocuments");
            entity.HasKey(document => document.Id);
            entity.Property(document => document.OriginalFileName).IsRequired().HasMaxLength(255);
            entity.Property(document => document.Extension).IsRequired().HasMaxLength(20);
            entity.Property(document => document.ContentType).IsRequired().HasMaxLength(150);
            entity.Property(document => document.Content).IsRequired();
            entity.Property(document => document.UploadedByUserId).HasMaxLength(450);
            entity.Property(document => document.UploadedByUserName).HasMaxLength(256);
        });

        builder.Entity<EmployeeProfile>(entity =>
        {
            entity.ToTable("EmployeeProfiles");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.EmployeeCode).IsRequired().HasMaxLength(30);
            entity.Property(item => item.FullName).IsRequired().HasMaxLength(150);
            entity.Property(item => item.Department).IsRequired().HasMaxLength(120);
            entity.Property(item => item.Position).IsRequired().HasMaxLength(120);
            entity.Property(item => item.PhoneNumber).HasMaxLength(20);
            entity.Property(item => item.Email).HasMaxLength(150);
            entity.Property(item => item.Address).HasMaxLength(250);
            entity.Property(item => item.Status).HasMaxLength(50);
            entity.Property(item => item.BaseSalary).HasPrecision(18, 2);
            entity.HasIndex(item => item.EmployeeCode).IsUnique();
        });

        builder.Entity<EmploymentContract>(entity =>
        {
            entity.ToTable("EmploymentContracts");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.ContractCode).IsRequired().HasMaxLength(30);
            entity.Property(item => item.EmployeeCode).IsRequired().HasMaxLength(30);
            entity.Property(item => item.EmployeeName).IsRequired().HasMaxLength(150);
            entity.Property(item => item.ContractType).IsRequired().HasMaxLength(80);
            entity.Property(item => item.Status).HasMaxLength(50);
            entity.Property(item => item.Notes).HasMaxLength(300);
            entity.Property(item => item.Salary).HasPrecision(18, 2);
            entity.Property(item => item.Allowance).HasPrecision(18, 2);
            entity.HasIndex(item => item.ContractCode).IsUnique();
        });

        builder.Entity<PayrollRecord>(entity =>
        {
            entity.ToTable("PayrollRecords");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.PayrollPeriod).IsRequired().HasMaxLength(20);
            entity.Property(item => item.EmployeeCode).IsRequired().HasMaxLength(30);
            entity.Property(item => item.EmployeeName).IsRequired().HasMaxLength(150);
            entity.Property(item => item.Status).HasMaxLength(50);
            entity.Property(item => item.WorkingDays).HasPrecision(5, 2);
            entity.Property(item => item.OvertimeHours).HasPrecision(6, 2);
            entity.Property(item => item.Bonus).HasPrecision(18, 2);
            entity.Property(item => item.Deduction).HasPrecision(18, 2);
            entity.Property(item => item.NetAmount).HasPrecision(18, 2);
        });
    }
}
