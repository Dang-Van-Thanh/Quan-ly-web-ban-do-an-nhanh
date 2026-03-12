using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using FastFoodApp.Data;
using FastFoodApp.Models;

namespace FastFoodApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public DashboardController(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.ProductCount = await _context.Products.CountAsync();

            ViewBag.OrderCount = await _context.Orders
                .CountAsync();

            ViewBag.UserCount = await _userManager.Users.CountAsync();

            var totalRevenue = await _context.Orders
                .Where(o => o.IsCompleted && !o.IsCancelled)
                .SumAsync(o => (decimal?)o.TotalAmount) ?? 0;

            ViewBag.TotalRevenue = totalRevenue;

            return View();
        }
    }
}
