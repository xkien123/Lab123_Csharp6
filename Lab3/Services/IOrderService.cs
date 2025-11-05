using Lab3.Models;

namespace Lab3.Services;

public interface IOrderService
{
    IEnumerable<Order> GetAll();
    Order? GetById(int id);
    Order Add(string customerName, IEnumerable<int> productIds);
    bool Delete(int id);
}


