namespace System.Domain.Application.SaleItems.Dto
{
    public class SaleItemDto
    {
        public long Id { get; set; }
        public long SaleId { get; set; }
        public long ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
