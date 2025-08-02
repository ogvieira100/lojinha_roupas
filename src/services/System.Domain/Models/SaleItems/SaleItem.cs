using System.Domain.Models;

namespace System.Domain.Models.SaleItems
{
    public class SaleItem : BaseEntity
    {
        public long SaleId { get; set; }
        public long ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public virtual Sales.Sale Sale { get; set; }
        public virtual Products.Product Product { get; set; }
    }
}
