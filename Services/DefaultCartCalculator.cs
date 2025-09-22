using ShoppingCart.Models;

namespace ShoppingCart.Services
{
    public class DefaultCartCalculator : ICartTotalCalculator
    {
        private readonly ILogger<DefaultCartCalculator> _logger;

        public DefaultCartCalculator(ILogger<DefaultCartCalculator> logger)
        {
            _logger = logger;
        }

        public decimal CalculateTotal(Cart cart)
        {
            decimal total = cart.Items.Sum(i => i.Price * i.Quantity);
            _logger.LogInformation($"Total Price of {total} has been successfully computed.");
            return decimal.Round(total, 2, MidpointRounding.AwayFromZero);
        }
    }
}
