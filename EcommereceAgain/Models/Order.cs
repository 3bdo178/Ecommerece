namespace EcommereceAgain.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public DateTime OrderDate { get; set; }
        public double TotalAmount { get; set; }
        public List<OrderItem>? OrderItems { get; set; }
        public Customer? Customer { get; set; }
    }
}
