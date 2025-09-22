using ShoppingCart.Models;

namespace ShoppingCart.Services
{
    public interface ICartTotalCalculator
    {
        decimal CalculateTotal(Cart cart);
    }
}
