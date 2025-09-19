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

        public ShoppingCartController(IShoppingCartService cartService)
        {
            _cartService = cartService;
        }

        [HttpPost("addItem")]
        public async Task<IActionResult> AddItem([FromBody] AddItemRequest request)
        {
            if (!ModelState.IsValid) { return BadRequest(ModelState); }

            var cartItem = new CartItem(request.ItemName, request.Price, request.Quantity);
            var response = await _cartService.AddItem(request.CartId, cartItem);

            return Ok(response);
        }
    }
}