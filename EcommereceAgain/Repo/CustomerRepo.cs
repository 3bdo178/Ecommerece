using EcommereceAgain.Models;
using EcommereceAgain.Repo.IRepo;

namespace EcommereceAgain.Repo
{
    public class CustomerRepo : ICustomerRepo
    {
        readonly AppDBContext _context;
        public CustomerRepo(AppDBContext context)
        {
            _context = context;
        }
        public void Add(Customer customer)
        {
            _context.Customers.Add(customer);
        }

        public void Delete(Customer customer)
        {
            _context.Customers.Remove(customer);
        }

        public List<Customer> GetAll()
        {
            return _context.Customers.ToList();
        }

        public Customer GetById(int id)
        {
            return _context.Customers.FirstOrDefault(c => c.CustomerId == id);
        }

        public void Save()
        {
            _context.SaveChanges();
        }

        public void Update(Customer customer)
        {
            _context.Customers.Update(customer);
        }
        }
    }
