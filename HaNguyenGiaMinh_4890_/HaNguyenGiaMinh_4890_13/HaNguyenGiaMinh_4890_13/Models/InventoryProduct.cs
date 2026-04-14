using System.ComponentModel.DataAnnotations;

namespace HaNguyenGiaMinh_4890_13.Models;

public sealed class InventoryProduct
{
    public int Id { get; set; }

    [MaxLength(30)]
    public string Code { get; set; } = string.Empty;

    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(120)]
    public string Category { get; set; } = string.Empty;

    public int QuantityInStock { get; set; }

    public decimal UnitPrice { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
