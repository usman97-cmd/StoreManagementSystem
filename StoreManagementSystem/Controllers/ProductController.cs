using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StoreManagementSystem.DATA;
using StoreManagementSystem.Models;

namespace StoreManagementSystem.Controllers
{
    public class ProductController(AppDBContext context) : Controller
    {
        public IActionResult Index()
        {
            var products = context.Products
                                  .Include(p => p.Category)
                                  .ToList();

            return View(products);
        }
        //GET
        public IActionResult Create()
        {
            ViewBag.Categories = context.Categories.ToList();

            return View();
        }
        //POST
        [HttpPost]
        public IActionResult Create(Product product, IFormFile ImageFile)
        {
            // Category dropdown dobara load hoga agar validation fail ho
            ViewBag.Categories = context.Categories.ToList();

            if (ImageFile != null && ImageFile.Length > 0)
            { 
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(ImageFile.FileName);

         
                string folderPath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot",
                    "Upload",
                    "products");

                string filePath = Path.Combine(folderPath, fileName);

               
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    ImageFile.CopyTo(stream);
                }

               
                product.Image = "Upload/products/" + fileName;
            }
            else
            {
             
                product.Image = "Upload/products/no-image.jpg";
            }

            context.Products.Add(product);
            context.SaveChanges();

            return RedirectToAction("Index");
        }
        // GET
        public IActionResult Edit(int id)
        {
            var product = context.Products.Find(id);

            if (product == null)
            {
                return NotFound();
            }

            ViewBag.Categories = new SelectList(
                context.Categories,
                "CategoryID",
                "CategoryName",
                product.CategoryID);

            return View(product);
        }
        [HttpPost]
        public IActionResult Edit(Product product, IFormFile? ImageFile)
        {
            ViewBag.Categories = new SelectList(
                context.Categories,
                "CategoryID",
                "CategoryName",
                product.CategoryID);

            if (ImageFile != null && ImageFile.Length > 0)
            {
                // Purani image delete karo (default image ko delete nahi karna)
                if (!string.IsNullOrEmpty(product.Image) &&
                    product.Image != "Upload/products/no-image.jpg")
                {
                    string oldImagePath = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "wwwroot",
                        product.Image);

                    if (System.IO.File.Exists(oldImagePath))
                    {
                        System.IO.File.Delete(oldImagePath);
                    }
                }

                // New image save karo
                string fileName = Guid.NewGuid().ToString() +
                                  Path.GetExtension(ImageFile.FileName);

                string folderPath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot",
                    "Upload",
                    "products");

                string filePath = Path.Combine(folderPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    ImageFile.CopyTo(stream);
                }

                product.Image = "Upload/products/" + fileName;
            }

            context.Products.Update(product);
            context.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var product = context.Products
                                 .Include(p => p.Category)
                                 .FirstOrDefault(p => p.ProductId == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var product = context.Products.Find(id);

            if (product == null)
            {
                return NotFound();
            }

            context.Products.Remove(product);
            context.SaveChanges();

            return RedirectToAction("Index");
        }
    }

}