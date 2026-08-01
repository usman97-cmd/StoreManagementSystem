using Microsoft.AspNetCore.Mvc;
using StoreManagementSystem.DATA;
using StoreManagementSystem.Models;
using System.Diagnostics;

namespace StoreManagementSystem.Controllers
{
    public class HomeController(AppDBContext context) : Controller
    {
        public IActionResult Index()
        {
            int totalCustomers = context.Customers.Count();

            int totalProducts = context.Products.Count();

            int totalOrders = context.Orders.Count();

            decimal totalRevenue = context.Orders.Sum(x => x.TotalAmount);

            DashboardViewModel model = new DashboardViewModel();

            model.TotalCustomers = totalCustomers;

            model.TotalProducts = totalProducts;

            model.TotalOrders = totalOrders;

            model.TotalRevenue = totalRevenue;

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
