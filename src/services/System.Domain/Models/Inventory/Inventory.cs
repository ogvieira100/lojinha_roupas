using System;
using System.Domain.Models;

namespace System.Domain.Models.Inventory
{
    public enum InventoryMovementType
    {
        IN,
        OUT
    }

    public class Inventory : BaseEntity
    {
        public long ProductId { get; set; }
        public InventoryMovementType MovementType { get; set; }
        public int Quantity { get; set; }
        public DateTime MovementDate { get; set; } = DateTime.Now;
        public string Note { get; set; } = string.Empty;
        public virtual Products.Product Product { get; set; }
    }
}
