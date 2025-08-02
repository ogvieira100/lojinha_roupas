using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Domain.Application.Products;
using System.Domain.Application.Products.CreateProducts;
using System.Domain.Application.Products.UpdateProducts;
using System.Domain.Application.Products.DeleteProducts;
using System.Domain.Models.Products;
using Util.Web;

namespace System.Api.Controllers
{
    [Authorize]
    public class ProductsController : BaseController
    {
        private readonly IMediator _mediator;
        private readonly IProductsQuery _productsQuery;

        public ProductsController(IMediator mediator, IProductsQuery productsQuery)
        {
            _mediator = mediator;
            _productsQuery = productsQuery;
        }

        [HttpGet("listar-produtos")]
        [AllowAnonymous]
        public IActionResult GetAll()
        {
            var products = _productsQuery.GetAllProducts().Where(p => p.Active).ToList();
            return Ok(products);
        }

        [HttpGet("produto/{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(long id)
        {
            var product = await _productsQuery.GetProductByIdAsync(id);
            if (product == null || !product.Active)
                return NotFound();
            return Ok(product);
        }

        [HttpPost("novo-produto")]
        public async Task<IActionResult> Create([FromBody] CreateProductsCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpPut("atualizar-produto")]
        public async Task<IActionResult> Update([FromBody] UpdateProductsCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpDelete("deletar-produto")]
        public async Task<IActionResult> Delete([FromBody] DeleteProductsCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
    }
}
