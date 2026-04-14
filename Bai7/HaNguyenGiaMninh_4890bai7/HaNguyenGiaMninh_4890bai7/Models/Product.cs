using System.ComponentModel.DataAnnotations;

namespace HaNguyenGiaMninh_4890bai7.Models;

public class Product
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm.")]
    [StringLength(150)]
    [Display(Name = "Tên sản phẩm")]
    public string Name { get; set; } = string.Empty;

    [StringLength(2000)]
    [Display(Name = "Mô tả")]
    public string? Description { get; set; }

    [Range(typeof(decimal), "0", "999999999")]
    [Display(Name = "Giá bán")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue)]
    [Display(Name = "Tồn kho")]
    public int StockQuantity { get; set; }

    [StringLength(500)]
    [Display(Name = "Hình ảnh (URL)")]
    public string? ImageUrl { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn danh mục.")]
    [Display(Name = "Danh mục")]
    public int CategoryId { get; set; }

    public Category? Category { get; set; }

    [Display(Name = "Ngày tạo")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
