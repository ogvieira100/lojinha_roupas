using MediatR;

namespace System.Domain.Application.Products.UpdateProducts
{
    public class UpdateProductsCommand : IRequest<UpdateProductsResult>
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Barcode { get; set; }
        public string Size { get; set; }
        public string Color { get; set; }
        public string Category { get; set; }
        public decimal SalePrice { get; set; }
        public decimal CostPrice { get; set; }
        public long SupplierId { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
