using MediatR;

namespace System.Domain.Application.Customers.UpdateCustomers
{
    public class UpdateCustomersCommand : IRequest<UpdateCustomersResult>
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string CPF { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public bool CanUseCredit { get; set; }
    }
}
