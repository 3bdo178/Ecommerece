using EcommereceAgain.Models;

namespace EcommereceAgain.ViewModels
{
    public class OrderVM
    {
        public int? OrderId { get; set; }
        public int CustomerId { get; set; }
        public DateTime OrderDate { get; set; }
        public double? TotalAmount { get; set; }
        public List<Customer>? Customers { get; set; }
        public List<OrderItemVM>? OrderItems { get; set; }

    }
}
