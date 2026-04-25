using EcommereceAgain.Models;

namespace EcommereceAgain.Repo.IRepo
{
    public interface IProductRepo
    {
        List<Product> GetAll();
        Product GetById(int id);
        void Add(Product product);
        void Update(Product product);
        void Delete(Product product);
        void Save();
    }
}
