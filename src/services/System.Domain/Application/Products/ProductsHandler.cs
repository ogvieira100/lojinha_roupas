using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Domain.Application.Products.CreateProducts;
using System.Domain.Application.Products.UpdateProducts;
using System.Domain.Application.Products.DeleteProducts;
using System.Domain.Models.Products;
using System.Domain.Data;
using Util.Utils;

namespace System.Domain.Application.Products
{
    public class ProductsHandler :
        IRequestHandler<CreateProductsCommand, CreateProductsResult>,
        IRequestHandler<UpdateProductsCommand, UpdateProductsResult>,
        IRequestHandler<DeleteProductsCommand, DeleteProductsResult>
    {
        private readonly IProductsQuery _productsQuery;
        private readonly SystemDbContext _systemDbContext;

        public ProductsHandler(IProductsQuery productsQuery, SystemDbContext systemDbContext)
        {
            _productsQuery = productsQuery;
            _systemDbContext = systemDbContext;
        }

        public async Task<CreateProductsResult> Handle(CreateProductsCommand request, CancellationToken cancellationToken)
        {
            var query = _productsQuery.GetAllProducts();
            var productFind = await query.Where(p => p.Barcode == request.Barcode).AsNoTracking().FirstOrDefaultAsync();
            if (productFind != null)
                throw new Exception("Produto com o mesmo código de barras já existe.");

            var product = new Product
            {
                Name = request.Name,
                Barcode = request.Barcode,
                Size = request.Size,
                Color = request.Color,
                Category = request.Category,
                SalePrice = request.SalePrice,
                CostPrice = request.CostPrice,
                SupplierId = request.SupplierId,
                IsActive = request.IsActive,
                DateCreated = CommonMethods.GetDateTimeNow(),
                IdUserInserted = 1,
                Active = true
            };
            _systemDbContext.Add(product);
            await _systemDbContext.SaveChangesAsync(cancellationToken);
            return new CreateProductsResult { Id = product.Id };
        }

        public async Task<UpdateProductsResult> Handle(UpdateProductsCommand request, CancellationToken cancellationToken)
        {
            var query = _productsQuery.GetAllProducts();
            var productFind = await query.Where(p => p.Id == request.Id).FirstOrDefaultAsync();
            if (productFind == null)
                throw new Exception("Produto não encontrado.");

            productFind.Name = request.Name;
            productFind.Barcode = request.Barcode;
            productFind.Size = request.Size;
            productFind.Color = request.Color;
            productFind.Category = request.Category;
            productFind.SalePrice = request.SalePrice;
            productFind.CostPrice = request.CostPrice;
            productFind.SupplierId = request.SupplierId;
            productFind.IsActive = request.IsActive;
            productFind.DateUpdated = CommonMethods.GetDateTimeNow();
            productFind.IdUserUpdated = 1;
            await _systemDbContext.SaveChangesAsync(cancellationToken);
            return new UpdateProductsResult();
        }

        public async Task<DeleteProductsResult> Handle(DeleteProductsCommand request, CancellationToken cancellationToken)
        {
            var query = _productsQuery.GetAllProducts();
            var productFind = await query.Where(p => p.Id == request.Id).FirstOrDefaultAsync();
            if (productFind == null)
                throw new Exception("Produto não encontrado.");
            productFind.Active = false;
            productFind.DateUpdated = CommonMethods.GetDateTimeNow();
            productFind.IdUserUpdated = 1;
            await _systemDbContext.SaveChangesAsync(cancellationToken);
            return new DeleteProductsResult();
        }
    }
}
