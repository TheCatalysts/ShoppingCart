using ShoppingCart.Models;

namespace ShoppingCart.Services
{
    public class ShoppingCartService : IShoppingCartService
    {
        private readonly Dictionary<int, Cart> _carts = new();
        private readonly ILogger<ShoppingCartService> _logger;

        public ShoppingCartService(ILogger<ShoppingCartService> logger)
        {
            _logger = logger;
        }

        public Cart AddItem(int cartId, CartItem item)
        {
            var cart = EnsureCartExists(cartId);
            cart.AddOrMergeItem(item);
            _logger.LogInformation($"Added {item.Quantity} x {item.ItemName} to cart {cartId}",
            item.Quantity, item.ItemName, cartId);
            return cart;
        }

        private Cart EnsureCartExists(int cartId)
        {
            if (!_carts.TryGetValue(cartId, out var cart))
            {
                cart = new Cart(cartId);
                _carts[cartId] = cart;
                _logger.LogInformation("Created new cart with ID {CartId}", cartId);
            }
            return cart;
        }
    }
}
