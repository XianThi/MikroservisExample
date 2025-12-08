using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderService.Entities;
using OrderService.Interfaces;
using RabbitMQ.Common.Events;

namespace OrderService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly IRabbitMQPublisher _rabbitMqPublisher;

        public OrderController(IOrderService orderService, IRabbitMQPublisher rabbitMqPublisher)
        {
            _orderService = orderService;
            _rabbitMqPublisher = rabbitMqPublisher;
        }
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetOrders()
        {
            var orders = await _orderService.GetAllOrdersAsync();
            return Ok(orders);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetOrderById(int id)
        {
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null)
            {
                return NotFound();
            }
            return Ok(order);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> PostOrder(Order order)
        {
            var createdOrder = await _orderService.AddOrderAsync(order);
            if (createdOrder == 0)
            {
                return BadRequest("Order could not be created.");
            }
            var orderEvent = new OrderCreatedEvent
            {
                OrderId = order.Id,
                CustomerId = order.CustomerId,
                TotalAmount = order.TotalPrice,
                Items = order.Items.Select(i => new OrderItemDto
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    Price = i.Price
                }).ToList()
            };

            await _rabbitMqPublisher.PublishOrderCreatedAsync(orderEvent);
            return CreatedAtAction(nameof(GetOrderById), new { id = createdOrder }, order);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> PutOrder(int id, Order order)
        {
            if (id != order.Id)
            {
                return BadRequest();
            }
            var updatedOrder = await _orderService.UpdateOrder(order);
            return Ok(updatedOrder);
        }

    }
}
