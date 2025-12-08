namespace PaymentService.Entities
{
    public class PaymentResult
    {
        public int Id { get; set; }
        public bool IsSuccessful { get; set; }
        public string FailureReason { get; set; } = string.Empty;
    }
}
