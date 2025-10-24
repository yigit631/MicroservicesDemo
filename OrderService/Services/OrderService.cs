
using OrderService.Models;

namespace OrderService.Services
{
    public interface IOrderService
    {
        IEnumerable<Order> GetAll();
        Order? GetById(int id);
        Order Create(Order order);
    }

    public class InMemoryOrderService : IOrderService
    {
        private readonly List<Order> _orders = new()
        {
            new Order { Id = 1, ProductId = 1, Quantity = 5 },
            new Order { Id = 2, ProductId = 2, Quantity = 1 }
        };

        public IEnumerable<Order> GetAll() => _orders;

        public Order? GetById(int id) =>
            _orders.FirstOrDefault(o => o.Id == id);

        public Order Create(Order order)
        {
            order.Id = _orders.Max(x => x.Id) + 1;
            _orders.Add(order);
            return order;
        }
    }
}
