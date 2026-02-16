using Microsoft.AspNetCore.Mvc;
using Project.Data;
using Project.Models;

namespace Project.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoriesController : Controller
    {
        ApplicationDbContext context = new ApplicationDbContext();

        public IActionResult Index()
        {
            var categories = context.Categories.ToList();
            return View(categories);
        }

        public IActionResult Create()
        {
            return View();
        }

        public IActionResult store(Category request)
        {
            var category = context.Categories.Add(request);
            context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var category = context.Categories.Find(id);
            return View(category);
        }

        public IActionResult remove(int id)
        {
            var category = context.Categories.Find(id);
            context.Categories.Remove(category);

            context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Update(Category request, int id)
        {
            if (ModelState.IsValid)
            {
                context.Categories.Update(request);
                context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View("Edit", request);
        }

    }
}
