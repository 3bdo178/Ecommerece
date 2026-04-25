namespace EcommereceAgain.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }
        public string Description { get; set; }
        public int StockQuantity { get; set; }
        public List<OrderItem>? OrderItems { get; set; }
    }
}
