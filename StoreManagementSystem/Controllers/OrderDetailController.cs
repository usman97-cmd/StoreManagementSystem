using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StoreManagementSystem.DATA;
using StoreManagementSystem.Models;

namespace StoreManagementSystem.Controllers
{
    public class OrderDetailController(AppDBContext context): Controller
    {
        public IActionResult Index()
        {
            var orderdetail = context.OrderDetails
                .Include(od => od.Order)
                .Include(od => od.Product)
                .ToList();
            return View(orderdetail);
        }
        public IActionResult Create()
        {
            ViewBag.Orders = new SelectList(
                context.Orders,
                "OrderID",
                "OrderID"
            );

            ViewBag.Products = new SelectList(
                context.Products,
                "ProductId",
                "ProductName"
            );

            return View();
        }
        [HttpPost]
        public IActionResult Create([FromBody] OrderDetail orderDetail)
        {
            context.OrderDetails.Add(orderDetail);
            context.SaveChanges();

            var order = context.Orders.Find(orderDetail.OrderID);

            if (order != null)
            {
                var total = context.OrderDetails
                    .Where(od => od.OrderID == orderDetail.OrderID)
                    .Sum(od => od.Price * od.Quantity);

                order.TotalAmount = total;
                context.SaveChanges();
            }

            return Ok(new
            {
                message = "Order Detail Saved Successfully"
            });
        }
        public IActionResult Edit(int id)
        {
            var orderDetail = context.OrderDetails.Find(id);

            if (orderDetail == null)
            {
                return NotFound();
            }

            ViewBag.Orders = new SelectList(
                context.Orders,
                "OrderID",
                "OrderID",
                orderDetail.OrderID
            );

            ViewBag.Products = new SelectList(
                context.Products,
                "ProductId",
                "ProductName",
                orderDetail.ProductID
            );

            return View(orderDetail);
        }
        [HttpPut]
        public IActionResult Edit([FromBody]OrderDetail orderDetail)
        {
           
            context.OrderDetails.Update(orderDetail);
            context.SaveChanges();

            
            var order = context.Orders.Find(orderDetail.OrderID);

            if (order != null)
            {
              
                var total = context.OrderDetails
                    .Where(od => od.OrderID == orderDetail.OrderID)
                    .Sum(od => od.Price * od.Quantity);

             
                order.TotalAmount = total;

               
                context.SaveChanges();
            }

            return Ok(new
            {
                message = "Order Detail Updated Successfully"
            });
        }
        public IActionResult Delete(int id)
        {
            var orderDetail = context.OrderDetails
                                     .Include(od => od.Order)
                                     .Include(od => od.Product)
                                     .FirstOrDefault(od => od.OrderDetailID == id);

            if (orderDetail == null)
            {
                return NotFound();
            }

            return View(orderDetail);
        }
        [HttpDelete]
        public IActionResult DeleteConfirmed(int id)
        {
            
            var orderDetail = context.OrderDetails.Find(id);

            if (orderDetail == null)
            {
                return NotFound();
            }

            int orderId = orderDetail.OrderID;

       
            context.OrderDetails.Remove(orderDetail);
            context.SaveChanges();

           
            var order = context.Orders.Find(orderId);

            if (order != null)
            {
             
                var total = context.OrderDetails
                    .Where(od => od.OrderID == orderId)
                    .Sum(od => od.Price * od.Quantity);

               
                order.TotalAmount = total;

                
                context.SaveChanges();
            }

            return Ok(new
            {
                message = "Order Detail Deleted Successfully"

            });
        }
        public IActionResult GetProduct(int id)
        {
            var product = context.Products.Find(id);

            if (product == null)
            {
                return NotFound();
            }

            return Json(new{
                Price= product.Price,
                Quantity= product.Quantity,
                Description = product.Description,
            });
        }
    }
}
