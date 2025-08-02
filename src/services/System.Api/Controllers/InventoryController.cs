using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Domain.Application.Inventory;
using System.Domain.Application.Inventory.CreateInventory;
using System.Domain.Application.Inventory.UpdateInventory;
using System.Domain.Application.Inventory.DeleteInventory;
using System.Domain.Models.Inventory;

namespace System.Api.Controllers
{
    [Authorize]
    public class InventoryController : BaseController
    {
        private readonly IMediator _mediator;
        private readonly IInventoryQuery _inventoryQuery;

        public InventoryController(IMediator mediator, IInventoryQuery inventoryQuery)
        {
            _mediator = mediator;
            _inventoryQuery = inventoryQuery;
        }

        [HttpGet("listar-inventory")]
        [AllowAnonymous]
        public IActionResult GetAll()
        {
            var inventory = _inventoryQuery.GetAllInventory().Where(i => i.Active).ToList();
            return Ok(inventory);
        }

        [HttpGet("inventory/{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(long id)
        {
            var inventory = await _inventoryQuery.GetInventoryByIdAsync(id);
            if (inventory == null || !inventory.Active)
                return NotFound();
            return Ok(inventory);
        }

        [HttpPost("nova-inventory")]
        public async Task<IActionResult> Create([FromBody] CreateInventoryCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpPut("atualizar-inventory")]
        public async Task<IActionResult> Update([FromBody] UpdateInventoryCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpDelete("deletar-inventory")]
        public async Task<IActionResult> Delete([FromBody] DeleteInventoryCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
    }
}
