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

        public Task<AddItemResponse> AddItem(int cartId, CartItem item)
        {
            var cart = EnsureCartExists(cartId);
            cart.AddOrMergeItem(item);

            _logger.LogInformation($"{item.ItemName} successfully added to Cart {cartId}");

            return Task.FromResult(new AddItemResponse
            {
                CartId = cartId,
                Total = cart.GetTotal(),
                Items = cart.Items
            });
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
