using EcommereceAgain.Models;

namespace EcommereceAgain.Repo.IRepo
{
    public interface ICustomerRepo
    {
        List<Customer> GetAll();
        Customer GetById(int id);
        void Add(Customer customer);
        void Update(Customer customer);
        void Delete(Customer customer);
        void Save();
    }
}
