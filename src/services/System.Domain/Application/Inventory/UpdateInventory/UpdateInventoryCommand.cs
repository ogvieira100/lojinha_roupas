using MediatR;
using System;
using System.Domain.Models.Inventory;

namespace System.Domain.Application.Inventory.UpdateInventory
{
    public class UpdateInventoryCommand : IRequest<UpdateInventoryResult>
    {
        public long Id { get; set; }
        public long ProductId { get; set; }
        public InventoryMovementType MovementType { get; set; }
        public int Quantity { get; set; }
        public DateTime MovementDate { get; set; } = DateTime.Now;
        public string Note { get; set; }
    }
}
