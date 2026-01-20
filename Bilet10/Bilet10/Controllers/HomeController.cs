using System.Diagnostics;
using Bilet10.DAL;
using Bilet10.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bilet10.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext   _context;
        public HomeController(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            List<Product> products = await _context.Products.ToListAsync();
            return View(products);
        }

    }
}
