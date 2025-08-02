using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Domain.Application.CustomerCredits.CreateCustomerCredits;
using System.Domain.Application.CustomerCredits.UpdateCustomerCredits;
using System.Domain.Application.CustomerCredits.DeleteCustomerCredits;
using System.Domain.Models.CustomerCredits;
using System.Domain.Data;
using Util.Utils;

namespace System.Domain.Application.CustomerCredits
{
    public class CustomerCreditsHandler :
        IRequestHandler<CreateCustomerCreditsCommand, CreateCustomerCreditsResult>,
        IRequestHandler<UpdateCustomerCreditsCommand, UpdateCustomerCreditsResult>,
        IRequestHandler<DeleteCustomerCreditsCommand, DeleteCustomerCreditsResult>
    {
        private readonly ICustomerCreditsQuery _customerCreditsQuery;
        private readonly SystemDbContext _systemDbContext;

        public CustomerCreditsHandler(ICustomerCreditsQuery customerCreditsQuery, SystemDbContext systemDbContext)
        {
            _customerCreditsQuery = customerCreditsQuery;
            _systemDbContext = systemDbContext;
        }

        public async Task<CreateCustomerCreditsResult> Handle(CreateCustomerCreditsCommand request, CancellationToken cancellationToken)
        {
            var customerCredit = new CustomerCredit
            {
                CustomerId = request.CustomerId,
                SaleId = request.SaleId,
                CreditAmount = request.CreditAmount,
                OutstandingBalance = request.OutstandingBalance,
                CreditDate = request.CreditDate,
                DateCreated = CommonMethods.GetDateTimeNow(),
                IdUserInserted = 1,
                Active = true
            };
            _systemDbContext.Add(customerCredit);
            await _systemDbContext.SaveChangesAsync(cancellationToken);
            return new CreateCustomerCreditsResult { Id = customerCredit.Id };
        }

        public async Task<UpdateCustomerCreditsResult> Handle(UpdateCustomerCreditsCommand request, CancellationToken cancellationToken)
        {
            var query = _customerCreditsQuery.GetAllCustomerCredits();
            var customerCreditFind = await query.Where(c => c.Id == request.Id).FirstOrDefaultAsync();
            if (customerCreditFind == null)
                throw new Exception("Crédito do cliente não encontrado.");

            customerCreditFind.CustomerId = request.CustomerId;
            customerCreditFind.SaleId = request.SaleId;
            customerCreditFind.CreditAmount = request.CreditAmount;
            customerCreditFind.OutstandingBalance = request.OutstandingBalance;
            customerCreditFind.CreditDate = request.CreditDate;
            customerCreditFind.DateUpdated = CommonMethods.GetDateTimeNow();
            customerCreditFind.IdUserUpdated = 1;
            await _systemDbContext.SaveChangesAsync(cancellationToken);
            return new UpdateCustomerCreditsResult();
        }

        public async Task<DeleteCustomerCreditsResult> Handle(DeleteCustomerCreditsCommand request, CancellationToken cancellationToken)
        {
            var query = _customerCreditsQuery.GetAllCustomerCredits();
            var customerCreditFind = await query.Where(c => c.Id == request.Id).FirstOrDefaultAsync();
            if (customerCreditFind == null)
                throw new Exception("Crédito do cliente não encontrado.");
            customerCreditFind.Active = false;
            customerCreditFind.DateUpdated = CommonMethods.GetDateTimeNow();
            customerCreditFind.IdUserUpdated = 1;
            await _systemDbContext.SaveChangesAsync(cancellationToken);
            return new DeleteCustomerCreditsResult();
        }
    }
}
