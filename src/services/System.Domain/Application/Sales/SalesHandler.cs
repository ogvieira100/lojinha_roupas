using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Domain.Application.Sales.CreateSales;
using System.Domain.Application.Sales.UpdateSales;
using System.Domain.Application.Sales.DeleteSales;
using System.Domain.Models.Sales;
using System.Domain.Data;
using Util.Utils;

namespace System.Domain.Application.Sales
{
    public class SalesHandler :
        IRequestHandler<CreateSalesCommand, CreateSalesResult>,
        IRequestHandler<UpdateSalesCommand, UpdateSalesResult>,
        IRequestHandler<DeleteSalesCommand, DeleteSalesResult>
    {
        private readonly ISalesQuery _salesQuery;
        private readonly SystemDbContext _systemDbContext;

        public SalesHandler(ISalesQuery salesQuery, SystemDbContext systemDbContext)
        {
            _salesQuery = salesQuery;
            _systemDbContext = systemDbContext;
        }

        public async Task<CreateSalesResult> Handle(CreateSalesCommand request, CancellationToken cancellationToken)
        {
            var sale = new Sale
            {
                CustomerId = request.CustomerId,
                SaleDate = request.SaleDate,
                TotalAmount = request.TotalAmount,
                IsPaid = request.IsPaid,
                PaymentType = request.PaymentType,
                DateCreated = CommonMethods.GetDateTimeNow(),
                IdUserInserted = 1,
                Active = true
            };
            _systemDbContext.Add(sale);
            await _systemDbContext.SaveChangesAsync(cancellationToken);
            return new CreateSalesResult { Id = sale.Id };
        }

        public async Task<UpdateSalesResult> Handle(UpdateSalesCommand request, CancellationToken cancellationToken)
        {
            var query = _salesQuery.GetAllSales();
            var saleFind = await query.Where(s => s.Id == request.Id).FirstOrDefaultAsync();
            if (saleFind == null)
                throw new Exception("Venda não encontrada.");

            saleFind.CustomerId = request.CustomerId;
            saleFind.SaleDate = request.SaleDate;
            saleFind.TotalAmount = request.TotalAmount;
            saleFind.IsPaid = request.IsPaid;
            saleFind.PaymentType = request.PaymentType;
            saleFind.DateUpdated = CommonMethods.GetDateTimeNow();
            saleFind.IdUserUpdated = 1;
            await _systemDbContext.SaveChangesAsync(cancellationToken);
            return new UpdateSalesResult();
        }

        public async Task<DeleteSalesResult> Handle(DeleteSalesCommand request, CancellationToken cancellationToken)
        {
            var query = _salesQuery.GetAllSales();
            var saleFind = await query.Where(s => s.Id == request.Id).FirstOrDefaultAsync();
            if (saleFind == null)
                throw new Exception("Venda não encontrada.");
            saleFind.Active = false;
            saleFind.DateUpdated = CommonMethods.GetDateTimeNow();
            saleFind.IdUserUpdated = 1;
            await _systemDbContext.SaveChangesAsync(cancellationToken);
            return new DeleteSalesResult();
        }
    }
}
