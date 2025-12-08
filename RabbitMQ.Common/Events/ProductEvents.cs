using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RabbitMQ.Common.Events
{
    public class ProductStockUpdatedEvent : BaseEvent
    {
        public int ProductId { get; set; }
        public int OldStock { get; set; }
        public int NewStock { get; set; }
        public StockUpdateReason Reason { get; set; }
    }

    public enum StockUpdateReason
    {
        OrderCreated,
        StockAdjustment,
        NewShipment
    }
    public class StockUpdateRequestEvent : BaseEvent
    {
        public int OrderId { get; set; }
        public List<OrderItemDto> Items { get; set; } = new();
        public StockUpdateType UpdateType { get; set; }
    }

    public enum StockUpdateType
    {
        Reduce,  // Sipariş için stok azalt
        Increase // İade için stok artır
    }

    public class StockUpdatedEvent : BaseEvent
    {
        public int ProductId { get; set; }
        public int OrderId { get; set; }
        public int OldStock { get; set; }
        public int NewStock { get; set; }
        public int QuantityChanged { get; set; }
        public StockUpdateType UpdateType { get; set; }
    }

    public class InsufficientStockEvent : BaseEvent
    {
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public int RequestedQuantity { get; set; }
        public int AvailableStock { get; set; }
        public string Reason { get; set; } = string.Empty;
    }

    public class StockUpdateFailedEvent : BaseEvent
    {
        public int OrderId { get; set; }
        public List<FailedStockUpdate> FailedItems { get; set; } = new();
        public StockUpdateType UpdateType { get; set; }
        public string Reason { get; set; } = string.Empty;
    }

    public class FailedStockUpdate
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public string Reason { get; set; } = string.Empty;
    }

    public class OrderCancelledEvent : BaseEvent
    {
        public int OrderId { get; set; }
        public string Reason { get; set; }
    }
}
