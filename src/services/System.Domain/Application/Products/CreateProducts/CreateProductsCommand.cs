using MediatR;

namespace System.Domain.Application.Products.CreateProducts
{
    public class CreateProductsCommand : IRequest<CreateProductsResult>
    {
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
