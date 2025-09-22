using Microsoft.AspNetCore.Mvc;
using ShoppingCart.Models;
using ShoppingCart.Services;

namespace ShoppingCart.Controllers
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

            var response = await _cartService.AddItem(request);

            return Ok(response);
        }
    }
}