using Microsoft.AspNetCore.Mvc;
using FastFoodApp.Data;
using FastFoodApp.Models;
using Microsoft.EntityFrameworkCore;

namespace FastFoodApp.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(int page = 1, int pageSize = 4)
    {
        var featuredProducts = await _context.Products
            .Where(p => p.IsFeatured)
            .OrderBy(p => p.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        int totalProducts = await _context.Products.CountAsync(p => p.IsFeatured);
        int totalPages = (int)Math.Ceiling((double)totalProducts / pageSize);

        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = totalPages;

        return View(featuredProducts);
    }
    public IActionResult Menu()
    {
        var categories = _context.Categories
            .Include(c => c.Products)
            .ToList();

        return View(categories);
    }

    public IActionResult About()
    {
        return View();
    }

    public IActionResult Contact()
    {
        return View();
    }
    
    
}