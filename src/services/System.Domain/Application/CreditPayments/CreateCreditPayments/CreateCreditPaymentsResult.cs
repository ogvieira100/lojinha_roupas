namespace System.Domain.Application.CreditPayments.CreateCreditPayments
{
    public class CreateCreditPaymentsResult
    {
        public long Id { get; set; }
        public bool Success { get; set; }
        public string? Message { get; set; }
    }
}
