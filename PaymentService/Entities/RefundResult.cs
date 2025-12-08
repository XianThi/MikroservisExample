namespace PaymentService.Entities
{
    public class RefundResult
    {
        public int PaymentId { get; set; }
        public int RefundId { get; set; }
        public bool IsSuccessful { get; set; }
        public string? FailureReason { get; set; }
    }
}
