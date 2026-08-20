using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodOrderSystem.Models
{
    public class Cart
    {
        [Key]
        public int Id { get; set; }

        public int CustomerId { get; set; }

        public int MenuId { get; set; }

        [Required]
        public int Quantity { get; set; }

        // Navigation properties to pull Name/Price/Image easily
        [ForeignKey("MenuId")]
        public virtual Menu Menu { get; set; }
    }
}