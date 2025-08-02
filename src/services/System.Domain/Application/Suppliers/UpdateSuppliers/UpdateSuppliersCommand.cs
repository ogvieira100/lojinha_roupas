using MediatR;

namespace System.Domain.Application.Suppliers.UpdateSuppliers
{
    public class UpdateSuppliersCommand : IRequest<UpdateSuppliersResult>
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Document { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
    }
}
