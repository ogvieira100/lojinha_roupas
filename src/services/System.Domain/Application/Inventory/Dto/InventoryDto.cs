using System;

namespace System.Domain.Application.Inventory.Dto
{
    public class InventoryDto
    {
        public long Id { get; set; }
        public long ProductId { get; set; }
        public string MovementType { get; set; }
        public int Quantity { get; set; }
        public DateTime MovementDate { get; set; }
        public string Note { get; set; }
    }
}
