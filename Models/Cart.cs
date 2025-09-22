namespace ShoppingCart.Models
{
    public class Cart
    {
        public int CartId { get; set; }
        public List<CartItem> Items { get; set; } = new();

        public Cart(int cartId)
        {
            //if (cartId <= 0)
            //    throw new ArgumentOutOfRangeException(nameof(cartId), "CartId is invalid");
            CartId = cartId;
        }

        public void AddItemToCart(string itemName, decimal price, int quantity)
        {
            var item = new CartItem(itemName, price, quantity);
            AddOrMergeItem(item);
        }

        private void AddOrMergeItem(CartItem item)
        {
            var existing = Items.FirstOrDefault(i => i.ItemName == item.ItemName && i.Price == item.Price);
            if (existing != null)
                existing.AddQuantity(item.Quantity);
            else
                Items.Add(item);
        }

    }
}
