using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Domain.Application.Sales;
using System.Domain.Application.Sales.CreateSales;
using System.Domain.Application.Sales.UpdateSales;
using System.Domain.Application.Sales.DeleteSales;
using System.Domain.Models.Sales;

namespace System.Api.Controllers
{
    [Authorize]
    public class SalesController : BaseController
    {
        private readonly IMediator _mediator;
        private readonly ISalesQuery _salesQuery;

        public SalesController(IMediator mediator, ISalesQuery salesQuery)
        {
            _mediator = mediator;
            _salesQuery = salesQuery;
        }

        [HttpGet("listar-vendas")]
        [AllowAnonymous]
        public IActionResult GetAll()
        {
            var sales = _salesQuery.GetAllSales().Where(s => s.Active).ToList();
            return Ok(sales);
        }

        [HttpGet("venda/{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(long id)
        {
            var sale = await _salesQuery.GetSaleByIdAsync(id);
            if (sale == null || !sale.Active)
                return NotFound();
            return Ok(sale);
        }

        [HttpPost("nova-venda")]
        public async Task<IActionResult> Create([FromBody] CreateSalesCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpPut("atualizar-venda")]
        public async Task<IActionResult> Update([FromBody] UpdateSalesCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpDelete("deletar-venda")]
        public async Task<IActionResult> Delete([FromBody] DeleteSalesCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
    }
}
