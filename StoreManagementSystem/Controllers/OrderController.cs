using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StoreManagementSystem.DATA;
using StoreManagementSystem.Models;
using System.Security.Cryptography.Pkcs;

namespace StoreManagementSystem.Controllers
{
    public class OrderController(AppDBContext context) : Controller
    {
        public IActionResult Index()
        {
            var order = context.Orders.
                Include(o => o.Customer)
                .ToList();
            return View(order);
        }
        public IActionResult Create()
        {
            ViewBag.Customers = new SelectList(
                 context.Customers,
                 "CustomerID",
                 "CustomerName"
                );
            return View();
        }
        [HttpPost]
        public IActionResult Create(Order order)
        
        {
            context.Orders.Add(order );
            context.SaveChanges();
            return RedirectToAction("Index");

        }
        public IActionResult Edit(int id )
        {
            var order = context.Orders.Find(id);
            if (order == null)
            {
                return NotFound();
            }
            ViewBag.Customers = new SelectList(
                context.Customers,
                "CustomerID",
                "CustomerName",
                order.CustomerID
                );
            return View(order);
        }
        [HttpPost]
        public IActionResult Edit(Order order)
        {
            context.Orders.Update(order);

            context.SaveChanges();

            return RedirectToAction("Index");
        }
        public IActionResult Delete(int id)
        {
            var order = context.Orders
                               .Include(o => o.Customer)
                               .FirstOrDefault(o => o.OrderID == id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var order = context.Orders.Find(id);

            if (order == null)
            {
                return NotFound();
            }

            context.Orders.Remove(order);
            context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
    
}
