namespace HaNguyenGiaMninh_4890bai7.Models;

public class OrderDetail
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public Order Order { get; set; } = null!;

    public int ProductId { get; set; }

    public Product Product { get; set; } = null!;

    public decimal Price { get; set; }

    public int Quantity { get; set; }
}
