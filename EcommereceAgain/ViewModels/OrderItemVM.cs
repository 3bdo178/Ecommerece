namespace EcommereceAgain.ViewModels
{
    public class OrderItemVM
    {
        public int? OrderItemId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }

    }
}
