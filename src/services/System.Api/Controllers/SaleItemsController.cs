using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Domain.Application.SaleItems;
using System.Domain.Application.SaleItems.CreateSaleItems;
using System.Domain.Application.SaleItems.UpdateSaleItems;
using System.Domain.Application.SaleItems.DeleteSaleItems;
using System.Domain.Models.SaleItems;

namespace System.Api.Controllers
{
    [Authorize]
    public class SaleItemsController : BaseController
    {
        private readonly IMediator _mediator;
        private readonly ISaleItemsQuery _saleItemsQuery;

        public SaleItemsController(IMediator mediator, ISaleItemsQuery saleItemsQuery)
        {
            _mediator = mediator;
            _saleItemsQuery = saleItemsQuery;
        }

        [HttpGet("listar-saleitems")]
        [AllowAnonymous]
        public IActionResult GetAll()
        {
            var saleItems = _saleItemsQuery.GetAllSaleItems().Where(s => s.Active).ToList();
            return Ok(saleItems);
        }

        [HttpGet("saleitem/{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(long id)
        {
            var saleItem = await _saleItemsQuery.GetSaleItemByIdAsync(id);
            if (saleItem == null || !saleItem.Active)
                return NotFound();
            return Ok(saleItem);
        }

        [HttpPost("novo-saleitem")]
        public async Task<IActionResult> Create([FromBody] CreateSaleItemsCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpPut("atualizar-saleitem")]
        public async Task<IActionResult> Update([FromBody] UpdateSaleItemsCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpDelete("deletar-saleitem")]
        public async Task<IActionResult> Delete([FromBody] DeleteSaleItemsCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
    }
}
