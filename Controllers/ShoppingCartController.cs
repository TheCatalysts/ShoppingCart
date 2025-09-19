using Microsoft.AspNetCore.Mvc;
using ShoppingCart.Models;
using ShoppingCart.Services;

namespace ShoppingCartApi.Controllers
{
    [ApiController]
    [Route("shop")]
    public class ShoppingCartController : ControllerBase
    {
        private readonly IShoppingCartService _cartService;
        private readonly ILogger<ShoppingCartController> _logger;

        public ShoppingCartController(IShoppingCartService cartService, ILogger<ShoppingCartController> logger)
        {
            _cartService = cartService;
            _logger = logger;
        }

        [HttpPost("addItem")]
        public IActionResult AddItem([FromBody] AddItemRequest request)
        {
            if (!ModelState.IsValid) { return BadRequest(ModelState); }

            var cartItem = new CartItem(request.ItemName, request.Price, request.Quantity);
            var cart = _cartService.AddItem(request.CartId, cartItem);
            _logger.LogInformation($"Item {request.ItemName} added to Cart {request.CartId}. Total is now {cart.GetTotal()}.",
                cartItem.ItemName, cart.CartId, cart.GetTotal());
            var response = new
            {
                message = "Item added successfully",
                cartId = cart.CartId,
                total = cart.GetTotal(),
                items = cart.Items.Select(i => new
                {
                    itemName = i.ItemName,
                    price = i.Price,
                    quantity = i.Quantity
                })
            };

            return Ok(response);
        }
    }
}