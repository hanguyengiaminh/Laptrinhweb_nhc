using HaNguyenGiaMinh_4890_13.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HaNguyenGiaMinh_4890_13.Data;

public static class ApplicationDbInitializer
{
    public static async Task SeedAsync(IServiceProvider serviceProvider, IConfiguration configuration)
    {
        var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        await context.Database.MigrateAsync();

        if (!await roleManager.RoleExistsAsync(AppRoleNames.Admin))
        {
            await roleManager.CreateAsync(new IdentityRole(AppRoleNames.Admin));
        }

        var adminEmail = configuration["AdminUser:Email"] ?? "admin@aspnetcore.local";
        var adminPassword = configuration["AdminUser:Password"] ?? "Admin@123";

        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser is null)
        {
            adminUser = new IdentityUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true
            };

            var createResult = await userManager.CreateAsync(adminUser, adminPassword);
            if (!createResult.Succeeded)
            {
                var errors = string.Join("; ", createResult.Errors.Select(error => error.Description));
                throw new InvalidOperationException($"Không thể tạo tài khoản admin mặc định: {errors}");
            }
        }
        else if (!adminUser.EmailConfirmed)
        {
            adminUser.EmailConfirmed = true;
            await userManager.UpdateAsync(adminUser);
        }

        if (!await userManager.IsInRoleAsync(adminUser, AppRoleNames.Admin))
        {
            await userManager.AddToRoleAsync(adminUser, AppRoleNames.Admin);
        }

        if (!await context.InventoryProducts.AnyAsync())
        {
            context.InventoryProducts.AddRange(
                new InventoryProduct { Code = "SP001", Name = "Laptop Asus Vivobook", Category = "Laptop", QuantityInStock = 12, UnitPrice = 15990000m },
                new InventoryProduct { Code = "SP002", Name = "Tai nghe Sony WH-CH520", Category = "Phụ kiện", QuantityInStock = 30, UnitPrice = 1290000m },
                new InventoryProduct { Code = "SP003", Name = "Bàn phím Logitech K380", Category = "Phụ kiện", QuantityInStock = 22, UnitPrice = 890000m },
                new InventoryProduct { Code = "SP004", Name = "Màn hình Dell 24 inch", Category = "Màn hình", QuantityInStock = 8, UnitPrice = 4290000m },
                new InventoryProduct { Code = "SP005", Name = "Chuột Logitech MX Master 3S", Category = "Phụ kiện", QuantityInStock = 15, UnitPrice = 2390000m }
            );
        }

        if (!await context.EmployeeProfiles.AnyAsync())
        {
            context.EmployeeProfiles.AddRange(
                new EmployeeProfile
                {
                    EmployeeCode = "NS001",
                    FullName = "Hà Nguyễn Gia Minh",
                    Department = "Phòng kỹ thuật",
                    Position = "Quản trị hệ thống",
                    PhoneNumber = "0911064890",
                    Email = "minhgiaha@gmail.com",
                    BirthDate = new DateTime(2001, 1, 9),
                    Address = "Thành phố Hồ Chí Minh",
                    BaseSalary = 18000000m,
                    Status = "Đang làm việc"
                },
                new EmployeeProfile
                {
                    EmployeeCode = "NS002",
                    FullName = "Nguyễn Thị Bảo Anh",
                    Department = "Phòng nhân sự",
                    Position = "Chuyên viên nhân sự",
                    PhoneNumber = "0903123456",
                    Email = "baoanh.hr@gmail.com",
                    BirthDate = new DateTime(1999, 5, 14),
                    Address = "Bình Dương",
                    BaseSalary = 13500000m,
                    Status = "Đang làm việc"
                },
                new EmployeeProfile
                {
                    EmployeeCode = "NS003",
                    FullName = "Trần Minh Kế Toán",
                    Department = "Phòng kế toán",
                    Position = "Kế toán tổng hợp",
                    PhoneNumber = "0988111222",
                    Email = "ketoan@gmail.com",
                    BirthDate = new DateTime(1997, 11, 22),
                    Address = "Đồng Nai",
                    BaseSalary = 14500000m,
                    Status = "Đang làm việc"
                }
            );
        }

        if (!await context.EmploymentContracts.AnyAsync())
        {
            context.EmploymentContracts.AddRange(
                new EmploymentContract
                {
                    ContractCode = "HD001",
                    EmployeeCode = "NS001",
                    EmployeeName = "Hà Nguyễn Gia Minh",
                    ContractType = "Hợp đồng chính thức",
                    EffectiveDate = new DateTime(2025, 1, 1),
                    ExpirationDate = new DateTime(2027, 12, 31),
                    Salary = 18000000m,
                    Allowance = 2500000m,
                    Status = "Hiệu lực",
                    Notes = "Phụ trách vận hành hệ thống nội bộ"
                },
                new EmploymentContract
                {
                    ContractCode = "HD002",
                    EmployeeCode = "NS002",
                    EmployeeName = "Nguyễn Thị Bảo Anh",
                    ContractType = "Hợp đồng 2 năm",
                    EffectiveDate = new DateTime(2025, 6, 1),
                    ExpirationDate = new DateTime(2027, 5, 31),
                    Salary = 13500000m,
                    Allowance = 1500000m,
                    Status = "Hiệu lực",
                    Notes = "Phụ trách tuyển dụng và hồ sơ lao động"
                },
                new EmploymentContract
                {
                    ContractCode = "HD003",
                    EmployeeCode = "NS003",
                    EmployeeName = "Trần Minh Kế Toán",
                    ContractType = "Hợp đồng chính thức",
                    EffectiveDate = new DateTime(2024, 3, 1),
                    ExpirationDate = new DateTime(2026, 12, 31),
                    Salary = 14500000m,
                    Allowance = 1800000m,
                    Status = "Sắp hết hạn",
                    Notes = "Theo dõi lương và quyết toán nội bộ"
                }
            );
        }

        if (!await context.PayrollRecords.AnyAsync())
        {
            context.PayrollRecords.AddRange(
                new PayrollRecord
                {
                    PayrollPeriod = "03/2026",
                    EmployeeCode = "NS001",
                    EmployeeName = "Hà Nguyễn Gia Minh",
                    WorkingDays = 26,
                    OvertimeHours = 8,
                    Bonus = 1500000m,
                    Deduction = 200000m,
                    NetAmount = 21800000m,
                    Status = "Đã chốt",
                    GeneratedAt = new DateTime(2026, 3, 28)
                },
                new PayrollRecord
                {
                    PayrollPeriod = "03/2026",
                    EmployeeCode = "NS002",
                    EmployeeName = "Nguyễn Thị Bảo Anh",
                    WorkingDays = 25,
                    OvertimeHours = 4,
                    Bonus = 900000m,
                    Deduction = 150000m,
                    NetAmount = 15750000m,
                    Status = "Đã chốt",
                    GeneratedAt = new DateTime(2026, 3, 28)
                },
                new PayrollRecord
                {
                    PayrollPeriod = "03/2026",
                    EmployeeCode = "NS003",
                    EmployeeName = "Trần Minh Kế Toán",
                    WorkingDays = 24,
                    OvertimeHours = 6,
                    Bonus = 1200000m,
                    Deduction = 300000m,
                    NetAmount = 16800000m,
                    Status = "Chờ xác nhận",
                    GeneratedAt = new DateTime(2026, 3, 28)
                }
            );
        }

        await context.SaveChangesAsync();
    }
}
