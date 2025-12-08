using ProductService.Exceptions;
using ProductService.Interfaces;
using RabbitMQ.Common.Configuration;
using RabbitMQ.Common.Events;
using RabbitMQ.Common.Publishers;

namespace ProductService.EventHandlers
{
    public class StockUpdateRequestEventHandler : IEventHandler<StockUpdateRequestEvent>
    {
        private readonly IEventPublisher _eventPublisher;
        private readonly IProductService _productService;
        private readonly ILogger<StockUpdateRequestEventHandler> _logger = 
            LoggerFactory.Create(builder => builder.AddConsole())
            .CreateLogger<StockUpdateRequestEventHandler>();
        public StockUpdateRequestEventHandler(IEventPublisher eventPublisher, IProductService productService)
        {
            _eventPublisher = eventPublisher;
            _productService = productService;
        }
        public async Task HandleAsync(StockUpdateRequestEvent @event)
        {
            _logger.LogInformation(
                "Processing stock update request for OrderId: {OrderId}, Type: {UpdateType}, Items: {ItemCount}",
                @event.OrderId, @event.UpdateType, @event.Items.Count);
            var stockUpdateFailedEvent = new StockUpdateFailedEvent
            {
                OrderId = @event.OrderId,
                FailedItems = new List<FailedStockUpdate>()
            };
            try
            {
                foreach (var item in @event.Items)
                {
                    _logger.LogInformation(
                        "Updating stock for ProductId: {ProductId}, Quantity: {Quantity}",
                        item.ProductId, item.Quantity);
                    // 1. Stok güncelle
                    var oldStock = await _productService.GetStockAsync(item.ProductId);
                    var quantity = @event.UpdateType == StockUpdateType.Reduce ?
                        -item.Quantity : item.Quantity;
                    if (oldStock + quantity < 0)
                    {
                        stockUpdateFailedEvent.FailedItems.Add(new FailedStockUpdate
                        {
                            ProductId = item.ProductId,
                            Quantity = item.Quantity
                        });
                        continue;
                    }
                    if(stockUpdateFailedEvent.FailedItems.Any())
                    {
                        // Eğer herhangi bir ürün için stok güncellemesi başarısız olduysa, diğer ürünlerin stok güncellemelerini atla
                        continue;
                    }
                    await _productService.UpdateStockAsync(item.ProductId, quantity);
                    var newStock = await _productService.GetStockAsync(item.ProductId);
                    _logger.LogInformation(
                        "Stock update result for ProductId {ProductId}: Success={Success}, Old={OldStock}, New={NewStock}",
                        item.ProductId, true, oldStock, newStock);
                    // 2. Stok güncellendi event'i yayınla
                    var stockUpdatedEvent = new StockUpdatedEvent
                    {
                        ProductId = item.ProductId,
                        OrderId = @event.OrderId,
                        OldStock = oldStock,
                        NewStock = newStock,
                        QuantityChanged = item.Quantity,
                        UpdateType = @event.UpdateType
                    };

                    await _eventPublisher.PublishAsync(
                        stockUpdatedEvent,
                        ExchangeNames.ProductExchange,
                        RoutingKeys.StockUpdated);
                    _logger.LogInformation(
                        "StockUpdatedEvent published for ProductId: {ProductId}",
                        item.ProductId);
                }
            }
            catch (InsufficientStockException ex)
            {
                // 3. Stok yetersizse compensation event'i yayınla
                var insufficientStockEvent = new InsufficientStockEvent
                {
                    OrderId = @event.OrderId,
                    ProductId = ex.ProductId,
                    RequestedQuantity = ex.RequestedQuantity,
                    AvailableStock = ex.AvailableStock,
                };

                await _eventPublisher.PublishAsync(
                    insufficientStockEvent,
                    ExchangeNames.ProductExchange,
                    RoutingKeys.InsufficientStock);
            }
            if (stockUpdateFailedEvent.FailedItems.Any())
            {
                stockUpdateFailedEvent.UpdateType = @event.UpdateType;
                stockUpdateFailedEvent.Reason = "Some stock updates failed due to insufficient stock.";
                await _eventPublisher.PublishAsync(
                    stockUpdateFailedEvent,
                    ExchangeNames.ProductExchange,
                    RoutingKeys.StockUpdateFailed);
                _logger.LogWarning(
                    "StockUpdateFailedEvent published for OrderId: {OrderId}, FailedItems: {FailedCount}",
                    @event.OrderId, stockUpdateFailedEvent.FailedItems.Count);
            }
        }
    }

}
