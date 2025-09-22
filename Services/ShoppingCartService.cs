using ShoppingCart.Models;

namespace ShoppingCart.Services
{
    public class ShoppingCartService : IShoppingCartService
    {
        private readonly Dictionary<int, Cart> _carts = new();
        private readonly ILogger<ShoppingCartService> _logger;
        private readonly ICartTotalCalculator _totalCalculator;

        public ShoppingCartService(ILogger<ShoppingCartService> logger, ICartTotalCalculator totalCalculator)
        {
            _logger = logger;
            _totalCalculator = totalCalculator;
        }

        public Task<AddItemResponse> AddItem(AddItemRequest itemRequest)
        {
            var cart = EnsureCartExists(itemRequest.CartId);
            cart.AddItemToCart(itemRequest.ItemName, itemRequest.Price, itemRequest.Quantity);

            var total = _totalCalculator.CalculateTotal(cart);

            _logger.LogInformation($"{itemRequest.Quantity} X {itemRequest.ItemName} successfully added to Cart {itemRequest.CartId}");

            return Task.FromResult(new AddItemResponse
            {
                CartId = cart.CartId,
                Total = total,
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
