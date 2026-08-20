using Microsoft.EntityFrameworkCore;
using FoodOrderSystem.Models;

namespace FoodOrderSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // These DbSets represent your tables in the database
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Admin> Admins { get; set; }

        public DbSet<Menu> Menus { get; set; }

        //public DbSet<Order> Orders { get; set; }
        //public DbSet<OrderItem> OrderItems { get; set; }
        //public DbSet<Bill> Bills { get; set; }



        public DbSet<Cart> Carts { get; set; }

        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Bill> Bills { get; set; }
    }
}