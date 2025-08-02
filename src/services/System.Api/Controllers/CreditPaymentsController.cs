using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Domain.Application.CreditPayments;
using System.Domain.Application.CreditPayments.CreateCreditPayments;
using System.Domain.Application.CreditPayments.UpdateCreditPayments;
using System.Domain.Application.CreditPayments.DeleteCreditPayments;
using System.Domain.Application.CreditPayments.Query;

namespace System.Api.Controllers
{
    [Authorize]
    public class CreditPaymentsController : BaseController
    {
        private readonly IMediator _mediator;
        private readonly ICreditPaymentsQuery _creditPaymentsQuery;

        public CreditPaymentsController(IMediator mediator, ICreditPaymentsQuery creditPaymentsQuery)
        {
            _mediator = mediator;
            _creditPaymentsQuery = creditPaymentsQuery;
        }

        [HttpGet("listar-creditpayments")]
        [AllowAnonymous]
        public IActionResult GetAll()
        {
            var creditPayments = _creditPaymentsQuery.GetAllCreditPayments().Where(c => c.Active).ToList();
            return Ok(creditPayments);
        }

        [HttpGet("creditpayment/{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(long id)
        {
            var creditPayment = await _creditPaymentsQuery.GetCreditPaymentByIdAsync(id);
            if (creditPayment == null || !creditPayment.Active)
                return NotFound();
            return Ok(creditPayment);
        }

        [HttpPost("novo-creditpayment")]
        public async Task<IActionResult> Create([FromBody] CreateCreditPaymentsCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpPut("atualizar-creditpayment")]
        public async Task<IActionResult> Update([FromBody] UpdateCreditPaymentsCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpDelete("deletar-creditpayment")]
        public async Task<IActionResult> Delete([FromBody] DeleteCreditPaymentsCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
    }
}
