namespace ProductService.Exceptions
{
    public class InsufficientStockException : Exception
    {
        public int ProductId { get; }
        public int RequestedQuantity { get; }
        public int AvailableStock { get; }

        public InsufficientStockException(int productId, int requestedQuantity, int availableStock)
            : base($"Insufficient stock for product {productId}. Available: {availableStock}, Requested: {requestedQuantity}")
        {
            ProductId = productId;
            RequestedQuantity = requestedQuantity;
            AvailableStock = availableStock;
        }
    }
}
