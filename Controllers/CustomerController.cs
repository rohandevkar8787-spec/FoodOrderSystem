using FoodOrderSystem.Data;
using FoodOrderSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodOrderSystem.Controllers
{
    public class CustomerController : Controller
    {

        private readonly ApplicationDbContext _context;

        public CustomerController(ApplicationDbContext context)
        {
            _context = context;
        }
        // GET: /Customer/Dashboard
        public IActionResult Dashboard() => View(); // The main shell with sidebar
        public IActionResult Home() => View();
        public IActionResult ViewMenu()
        {
            // Only show items that are marked as Available
            var items = _context.Menus.Where(m => m.IsAvailable).ToList();
            return View(items);
        }
        public IActionResult MyOrders()
        {
            int customerId = 1; // Dummy ID
            var orders = _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Menu)
                .Where(o => o.CustomerId == customerId)
                .OrderByDescending(o => o.OrderDate)
                .ToList();
            return View(orders);

        }
        public IActionResult Profile()
        {
            // Get the ID from the session instead of using "1"
            string userId = HttpContext.Session.GetString("UserId");

            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("CustomerLogin", "Account");
            }

            var customer = _context.Customers.Find(int.Parse(userId));
            return View(customer);
        }
        public IActionResult AboutUs() => View();

        public IActionResult Cart()
        {
            // Hardcoded Customer ID 1 for now
            var cartItems = _context.Carts
                .Include(c => c.Menu)
                .Where(c => c.CustomerId == 1)
                .ToList();

            return View(cartItems);
        }

        // 3. Add Item to Cart
        public IActionResult AddToCart(int menuId)
        {
            int customerId = 1;

            var existingItem = _context.Carts
                .FirstOrDefault(c => c.MenuId == menuId && c.CustomerId == customerId);

            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                var newItem = new Cart { MenuId = menuId, CustomerId = customerId, Quantity = 1 };
                _context.Carts.Add(newItem);
            }

            _context.SaveChanges();
            // Redirect to the Cart view within the same controller
            return RedirectToAction("Cart");
        }

        // 4. Remove Item from Cart
        public IActionResult RemoveFromCart(int id)
        {
            var item = _context.Carts.Find(id);
            if (item != null)
            {
                _context.Carts.Remove(item);
                _context.SaveChanges();
            }
            return RedirectToAction("Cart");
        }

        public IActionResult UpdateQuantity(int id, int change)
        {
            var item = _context.Carts.Find(id);
            if (item != null)
            {
                item.Quantity += change;

                if (item.Quantity <= 0)
                {
                    _context.Carts.Remove(item);
                }
                else
                {
                    _context.Carts.Update(item);
                }
                _context.SaveChanges();
            }
            return RedirectToAction("Cart");
        }

        [HttpPost]
        public IActionResult PlaceOrder()
        {
            int customerId = 1; // Current dummy ID
            var cartItems = _context.Carts.Include(c => c.Menu).Where(c => c.CustomerId == customerId).ToList();

            if (!cartItems.Any()) return RedirectToAction("ViewMenu");

            // 1. Create the Order
            var order = new Order
            {
                CustomerId = customerId,
                OrderDate = DateTime.Now,
                TotalAmount = cartItems.Sum(x => x.Menu.Price * x.Quantity),
                Status = "Pending"
            };

            _context.Orders.Add(order);
            _context.SaveChanges(); // Save to get the Order Id

            // 2. Move Cart items to OrderItems
            foreach (var item in cartItems)
            {
                var orderItem = new OrderItem
                {
                    OrderId = order.Id,
                    MenuId = item.MenuId,
                    Quantity = item.Quantity,
                    Price = item.Menu.Price
                };
                _context.OrderItems.Add(orderItem);
            }

            // 3. Create the Bill
            var bill = new Bill
            {
                OrderId = order.Id,
                Tax = order.TotalAmount * 0.05m, // 5% tax example
                FinalAmount = order.TotalAmount + (order.TotalAmount * 0.05m)
            };
            _context.Bills.Add(bill);

            // 4. Clear the Cart
            _context.Carts.RemoveRange(cartItems);
            _context.SaveChanges();

            return RedirectToAction("OrderConfirmation", new { id = order.Id });
        }

        public IActionResult OrderConfirmation(int id)
        {
            var bill = _context.Bills.Include(b => b.Order).FirstOrDefault(b => b.OrderId == id);
            return View(bill);
        }


        // 1. Show Payment Screen
        public IActionResult Payment(decimal amount)
        {
            ViewBag.Amount = amount;
            ViewBag.UpiId = "8767549087@ibl"; // Replace with your real UPI ID
            return View();
        }

        // 2. The Final Processing (Called via JavaScript after loader)
        [HttpPost]
        public IActionResult ProcessFinalOrder()
        {
            int customerId = 1;
            var cartItems = _context.Carts.Include(c => c.Menu).Where(c => c.CustomerId == customerId).ToList();

            if (!cartItems.Any()) return Json(new { success = false });

            // Create Order
            var order = new Order
            {
                CustomerId = customerId,
                TotalAmount = cartItems.Sum(x => x.Menu.Price * x.Quantity),
                Status = "Paid"
            };
            _context.Orders.Add(order);
            _context.SaveChanges();

            // Create OrderItems
            foreach (var item in cartItems)
            {
                _context.OrderItems.Add(new OrderItem
                {
                    OrderId = order.Id,
                    MenuId = item.MenuId,
                    Quantity = item.Quantity,
                    Price = item.Menu.Price
                });
            }

            // Create Bill
            var bill = new Bill
            {
                OrderId = order.Id,
                Tax = order.TotalAmount * 0.05m,
                FinalAmount = order.TotalAmount * 1.05m
            };
            _context.Bills.Add(bill);

            // Clear Cart
            _context.Carts.RemoveRange(cartItems);
            _context.SaveChanges();

            return Json(new { success = true, orderId = order.Id });
        }
    }
}