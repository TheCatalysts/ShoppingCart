using ShoppingCart.Models;

namespace ShoppingCart.Services
{
    public interface IShoppingCartService
    {
        Task<AddItemResponse> AddItem(int CartId,CartItem cartItem);
    }
}
