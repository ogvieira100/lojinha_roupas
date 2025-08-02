using MediatR;

namespace System.Domain.Application.Suppliers.DeleteSuppliers
{
    public class DeleteSuppliersCommand : IRequest<DeleteSuppliersResult>
    {
        public long Id { get; set; }
    }
}
