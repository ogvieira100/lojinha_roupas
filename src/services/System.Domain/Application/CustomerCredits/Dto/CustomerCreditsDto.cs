namespace System.Domain.Application.CustomerCredits.Dto
{
    public class CustomerCreditsDto
    {
        public long Id { get; set; }
        public long CustomerId { get; set; }
        public long? SaleId { get; set; }
        public decimal Value { get; set; }
        public DateTime Date { get; set; }
        public bool Active { get; set; }
        public string? Description { get; set; }
        public string? CustomerName { get; set; }
        public string? SaleCode { get; set; }
    }
}
