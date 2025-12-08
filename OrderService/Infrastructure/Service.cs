using Microsoft.OpenApi.Extensions;
using OrderService.Entities;
using OrderService.Interfaces;

namespace OrderService.Infrastructure
{
    public class Service : IOrderService
    {
        private readonly IOrderRepository _orderRepository;

        public Service(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }
        public async Task<int> AddOrderAsync(Order order)
        {
            return await _orderRepository.AddOrderAsync(order);
        }

        public async Task<int> DeleteOrderAsync(int id)
        {
            return await _orderRepository.DeleteOrderAsync(id);
        }

        public async Task<IEnumerable<Order>> GetAllOrdersAsync()
        {
            return await _orderRepository.GetAllOrdersAsync();
        }

        public async Task<Order> GetOrderByIdAsync(int id)
        {
            return await _orderRepository.GetOrderByIdAsync(id);
        }

        public async Task<Order> UpdateOrder(Order order)
        {
            return await _orderRepository.UpdateOrder(order);
        }

        public Task UpdateOrderStatusAsync(int orderId, OrderStatus orderStatus)
        {
            return _orderRepository.UpdateOrderStatusAsync(orderId, orderStatus.ToString());
        }
    }
}
