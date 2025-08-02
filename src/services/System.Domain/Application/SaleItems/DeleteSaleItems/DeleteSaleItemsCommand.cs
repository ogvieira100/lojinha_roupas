using MediatR;

namespace System.Domain.Application.SaleItems.DeleteSaleItems
{
    public class DeleteSaleItemsCommand : IRequest<DeleteSaleItemsResult>
    {
        public long Id { get; set; }
    }
}
