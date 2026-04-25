using EcommereceAgain.Models;
using EcommereceAgain.Repo.IRepo;
using Microsoft.EntityFrameworkCore;

namespace EcommereceAgain.Repo
{
    public class OrderRepo : IOrderRepo
    {
        readonly AppDBContext _context;
        public OrderRepo(AppDBContext context)
        {
            _context = context;
        }
        public void Add(Order order)
        {
            _context.Orders.Add(order);
        }

        public void Delete(Order order)
        {
            _context.Orders.Remove(order);
        }

        public List<Order> GetAll()
        {
            return _context.Orders.Include(o => o.Customer).Include(o => o.OrderItems).ThenInclude(o => o.Product).ToList();
        }

        public Order GetById(int id)
        {
            return _context.Orders.Include(o => o.Customer).Include(o => o.OrderItems).ThenInclude(o => o.Product).FirstOrDefault(o => o.OrderId == id);
        }

        public void Save()
        {
            _context.SaveChanges();
        }

        public void Update(Order order)
        {
            _context.Orders.Update(order);
        }
    }
}
