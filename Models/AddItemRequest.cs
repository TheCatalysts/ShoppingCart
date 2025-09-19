using System.ComponentModel.DataAnnotations;

namespace ShoppingCart.Models
{
    public class AddItemRequest
    {
        [Required]
        public int CartId { get; set; }

        [Required]
        public string ItemName { get; set; } = string.Empty;

        [Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }
}
