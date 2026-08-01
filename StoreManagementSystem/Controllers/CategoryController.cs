using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StoreManagementSystem.DATA;
using StoreManagementSystem.Models;

namespace StoreManagementSystem.Controllers
{
    public class CategoryController(AppDBContext context) : Controller
    {
        public IActionResult Index()
        {
            var categories = context.Categories.ToList();

            return View(categories);
        }

        // GET
        public IActionResult Create()
        {
            return View();
        }

        // POST
        [HttpPost]
        public IActionResult Create(Category category)
        {
            context.Categories.Add(category);
            context.SaveChanges();

            return RedirectToAction("Index");
        }
        // Edit (GET)
        public IActionResult Edit(int id)
        {
            var category = context.Categories.Find(id);

            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }
        // Edit (POST)
        [HttpPost]
        public IActionResult Edit(Category category)
        {
            context.Categories.Update(category);
            context.SaveChanges();

            return RedirectToAction("Index");
        }
        public IActionResult Delete(int id)
        {
            var category = context.Categories.Find(id);

            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var category = context.Categories.Find(id);

            if (category != null)
            {
                context.Categories.Remove(category);
                context.SaveChanges();
            }

            return RedirectToAction("Index");
        }  


    }
}
