using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.Models;
using Project.Models.ViewModels;

namespace Project.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context;

        // ✅ Inject DbContext via DI
        public ProductController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Admin/Product
        public IActionResult Index()
        {
            // Fetch products with their category
            var products = _context.Products.Include(p => p.Category).ToList();

            // Map to ViewModel
            var productsVm = products.Select(p => new ProductViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Image = $"/Img/{p.Image}" // ensure this matches your folder
            }).ToList();

            // ✅ Return ViewModel, not entity list
            return View(productsVm);
        }

        // GET: /Admin/Product/Create
        public IActionResult Create()
        {
            ViewBag.Categories = _context.Categories.ToList();
            return View(new Product());
        }

        // POST: /Admin/Product/Store
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Store(Product request, IFormFile file)
        {
            if (file != null && file.Length > 0)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Img", fileName);

                using (var stream = System.IO.File.Create(path))
                {
                    file.CopyTo(stream);
                }

                request.Image = fileName;
            }

            _context.Products.Add(request);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
