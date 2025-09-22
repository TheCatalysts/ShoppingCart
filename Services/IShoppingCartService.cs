using ShoppingCart.Models;

namespace ShoppingCart.Services
{
    public interface IShoppingCartService
    {
        Task<AddItemResponse> AddItem(AddItemRequest request);
    }
}
