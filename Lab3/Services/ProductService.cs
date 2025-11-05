using Lab3.Models;

namespace Lab3.Services;

public class ProductService : IProductService
{
    private readonly List<Product> _products = new()
    {
        new Product { Id = 1, Name = "Bút bi", Price = 5000 },
        new Product { Id = 2, Name = "Vở 100 trang", Price = 12000 },
        new Product { Id = 3, Name = "Thước kẻ", Price = 8000 }
    };

    private int _nextId = 4;

    public IEnumerable<Product> GetAll() => _products;

    public Product? GetById(int id) => _products.FirstOrDefault(p => p.Id == id);

    public Product Add(Product product)
    {
        var item = new Product { Id = _nextId++, Name = product.Name, Price = product.Price };
        _products.Add(item);
        return item;
    }

    public Product? Update(int id, Product product)
    {
        var idx = _products.FindIndex(p => p.Id == id);
        if (idx == -1) return null;
        _products[idx] = new Product { Id = id, Name = product.Name, Price = product.Price };
        return _products[idx];
    }

    public bool Delete(int id)
    {
        var idx = _products.FindIndex(p => p.Id == id);
        if (idx == -1) return false;
        _products.RemoveAt(idx);
        return true;
    }
}


