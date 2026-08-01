using Microsoft.AspNetCore.Mvc;
using StoreManagementSystem.DATA;
using StoreManagementSystem.Models;

namespace StoreManagementSystem.Controllers
{
    public class CustomerController(AppDBContext context) : Controller
    {
        public IActionResult Index()
        {
            var customers = context.Customers.ToList();
            return View(customers);
        }
        public IActionResult Create()
        {
            return View();

        }

        [HttpPost]
        public IActionResult Create(Customer customer)
        {
             context.Customers.Add(customer);
             context.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult Edit(int id)
        {
            var customer = context.Customers.Find(id);
            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);
        }
        [HttpPost]
        public IActionResult Edit(Customer customer)
        {
            context.Customers.Update(customer);
            context.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult Delete(int id)
        {
            var customers = context.Customers.Find(id);
            if (customers == null)
            {
                return NotFound();
            }
            return View(customers);
        }
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var customer = context.Customers.Find(id);

            if (customer == null)
            {
                return NotFound();
            }

            context.Customers.Remove(customer);
            context.SaveChanges();

            return RedirectToAction("Index");

        }
    
    }

}
