using HaNguyenGiaMninh_4890bai7.Models;

namespace HaNguyenGiaMninh_4890bai7.ViewModels;

public class CheckoutSuccessViewModel
{
    public int OrderId { get; set; }

    public DateTime OrderDate { get; set; }

    public decimal TotalAmount { get; set; }

    public bool IsPaid { get; set; }

    public PaymentMethod PaymentMethod { get; set; }

    public string CustomerName { get; set; } = string.Empty;

    public IReadOnlyList<OrderDetail> OrderDetails { get; set; } = [];
}
