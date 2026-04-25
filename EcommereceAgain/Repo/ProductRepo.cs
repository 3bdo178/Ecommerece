using EcommereceAgain.Models;
using EcommereceAgain.Repo.IRepo;

namespace EcommereceAgain.Repo
{
    public class ProductRepo : IProductRepo
    {
        readonly AppDBContext _context;
        public ProductRepo(AppDBContext context)
        {
            _context = context;
        }
        public void Add(Product product)
        {
            _context.Products.Add(product);
        }

        public void Delete(Product product)
        {
            _context.Products.Remove(product);
        }

        public List<Product> GetAll()
        {
            return _context.Products.ToList();
        }

        public Product GetById(int id)
        {
            return _context.Products.FirstOrDefault(p => p.ProductId == id);
        }

        public void Save()
        {
            _context.SaveChanges();
        }

        public void Update(Product product)
        {
            _context.Products.Update(product);
        }
    }
}
