using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Domain.Application.Inventory.CreateInventory;
using System.Domain.Application.Inventory.UpdateInventory;
using System.Domain.Application.Inventory.DeleteInventory;
using System.Domain.Models.Inventory;
using System.Domain.Data;
using Util.Utils;

namespace System.Domain.Application.Inventory
{
    public class InventoryHandler :
        IRequestHandler<CreateInventoryCommand, CreateInventoryResult>,
        IRequestHandler<UpdateInventoryCommand, UpdateInventoryResult>,
        IRequestHandler<DeleteInventoryCommand, DeleteInventoryResult>
    {
        private readonly IInventoryQuery _inventoryQuery;
        private readonly SystemDbContext _systemDbContext;

        public InventoryHandler(IInventoryQuery inventoryQuery, SystemDbContext systemDbContext)
        {
            _inventoryQuery = inventoryQuery;
            _systemDbContext = systemDbContext;
        }

        public async Task<CreateInventoryResult> Handle(CreateInventoryCommand request, CancellationToken cancellationToken)
        {
            var inventory = new Inventory
            {
                ProductId = request.ProductId,
                MovementType = request.MovementType,
                Quantity = request.Quantity,
                MovementDate = request.MovementDate,
                Note = request.Note,
                DateCreated = CommonMethods.GetDateTimeNow(),
                IdUserInserted = 1,
                Active = true
            };
            _systemDbContext.Add(inventory);
            await _systemDbContext.SaveChangesAsync(cancellationToken);
            return new CreateInventoryResult { Id = inventory.Id };
        }

        public async Task<UpdateInventoryResult> Handle(UpdateInventoryCommand request, CancellationToken cancellationToken)
        {
            var query = _inventoryQuery.GetAllInventory();
            var inventoryFind = await query.Where(i => i.Id == request.Id).FirstOrDefaultAsync();
            if (inventoryFind == null)
                throw new Exception("Movimentação não encontrada.");

            inventoryFind.ProductId = request.ProductId;
            inventoryFind.MovementType = request.MovementType;
            inventoryFind.Quantity = request.Quantity;
            inventoryFind.MovementDate = request.MovementDate;
            inventoryFind.Note = request.Note;
            inventoryFind.DateUpdated = CommonMethods.GetDateTimeNow();
            inventoryFind.IdUserUpdated = 1;
            await _systemDbContext.SaveChangesAsync(cancellationToken);
            return new UpdateInventoryResult();
        }

        public async Task<DeleteInventoryResult> Handle(DeleteInventoryCommand request, CancellationToken cancellationToken)
        {
            var query = _inventoryQuery.GetAllInventory();
            var inventoryFind = await query.Where(i => i.Id == request.Id).FirstOrDefaultAsync();
            if (inventoryFind == null)
                throw new Exception("Movimentação não encontrada.");
            inventoryFind.Active = false;
            inventoryFind.DateUpdated = CommonMethods.GetDateTimeNow();
            inventoryFind.IdUserUpdated = 1;
            await _systemDbContext.SaveChangesAsync(cancellationToken);
            return new DeleteInventoryResult();
        }
    }
}
