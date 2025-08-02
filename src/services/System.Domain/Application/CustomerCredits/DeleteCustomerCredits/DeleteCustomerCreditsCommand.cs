using MediatR;

namespace System.Domain.Application.CustomerCredits.DeleteCustomerCredits
{
    public class DeleteCustomerCreditsCommand : IRequest<DeleteCustomerCreditsResult>
    {
        public long Id { get; set; }
    }
}
