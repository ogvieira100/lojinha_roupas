using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Domain.Application.CustomerCredits;
using System.Domain.Application.CustomerCredits.CreateCustomerCredits;
using System.Domain.Application.CustomerCredits.UpdateCustomerCredits;
using System.Domain.Application.CustomerCredits.DeleteCustomerCredits;
using System.Domain.Models.CustomerCredits;

namespace System.Api.Controllers
{
    [Authorize]
    public class CustomerCreditsController : BaseController
    {
        private readonly IMediator _mediator;
        private readonly ICustomerCreditsQuery _customerCreditsQuery;

        public CustomerCreditsController(IMediator mediator, ICustomerCreditsQuery customerCreditsQuery)
        {
            _mediator = mediator;
            _customerCreditsQuery = customerCreditsQuery;
        }

        [HttpGet("listar-customercredits")]
        [AllowAnonymous]
        public IActionResult GetAll()
        {
            var customerCredits = _customerCreditsQuery.GetAllCustomerCredits().Where(c => c.Active).ToList();
            return Ok(customerCredits);
        }

        [HttpGet("customercredit/{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(long id)
        {
            var customerCredit = await _customerCreditsQuery.GetCustomerCreditByIdAsync(id);
            if (customerCredit == null || !customerCredit.Active)
                return NotFound();
            return Ok(customerCredit);
        }

        [HttpPost("novo-customercredit")]
        public async Task<IActionResult> Create([FromBody] CreateCustomerCreditsCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpPut("atualizar-customercredit")]
        public async Task<IActionResult> Update([FromBody] UpdateCustomerCreditsCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpDelete("deletar-customercredit")]
        public async Task<IActionResult> Delete([FromBody] DeleteCustomerCreditsCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
    }
}
