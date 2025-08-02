namespace System.Domain.Application.CreditPayments.DeleteCreditPayments
{
    public class DeleteCreditPaymentsResult
    {
        public long Id { get; set; }
        public bool Success { get; set; }
        public string? Message { get; set; }
    }
}
