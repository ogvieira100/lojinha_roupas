using MediatR;
using System;

namespace System.Domain.Application.CustomerCredits.CreateCustomerCredits
{
    public class CreateCustomerCreditsCommand : IRequest<CreateCustomerCreditsResult>
    {
        public long CustomerId { get; set; }
        public long SaleId { get; set; }
        public decimal CreditAmount { get; set; }
        public decimal OutstandingBalance { get; set; }
        public DateTime CreditDate { get; set; } = DateTime.Now;
    }
}
