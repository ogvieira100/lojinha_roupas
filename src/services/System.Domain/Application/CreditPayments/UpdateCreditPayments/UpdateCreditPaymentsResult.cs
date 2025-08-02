namespace System.Domain.Application.CreditPayments.UpdateCreditPayments
{
    public class UpdateCreditPaymentsResult
    {
        public long Id { get; set; }
        public bool Success { get; set; }
        public string? Message { get; set; }
    }
}
