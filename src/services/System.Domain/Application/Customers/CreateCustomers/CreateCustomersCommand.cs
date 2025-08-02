using MediatR;

namespace System.Domain.Application.Customers.CreateCustomers
{
    public class CreateCustomersCommand : IRequest<CreateCustomersResult>
    {
        public string Name { get; set; }
        public string CPF { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public bool CanUseCredit { get; set; }
    }
}
