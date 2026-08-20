using Microsoft.AspNetCore.Mvc;
using FoodOrderSystem.Data;
using FoodOrderSystem.Models;
using System.Linq;

namespace FoodOrderSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Account/CustomerLogin
        public IActionResult CustomerLogin() => View();

        [HttpPost]
        public IActionResult CustomerLogin(string username, string password)
        {
            var user = _context.Customers.FirstOrDefault(u => u.Username == username && u.Password == password);
            if (user != null)
            {
                 HttpContext.Session.SetString("UserId", user.Id.ToString());
                HttpContext.Session.SetString("UserName", user.Name);
                // Redirect to: Action "Dashboard", Controller "Customer"
                return RedirectToAction("Dashboard", "Customer");
            }
            ViewBag.Error = "Invalid Customer Credentials";
            return View();
        }

        // GET: /Account/AdminLogin
        public IActionResult AdminLogin() => View();

        [HttpPost]
        public IActionResult AdminLogin(string username, string password)
        {
            var admin = _context.Admins.FirstOrDefault(u => u.Username == username && u.Password == password);
            if (admin != null)
            {

                HttpContext.Session.SetString("UserId", admin.Id.ToString());
                HttpContext.Session.SetString("UserName", admin.Name);
                // Redirect to: Action "Dashboard", Controller "Admin"
                return RedirectToAction("Dashboard", "Admin");
            }
            ViewBag.Error = "Invalid Admin Credentials";
            return View();
        }

        // GET: /Account/Register
        public IActionResult Register() => View();

        [HttpPost]
        public IActionResult Register(Customer customer)
        {
            if (ModelState.IsValid)
            {
                _context.Customers.Add(customer);
                _context.SaveChanges();
                return RedirectToAction("CustomerLogin");
            }
            return View(customer);
        }

        // GET: /Account/RegisterAdmin
        public IActionResult RegisterAdmin() => View();

        [HttpPost]
        public IActionResult RegisterAdmin(Admin admin)
        {
            if (ModelState.IsValid)
            {
                _context.Admins.Add(admin);
                _context.SaveChanges();
                return RedirectToAction("AdminLogin");
            }
            return View(admin);
        }

        public IActionResult CustomerDashboard() => View();
        public IActionResult AdminDashboard() => View();
    }
}