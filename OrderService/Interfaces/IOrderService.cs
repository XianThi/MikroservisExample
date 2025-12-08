using OrderService.Entities;

namespace OrderService.Interfaces
{
    public interface IOrderService
    {
        Task<IEnumerable<Order>> GetAllOrdersAsync();
        Task<Order> GetOrderByIdAsync(int id);
        Task<int> AddOrderAsync(Order order);
        Task<int> DeleteOrderAsync(int id);
        Task<Order> UpdateOrder(Order order);
        Task UpdateOrderStatusAsync(int orderId, OrderStatus orderStatus);
    }
}
