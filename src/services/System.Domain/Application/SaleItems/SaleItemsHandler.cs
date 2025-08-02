using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Domain.Application.SaleItems.CreateSaleItems;
using System.Domain.Application.SaleItems.UpdateSaleItems;
using System.Domain.Application.SaleItems.DeleteSaleItems;
using System.Domain.Models.SaleItems;
using System.Domain.Data;
using Util.Utils;

namespace System.Domain.Application.SaleItems
{
    public class SaleItemsHandler :
        IRequestHandler<CreateSaleItemsCommand, CreateSaleItemsResult>,
        IRequestHandler<UpdateSaleItemsCommand, UpdateSaleItemsResult>,
        IRequestHandler<DeleteSaleItemsCommand, DeleteSaleItemsResult>
    {
        private readonly ISaleItemsQuery _saleItemsQuery;
        private readonly SystemDbContext _systemDbContext;

        public SaleItemsHandler(ISaleItemsQuery saleItemsQuery, SystemDbContext systemDbContext)
        {
            _saleItemsQuery = saleItemsQuery;
            _systemDbContext = systemDbContext;
        }

        public async Task<CreateSaleItemsResult> Handle(CreateSaleItemsCommand request, CancellationToken cancellationToken)
        {
            var saleItem = new SaleItem
            {
                SaleId = request.SaleId,
                ProductId = request.ProductId,
                Quantity = request.Quantity,
                UnitPrice = request.UnitPrice,
                DateCreated = CommonMethods.GetDateTimeNow(),
                IdUserInserted = 1,
                Active = true
            };
            _systemDbContext.Add(saleItem);
            await _systemDbContext.SaveChangesAsync(cancellationToken);
            return new CreateSaleItemsResult { Id = saleItem.Id };
        }

        public async Task<UpdateSaleItemsResult> Handle(UpdateSaleItemsCommand request, CancellationToken cancellationToken)
        {
            var query = _saleItemsQuery.GetAllSaleItems();
            var saleItemFind = await query.Where(s => s.Id == request.Id).FirstOrDefaultAsync();
            if (saleItemFind == null)
                throw new Exception("Item de venda não encontrado.");

            saleItemFind.SaleId = request.SaleId;
            saleItemFind.ProductId = request.ProductId;
            saleItemFind.Quantity = request.Quantity;
            saleItemFind.UnitPrice = request.UnitPrice;
            saleItemFind.DateUpdated = CommonMethods.GetDateTimeNow();
            saleItemFind.IdUserUpdated = 1;
            await _systemDbContext.SaveChangesAsync(cancellationToken);
            return new UpdateSaleItemsResult();
        }

        public async Task<DeleteSaleItemsResult> Handle(DeleteSaleItemsCommand request, CancellationToken cancellationToken)
        {
            var query = _saleItemsQuery.GetAllSaleItems();
            var saleItemFind = await query.Where(s => s.Id == request.Id).FirstOrDefaultAsync();
            if (saleItemFind == null)
                throw new Exception("Item de venda não encontrado.");
            saleItemFind.Active = false;
            saleItemFind.DateUpdated = CommonMethods.GetDateTimeNow();
            saleItemFind.IdUserUpdated = 1;
            await _systemDbContext.SaveChangesAsync(cancellationToken);
            return new DeleteSaleItemsResult();
        }
    }
}
