using MediatR;

namespace System.Domain.Application.Inventory.DeleteInventory
{
    public class DeleteInventoryCommand : IRequest<DeleteInventoryResult>
    {
        public long Id { get; set; }
    }
}
