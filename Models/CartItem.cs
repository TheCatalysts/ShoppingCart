namespace ShoppingCart.Models
{
    public class CartItem
    {
        public string ItemName { get; set; }

        public decimal Price { get; set; }

        public int Quantity { get; set; }

        public CartItem(string itemName , decimal price, int quantity)
        {
            ItemName = itemName;
            Price = price;
            Quantity = quantity;
        }

        public void AddQuantity(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity added is invalid");
            Quantity += quantity;
        }
    }
   
}
