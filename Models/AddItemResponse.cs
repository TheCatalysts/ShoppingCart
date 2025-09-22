using System.ComponentModel.DataAnnotations;

namespace ShoppingCart.Models
{
    public class AddItemResponse
    {
        [Required]
        public int CartId { get; set; }
        public decimal Total { get; set; }
        public List<CartItem> Items { get; set; } = new();
    }
}
