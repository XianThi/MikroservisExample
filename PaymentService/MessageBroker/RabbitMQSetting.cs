namespace PaymentService.MessageBroker
{
    public class RabbitMQSetting
    {
        public string? HostName { get; set; }
        public string? UserName { get; set; }
        public string? Password { get; set; }
    }
    public static class RabbitMQQueues
    {
        public const string OrderValidationQueue = "orderValidationQueue";
        public const string PaymentQueue = "paymentQueue";
        public const string TransitQueue = "transitQueue";
    }
}
