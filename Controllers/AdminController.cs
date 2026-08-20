using FoodOrderSystem.Data;
using FoodOrderSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodOrderSystem.Controllers
{
    public class AdminController : Controller
    {

        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Dashboard() => View();
        // GET: /Admin/Dashboard
        public IActionResult Home()
        {
            ViewBag.TotalOrders = _context.Orders.Count();
            ViewBag.TotalRevenue = _context.Bills.Sum(b => b.FinalAmount);
            ViewBag.TotalCustomers = _context.Customers.Count();
            return View();
        }

        // Manage Customers - List of registered users
        public IActionResult ManageCustomers()
        {
            var customers = _context.Customers.ToList();
            return View(customers);
        }

        // Manage Orders - View all incoming orders and change status
        public IActionResult ManageOrders()
        {
            var orders = _context.Orders.OrderByDescending(o => o.OrderDate).ToList();
            return View(orders);
        }

        // Reports - All Bills and Financials
        // Ensure you only have ONE of these in AdminController.cs
        public IActionResult Reports()
        {
            // The .Include(b => b.Order) is necessary to show the Order ID in the view
            var bills = _context.Bills
                .Include(b => b.Order)
                .OrderByDescending(b => b.BillingDate)
                .ToList();

            return View(bills);
        }

        public IActionResult ManageMenu()
        {
            var menuItems = _context.Menus.ToList();
            return View(menuItems);
        }


        // GET: /Admin/AddItem
        // This just shows the blank form
        [HttpGet]
        public IActionResult AddItem()
        {
            return View();
        }

        // POST: /Admin/AddItem
        // This receives the data from the form and saves it
        [HttpPost]
        public async Task<IActionResult> AddItem(Menu item, IFormFile imageFile)
        {
            if (ModelState.IsValid)
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    // Create a unique filename
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                    string filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", fileName);

                    // Save the file
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(stream);
                    }
                    item.ImagePath = fileName;
                }

                _context.Menus.Add(item);
                await _context.SaveChangesAsync();
                return RedirectToAction("ManageMenu");
            }
            return View(item);
        }


        // --- EDIT ACTIONS ---

        // GET: /Admin/EditItem/5
        // GET: /Admin/EditItem/5
        [HttpGet]
        public IActionResult EditItem(int id)
        {
            var item = _context.Menus.Find(id);
            if (item == null)
            {
                return NotFound();
            }
            return View(item);
        }

        // POST: /Admin/EditItem/5
        [HttpPost]
        public async Task<IActionResult> EditItem(Menu item, IFormFile? imageFile)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // If a new image is uploaded
                    if (imageFile != null && imageFile.Length > 0)
                    {
                        // 1. Delete the old image from the folder if it exists
                        if (!string.IsNullOrEmpty(item.ImagePath))
                        {
                            string oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", item.ImagePath);
                            if (System.IO.File.Exists(oldPath))
                            {
                                System.IO.File.Delete(oldPath);
                            }
                        }

                        // 2. Save the new image
                        string fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                        string newPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", fileName);

                        using (var stream = new FileStream(newPath, FileMode.Create))
                        {
                            await imageFile.CopyToAsync(stream);
                        }

                        // 3. Update the path in the model
                        item.ImagePath = fileName;
                    }
                    else
                    {
                        // If no new image is uploaded, we must prevent EF from overwriting 
                        // the existing ImagePath with null. 
                        // We fetch the existing path from the database (AsNoTracking to avoid conflict)
                        var existingItem = _context.Menus.AsNoTracking().FirstOrDefault(m => m.Id == item.Id);
                        if (existingItem != null)
                        {
                            item.ImagePath = existingItem.ImagePath;
                        }
                    }

                    _context.Menus.Update(item);
                    await _context.SaveChangesAsync();
                    return RedirectToAction("ManageMenu");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Unable to save changes. Try again.");
                }
            }
            return View(item);
        }

        // --- DELETE ACTION ---

        // GET: /Admin/DeleteItem/5
        public IActionResult DeleteItem(int id)
        {
            var item = _context.Menus.Find(id);
            if (item != null)
            {
                // Delete the physical file from the images folder
                if (!string.IsNullOrEmpty(item.ImagePath))
                {
                    string filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", item.ImagePath);
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                }

                _context.Menus.Remove(item);
                _context.SaveChanges();
            }
            return RedirectToAction("ManageMenu");
        }
        //public IActionResult Reports() => View();
        public IActionResult Messages() => View();
        public IActionResult Profile() => View();
        public IActionResult AboutUs()
        {
            // You can pass system stats here if you like
            ViewBag.SystemVersion = "2.0.1";
            ViewBag.LastBackup = DateTime.Now.AddDays(-1).ToShortDateString();
            return View();
        }

        public IActionResult DeleteBill(int id)
        {
            var bill = _context.Bills.Find(id);
            if (bill != null)
            {
                _context.Bills.Remove(bill);
                _context.SaveChanges();
            }
            // Refresh the reports page after deletion
            return RedirectToAction("Reports");
        }
    }
}