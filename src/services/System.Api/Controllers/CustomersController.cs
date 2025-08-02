using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Domain.Application.Customers;
using System.Domain.Application.Customers.CreateCustomers;
using System.Domain.Application.Customers.UpdateCustomers;
using System.Domain.Application.Customers.DeleteCustomers;
using Util.Web;


namespace System.Api.Controllers
{
    [Authorize]
    public class CustomersController : BaseController
    {
        private readonly IMediator _mediator;
        private readonly IQueryCustomers _queryCustomers;

        public CustomersController(IMediator mediator, IQueryCustomers queryCustomers)
        {
            _mediator = mediator;
            _queryCustomers = queryCustomers;
        }

        [HttpGet("listar-clientes")]
        [AllowAnonymous]
        public IActionResult GetAll()
        {
            var customers = _queryCustomers.GetAllCustomers().Where(c => c.Active).ToList();
            return Ok(customers);
        }

        [HttpGet("cliente/{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(long id)
        {
            var customer = await _queryCustomers.GetCustomerByIdAsync(id);
            if (customer == null || !customer.Active)
                return NotFound();
            return Ok(customer);
        }

        [HttpPost("novo-cliente")]
        public async Task<IActionResult> Create([FromBody] CreateCustomersCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpPut("atualizar-cliente")]
        public async Task<IActionResult> Update([FromBody] UpdateCustomersCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpDelete("deletar-cliente")]
        public async Task<IActionResult> Delete([FromBody] DeleteCustomersCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
    }
}
