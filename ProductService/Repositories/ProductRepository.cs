
using ProductService.Models;

namespace ProductService.Repositories
{
    public interface IProductRepository
    {
        IEnumerable<Product> GetAll();
        Product? GetById(int id);
        void Add(Product p);
    }

    public class InMemoryProductRepository : IProductRepository
    {
        private readonly List<Product> _products = new()
        {
            new Product { Id = 1, Name = "Beton Harcı", Price = 1000, Stock = 50 },
            new Product { Id = 2, Name = "Demir Kiriş", Price = 2500, Stock = 20 },
            new Product { Id = 3, Name = "Tuğla Paleti", Price = 800, Stock = 100 }
        };

        public IEnumerable<Product> GetAll() => _products;

        public Product? GetById(int id) =>
            _products.FirstOrDefault(p => p.Id == id);

        public void Add(Product p)
        {
            p.Id = _products.Max(x => x.Id) + 1;
            _products.Add(p);
        }
    }
}
