using Lab3.Models;

namespace Lab3.Services;

public class OrderService : IOrderService
{
    private readonly IProductService _productService;
    private readonly List<Order> _orders = new();
    private int _nextId = 1;

    public OrderService(IProductService productService)
    {
        _productService = productService;
    }

    public IEnumerable<Order> GetAll() => _orders;

    public Order? GetById(int id) => _orders.FirstOrDefault(o => o.Id == id);

    public Order Add(string customerName, IEnumerable<int> productIds)
    {
        var products = productIds
            .Select(id => _productService.GetById(id))
            .Where(p => p is not null)!
            .Cast<Product>()
            .ToList();

        var order = new Order
        {
            Id = _nextId++,
            CustomerName = customerName,
            Products = products
        };
        _orders.Add(order);
        return order;
    }

    public bool Delete(int id)
    {
        var idx = _orders.FindIndex(o => o.Id == id);
        if (idx == -1) return false;
        _orders.RemoveAt(idx);
        return true;
    }
}


