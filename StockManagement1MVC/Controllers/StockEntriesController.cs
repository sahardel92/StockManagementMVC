using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StockManagement1MVC.Models;

namespace StockManagement1MVC.Controllers
{
    public class StockEntriesController : Controller
    {
        private readonly AppDbContext _context;

        public StockEntriesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: StockEntries/Create?productId=1
        public async Task<IActionResult> Create(int? productId)
        {
            // Pour afficher le produit dans la page
            if (productId == null)
            {
                ViewBag.Products = new SelectList(await _context.Products.ToListAsync(), "ProductId", "Name");
            }
            else
            {
                var product = await _context.Products.FirstOrDefaultAsync(p => p.ProductId == productId);
                if (product == null) return NotFound();

                ViewBag.ProductName = product.Name;
            }

            var entry = new StockEntry
            {
                ProductId = productId ?? 0
            };

            // Dropdown Entry/Exit
            ViewBag.StockOperations = new SelectList(Enum.GetValues(typeof(StockOperation)));

            return View(entry);
        }

        // POST: StockEntries/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StockEntry entry)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.StockOperations = new SelectList(Enum.GetValues(typeof(StockOperation)));
                return View(entry);
            }

            // Petites validations
            if (entry.Quantity <= 0)
            {
                ModelState.AddModelError(nameof(entry.Quantity), "La quantité doit être > 0.");
                ViewBag.StockOperations = new SelectList(Enum.GetValues(typeof(StockOperation)));
                return View(entry);
            }

            _context.StockEntries.Add(entry);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", "Products", new { id = entry.ProductId });
        }
    }
}
