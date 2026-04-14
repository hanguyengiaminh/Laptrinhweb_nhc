using HaNguyenGiaMninh_4890bai7.Models;
using Microsoft.EntityFrameworkCore;

namespace HaNguyenGiaMninh_4890bai7.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        await context.Database.MigrateAsync();

        if (await context.Categories.AnyAsync())
        {
            return;
        }

        var categories = new List<Category>
        {
            new() { Name = "Điện tử", Description = "Thiết bị công nghệ cho học tập và giải trí." },
            new() { Name = "Thời trang", Description = "Trang phục cơ bản cho sinh viên và nhân viên." },
            new() { Name = "Gia dụng", Description = "Sản phẩm hỗ trợ không gian sống gọn gàng." },
            new() { Name = "Đồ uống", Description = "Đồ uống đóng chai và cà phê cho ngày dài năng động." }
        };

        await context.Categories.AddRangeAsync(categories);
        await context.SaveChangesAsync();

        var products = new List<Product>
        {
            new()
            {
                Name = "Tai nghe Bluetooth AirBeat",
                Description = "Tai nghe không dây pin 20 giờ, âm thanh trong trẻo và kết nối nhanh.",
                Price = 590000,
                StockQuantity = 20,
                CategoryId = categories[0].Id
            },
            new()
            {
                Name = "Bàn phím cơ Mini 68",
                Description = "Bàn phím cơ gọn nhẹ, phù hợp lập trình và học tập tại nhà.",
                Price = 890000,
                StockQuantity = 15,
                CategoryId = categories[0].Id
            },
            new()
            {
                Name = "Áo polo Basic",
                Description = "Chất liệu mềm, form regular, phối đồ đơn giản hằng ngày.",
                Price = 249000,
                StockQuantity = 30,
                CategoryId = categories[1].Id
            },
            new()
            {
                Name = "Túi tote Canvas",
                Description = "Túi tote sức chứa lớn, hợp đi học và đi làm.",
                Price = 159000,
                StockQuantity = 25,
                CategoryId = categories[1].Id
            },
            new()
            {
                Name = "Bình giữ nhiệt 500ml",
                Description = "Giữ nóng lạnh nhiều giờ, thiết kế tối giản dễ mang theo.",
                Price = 199000,
                StockQuantity = 18,
                CategoryId = categories[2].Id
            },
            new()
            {
                Name = "Đèn bàn LED",
                Description = "Ánh sáng dịu, có 3 mức điều chỉnh, phù hợp góc học tập.",
                Price = 329000,
                StockQuantity = 12,
                CategoryId = categories[2].Id
            },
            new()
            {
                Name = "Cà phê rang xay House Blend",
                Description = "Hương vị đậm vừa, phù hợp pha phin hoặc pha máy.",
                Price = 135000,
                StockQuantity = 40,
                CategoryId = categories[3].Id
            },
            new()
            {
                Name = "Trà đào đóng chai",
                Description = "Vị thanh mát, thích hợp dùng trong các buổi học nhóm.",
                Price = 18000,
                StockQuantity = 60,
                CategoryId = categories[3].Id
            }
        };

        await context.Products.AddRangeAsync(products);
        await context.SaveChangesAsync();
    }
}
