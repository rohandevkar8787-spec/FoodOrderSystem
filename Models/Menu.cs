using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodOrderSystem.Models
{
    public class Menu
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string ItemName { get; set; }

        public string Description { get; set; }

        [Required]
        [Range(0.01, 1000.00)]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal Price { get; set; }

        public string? ImagePath { get; set; }

        public string Category { get; set; } // e.g., Starter, Main Course, Dessert

        public bool IsAvailable { get; set; } = true;
    }
}