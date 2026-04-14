using System.ComponentModel.DataAnnotations;

namespace HaNguyenGiaMninh_4890bai7.Models;

public enum PaymentMethod
{
    [Display(Name = "Thanh toán khi nhận hàng (COD)")]
    CashOnDelivery = 1,

    [Display(Name = "Chuyển khoản ngân hàng")]
    BankTransfer = 2
}
