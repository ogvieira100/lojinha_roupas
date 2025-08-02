using MediatR;

namespace System.Domain.Application.Suppliers.CreateSuppliers
{
    public class CreateSuppliersCommand : IRequest<CreateSuppliersResult>
    {
        public string Name { get; set; }
        public string Document { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
    }
}
