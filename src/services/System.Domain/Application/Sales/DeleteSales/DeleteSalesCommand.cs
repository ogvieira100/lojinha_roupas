using MediatR;

namespace System.Domain.Application.Sales.DeleteSales
{
    public class DeleteSalesCommand : IRequest<DeleteSalesResult>
    {
        public long Id { get; set; }
    }
}
