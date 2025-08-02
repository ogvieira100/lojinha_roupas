using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Domain.Application.Suppliers;
using System.Domain.Application.Suppliers.CreateSuppliers;
using System.Domain.Application.Suppliers.UpdateSuppliers;
using System.Domain.Application.Suppliers.DeleteSuppliers;
using System.Domain.Models.Suppliers;

namespace System.Api.Controllers
{
    [Authorize]
    public class SuppliersController : BaseController
    {
        private readonly IMediator _mediator;
        private readonly ISuppliersQuery _suppliersQuery;

        public SuppliersController(IMediator mediator, ISuppliersQuery suppliersQuery)
        {
            _mediator = mediator;
            _suppliersQuery = suppliersQuery;
        }

        [HttpGet("listar-fornecedores")]
        [AllowAnonymous]
        public IActionResult GetAll()
        {
            var suppliers = _suppliersQuery.GetAllSuppliers().Where(s => s.Active).ToList();
            return Ok(suppliers);
        }

        [HttpGet("fornecedor/{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(long id)
        {
            var supplier = await _suppliersQuery.GetSupplierByIdAsync(id);
            if (supplier == null || !supplier.Active)
                return NotFound();
            return Ok(supplier);
        }

        [HttpPost("novo-fornecedor")]
        public async Task<IActionResult> Create([FromBody] CreateSuppliersCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpPut("atualizar-fornecedor")]
        public async Task<IActionResult> Update([FromBody] UpdateSuppliersCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpDelete("deletar-fornecedor")]
        public async Task<IActionResult> Delete([FromBody] DeleteSuppliersCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
    }
}
