using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Domain.Application.Customers.CreateCustomers;
using System.Domain.Application.Customers.UpdateCustomers;
using System.Domain.Application.Customers.DeleteCustomers;

using System.Domain.Data;
using Util.Utils;
using System.Domain.Models;

namespace System.Domain.Application.Customers
{
    public class CustomersHandler :
        IRequestHandler<CreateCustomersCommand, CreateCustomersResult>,
        IRequestHandler<UpdateCustomersCommand, UpdateCustomersResult>,
        IRequestHandler<DeleteCustomersCommand, DeleteCustomersResult>
    {
        private readonly IQueryCustomers _queryCustomers;
        private readonly SystemDbContext _systemDbContext;

        public CustomersHandler(IQueryCustomers queryCustomers, SystemDbContext systemDbContext)
        {
            _queryCustomers = queryCustomers;
            _systemDbContext = systemDbContext;
        }

        public async Task<CreateCustomersResult> Handle(CreateCustomersCommand request, CancellationToken cancellationToken)
        {
            var query = _queryCustomers.GetAllCustomers();
            var customerFind = await query.Where(c => c.CPF == request.CPF).AsNoTracking().FirstOrDefaultAsync();
            if (customerFind != null)
                throw new Exception("Cliente com o mesmo CPF já existe.");

            var customer = new Customer
            {
                Name = request.Name,
                CPF = request.CPF,
                Phone = request.Phone,
                Address = request.Address,
                CanUseCredit = request.CanUseCredit,
                DateCreated = CommonMethods.GetDateTimeNow(),
                IdUserInserted = 1,
                Active = true
            };
            _systemDbContext.Add(customer);
            await _systemDbContext.SaveChangesAsync(cancellationToken);
            return new CreateCustomersResult { Id = customer.Id };
        }

        public async Task<UpdateCustomersResult> Handle(UpdateCustomersCommand request, CancellationToken cancellationToken)
        {
            var query = _queryCustomers.GetAllCustomers();
            var customerFind = await query.Where(c => c.Id == request.Id).FirstOrDefaultAsync();
            if (customerFind == null)
                throw new Exception("Cliente não encontrado.");

            customerFind.Name = request.Name;
            customerFind.CPF = request.CPF;
            customerFind.Phone = request.Phone;
            customerFind.Address = request.Address;
            customerFind.CanUseCredit = request.CanUseCredit;
            customerFind.DateUpdated = CommonMethods.GetDateTimeNow();
            customerFind.IdUserUpdated = 1;
            await _systemDbContext.SaveChangesAsync(cancellationToken);
            return new UpdateCustomersResult();
        }

        public async Task<DeleteCustomersResult> Handle(DeleteCustomersCommand request, CancellationToken cancellationToken)
        {
            var query = _queryCustomers.GetAllCustomers();
            var customerFind = await query.Where(c => c.Id == request.Id).FirstOrDefaultAsync();
            if (customerFind == null)
                throw new Exception("Cliente não encontrado.");
            customerFind.Active = false;
            customerFind.DateUpdated = CommonMethods.GetDateTimeNow();
            customerFind.IdUserUpdated = 1;
            await _systemDbContext.SaveChangesAsync(cancellationToken);
            return new DeleteCustomersResult();
        }
    }
}
