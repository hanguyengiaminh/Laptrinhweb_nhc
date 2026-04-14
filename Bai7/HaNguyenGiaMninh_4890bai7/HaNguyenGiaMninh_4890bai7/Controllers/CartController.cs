using HaNguyenGiaMninh_4890bai7.Data;
using HaNguyenGiaMninh_4890bai7.Extensions;
using HaNguyenGiaMninh_4890bai7.Models;
using HaNguyenGiaMninh_4890bai7.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HaNguyenGiaMninh_4890bai7.Controllers;

public class CartController(ApplicationDbContext context, UserManager<IdentityUser> userManager) : Controller
{
    private const string CartKey = "cart";
    private readonly ApplicationDbContext _context = context;
    private readonly UserManager<IdentityUser> _userManager = userManager;

    public IActionResult Index()
    {
        return View(GetCart());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddToCart(int id, string? returnUrl = null)
    {
        var product = await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
        {
            return NotFound();
        }

        if (product.StockQuantity <= 0)
        {
            TempData["StatusMessage"] = "Sản phẩm đã hết hàng.";
            return RedirectToLocal(returnUrl);
        }

        var cart = GetCart();
        var item = cart.FirstOrDefault(p => p.Id == id);

        if (item == null)
        {
            cart.Add(new CartItem
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                ImageUrl = product.ImageUrl,
                Quantity = 1,
                StockQuantity = product.StockQuantity
            });
        }
        else
        {
            if (item.Quantity >= product.StockQuantity)
            {
                TempData["StatusMessage"] = "Số lượng trong giỏ đã đạt tối đa theo tồn kho hiện có.";
                return RedirectToLocal(returnUrl);
            }

            item.Quantity++;
            item.StockQuantity = product.StockQuantity;
        }

        SaveCart(cart);
        TempData["StatusMessage"] = $"Đã thêm '{product.Name}' vào giỏ hàng.";

        return RedirectToLocal(returnUrl);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateQuantity(int productId, int quantity)
    {
        var cart = GetCart();
        var item = cart.FirstOrDefault(p => p.Id == productId);
        if (item == null)
        {
            return RedirectToAction(nameof(Index));
        }

        if (quantity <= 0)
        {
            cart.Remove(item);
            SaveCart(cart);
            TempData["StatusMessage"] = "Đã xóa sản phẩm khỏi giỏ hàng.";
            return RedirectToAction(nameof(Index));
        }

        var product = await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == productId);

        if (product == null)
        {
            cart.Remove(item);
            SaveCart(cart);
            TempData["StatusMessage"] = "Sản phẩm không còn tồn tại.";
            return RedirectToAction(nameof(Index));
        }

        item.StockQuantity = product.StockQuantity;
        item.Quantity = Math.Min(quantity, product.StockQuantity);

        if (quantity > product.StockQuantity)
        {
            TempData["StatusMessage"] = $"Số lượng vượt tồn kho. Hệ thống đã điều chỉnh về {product.StockQuantity}.";
        }

        SaveCart(cart);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Remove(int id)
    {
        var cart = GetCart();
        var item = cart.FirstOrDefault(p => p.Id == id);
        if (item != null)
        {
            cart.Remove(item);
            SaveCart(cart);
            TempData["StatusMessage"] = $"Đã xóa '{item.Name}' khỏi giỏ hàng.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Clear()
    {
        HttpContext.Session.Remove(CartKey);
        TempData["StatusMessage"] = "Đã xóa toàn bộ giỏ hàng.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Checkout()
    {
        var cart = GetCart();
        if (cart.Count == 0)
        {
            TempData["StatusMessage"] = "Giỏ hàng đang trống, hãy chọn sản phẩm trước khi đặt hàng.";
            return RedirectToAction("Index", "Store");
        }

        var model = new CheckoutViewModel
        {
            CartItems = cart,
            TotalAmount = cart.Sum(item => item.Subtotal)
        };

        if (User.Identity?.IsAuthenticated == true)
        {
            model.CustomerName = User.Identity.Name ?? string.Empty;
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(CheckoutViewModel model)
    {
        var cart = GetCart();
        if (cart.Count == 0)
        {
            TempData["StatusMessage"] = "Giỏ hàng đang trống, không thể đặt hàng.";
            return RedirectToAction("Index", "Store");
        }

        var productIds = cart.Select(item => item.Id).Distinct().ToList();
        var products = await _context.Products
            .Where(p => productIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id);

        foreach (var cartItem in cart)
        {
            if (!products.TryGetValue(cartItem.Id, out var product))
            {
                ModelState.AddModelError(string.Empty, $"Sản phẩm '{cartItem.Name}' không còn tồn tại.");
                continue;
            }

            if (product.StockQuantity < cartItem.Quantity)
            {
                ModelState.AddModelError(string.Empty, $"Sản phẩm '{cartItem.Name}' chỉ còn {product.StockQuantity} trong kho.");
            }
        }

        if (!ModelState.IsValid)
        {
            model.CartItems = cart;
            model.TotalAmount = cart.Sum(item => item.Subtotal);
            return View(model);
        }

        var user = User.Identity?.IsAuthenticated == true
            ? await _userManager.GetUserAsync(User)
            : null;

        var order = new Order
        {
            CustomerName = model.CustomerName,
            PhoneNumber = model.PhoneNumber,
            ShippingAddress = model.ShippingAddress,
            Notes = model.Notes,
            PaymentMethod = model.PaymentMethod,
            TotalAmount = cart.Sum(item => item.Subtotal),
            IsPaid = false,
            UserId = user?.Id,
            OrderDetails = cart.Select(item => new OrderDetail
            {
                ProductId = item.Id,
                Quantity = item.Quantity,
                Price = item.Price
            }).ToList()
        };

        foreach (var cartItem in cart)
        {
            products[cartItem.Id].StockQuantity -= cartItem.Quantity;
        }

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        HttpContext.Session.Remove(CartKey);

        return RedirectToAction(nameof(Success), new { id = order.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Success(int id)
    {
        var order = await _context.Orders
            .Include(o => o.OrderDetails)
            .ThenInclude(od => od.Product)
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null)
        {
            return NotFound();
        }

        var model = new CheckoutSuccessViewModel
        {
            OrderId = order.Id,
            OrderDate = order.OrderDate,
            TotalAmount = order.TotalAmount,
            IsPaid = order.IsPaid,
            PaymentMethod = order.PaymentMethod,
            CustomerName = order.CustomerName,
            OrderDetails = order.OrderDetails.ToList()
        };

        return View(model);
    }

    private List<CartItem> GetCart()
    {
        return HttpContext.Session.GetObjectFromJson<List<CartItem>>(CartKey) ?? [];
    }

    private void SaveCart(List<CartItem> cart)
    {
        HttpContext.Session.SetObjectAsJson(CartKey, cart);
    }

    private IActionResult RedirectToLocal(string? returnUrl)
    {
        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

        return RedirectToAction("Index", "Store");
    }
}
