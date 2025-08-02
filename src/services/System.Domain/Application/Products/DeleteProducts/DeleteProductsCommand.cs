using MediatR;

namespace System.Domain.Application.Products.DeleteProducts
{
    public class DeleteProductsCommand : IRequest<DeleteProductsResult>
    {
        public long Id { get; set; }
    }
}
