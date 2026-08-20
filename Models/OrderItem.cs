using System.ComponentModel.DataAnnotations.Schema;

namespace FoodOrderSystem.Models
{
    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int MenuId { get; set; }
        public int Quantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; } // Price at the time of purchase

        public virtual Order Order { get; set; }
        public virtual Menu Menu { get; set; }
    }
}