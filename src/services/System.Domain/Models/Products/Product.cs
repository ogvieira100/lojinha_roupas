using System.Domain.Models;

namespace System.Domain.Models.Products
{
    public class Product : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Barcode { get; set; } = string.Empty;
        public string Size { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal SalePrice { get; set; }
        public decimal CostPrice { get; set; }
        public long SupplierId { get; set; }
        public bool IsActive { get; set; } = true;
        public virtual Suppliers.Supplier Supplier { get; set; }
    }
}
