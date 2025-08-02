using MediatR;

namespace System.Domain.Application.SaleItems.CreateSaleItems
{
    public class CreateSaleItemsCommand : IRequest<CreateSaleItemsResult>
    {
        public long SaleId { get; set; }
        public long ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
