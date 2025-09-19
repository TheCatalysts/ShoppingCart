using ShoppingCart.Models;

namespace ShoppingCart.Services
{
    public interface IShoppingCartService
    {
        Cart AddItem(int CartId,CartItem cartItem);
    }
}
