using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using FastFoodApp.Models;
using FastFoodApp.Data;

namespace FastFoodApp.Controllers;

[Authorize] // Yêu cầu người dùng đăng nhập cho toàn bộ controller
public class CartController : Controller
{
    private readonly AppDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private const string CartSessionKey = "Cart";

    public CartController(AppDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public IActionResult Index()
    {
        var cart = GetCart();
        return View(cart);
    }

    [HttpPost]
    public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
    {
        var product = await _context.Products.FindAsync(productId);
        if (product == null) return NotFound();

        var cart = GetCart();
        cart.AddItem(product, quantity);
        SaveCart(cart);

        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult RemoveFromCart(int productId)
    {
        var cart = GetCart();
        cart.RemoveItem(productId);
        SaveCart(cart);

        return RedirectToAction("Index");
    }

    public IActionResult GetCartCount()
    {
        var cart = GetCart();
        return Content(cart.Items.Sum(i => i.Quantity).ToString());
    }

    public IActionResult Checkout()
    {
        var cart = GetCart();
        if (!cart.Items.Any())
        {
            TempData["CartMessage"] = "Giỏ hàng đang trống!";
            return RedirectToAction("Index");
        }

        return View(new Order());
    }

    [HttpPost]
    public async Task<IActionResult> Checkout(Order order)
    {
        var cart = GetCart();

        if (!cart.Items.Any())
        {
            ModelState.AddModelError("", "Giỏ hàng của bạn đang trống!");
        }

        if (ModelState.IsValid)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Forbid();

            order.UserId = user.Id;
            order.CustomerName = order.CustomerName?.Trim() ?? user.FullName;
            order.CustomerPhone = order.CustomerPhone?.Trim() ?? user.PhoneNumber ?? "";
            order.CustomerAddress = order.CustomerAddress?.Trim() ?? "";
            order.CustomerEmail = order.CustomerEmail?.Trim() ?? user.Email ?? "";
            order.OrderDate = DateTime.Now;
            order.TotalAmount = cart.Total;

            order.OrderDetails = cart.Items.Select(i => new OrderDetail
            {
                ProductId = i.ProductId,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice
            }).ToList();

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            ClearCart();
            return RedirectToAction("OrderCompleted", new { id = order.Id });
        }
        return View(order);
    }

    public IActionResult OrderCompleted(int id)
    {
        ViewBag.OrderId = id;
        return View();
    }

    // ===============================
    // ==== Cart session helpers =====
    // ===============================
    private Cart GetCart()
    {
        var cart = HttpContext.Session.Get<Cart>(CartSessionKey);
        if (cart == null)
        {
            cart = new Cart();
            SaveCart(cart);
        }
        return cart;
    }

    private void SaveCart(Cart cart)
    {
        HttpContext.Session.Set(CartSessionKey, cart);
    }

    private void ClearCart()
    {
        HttpContext.Session.Remove(CartSessionKey);
    }
}
public static class SessionExtensions
{
    public static void Set<T>(this ISession session, string key, T value)
    {
        session.SetString(key, System.Text.Json.JsonSerializer.Serialize(value));
    }

    public static T? Get<T>(this ISession session, string key)
    {
        var value = session.GetString(key);
        return value == null ? default : System.Text.Json.JsonSerializer.Deserialize<T>(value);
    }
}
