using MediatR;

namespace System.Domain.Application.Customers.DeleteCustomers
{
    public class DeleteCustomersCommand : IRequest<DeleteCustomersResult>
    {
        public long Id { get; set; }
    }
}
