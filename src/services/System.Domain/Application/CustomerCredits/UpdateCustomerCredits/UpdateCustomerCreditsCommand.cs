using MediatR;
using System;

namespace System.Domain.Application.CustomerCredits.UpdateCustomerCredits
{
    public class UpdateCustomerCreditsCommand : IRequest<UpdateCustomerCreditsResult>
    {
        public long Id { get; set; }
        public long CustomerId { get; set; }
        public long SaleId { get; set; }
        public decimal CreditAmount { get; set; }
        public decimal OutstandingBalance { get; set; }
        public DateTime CreditDate { get; set; } = DateTime.Now;
    }
}
