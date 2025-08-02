using MediatR;

namespace System.Domain.Application.SaleItems.UpdateSaleItems
{
    public class UpdateSaleItemsCommand : IRequest<UpdateSaleItemsResult>
    {
        public long Id { get; set; }
        public long SaleId { get; set; }
        public long ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
