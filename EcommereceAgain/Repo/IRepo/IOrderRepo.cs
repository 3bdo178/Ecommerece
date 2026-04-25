using EcommereceAgain.Models;

namespace EcommereceAgain.Repo.IRepo
{
    public interface IOrderRepo
    {
            List<Order> GetAll();
            Order GetById(int id);
            void Add(Order order);
            void Update(Order order);
            void Delete(Order order);
            void Save();
    }
}
