using HaNguyenGiaMninh_4890bai7.Extensions;
using HaNguyenGiaMninh_4890bai7.Models;
using HaNguyenGiaMninh_4890bai7.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace HaNguyenGiaMninh_4890bai7.ViewComponents;

public class CartSummaryViewComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("cart") ?? [];
        var model = new CartSummaryViewModel
        {
            TotalQuantity = cart.Sum(item => item.Quantity),
            TotalAmount = cart.Sum(item => item.Subtotal)
        };

        return View(model);
    }
}
