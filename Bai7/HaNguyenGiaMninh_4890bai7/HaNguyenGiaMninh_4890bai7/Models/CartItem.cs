namespace HaNguyenGiaMninh_4890bai7.Models;

public class CartItem
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public string? ImageUrl { get; set; }

    public int Quantity { get; set; }

    public int StockQuantity { get; set; }

    public decimal Subtotal => Price * Quantity;
}
