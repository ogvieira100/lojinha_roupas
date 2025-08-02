using System.Collections.Generic;
using System.Threading.Tasks;
using System.Domain.Application.CreditPayments.Dto;

namespace System.Domain.Application.CreditPayments.Query
{
    public interface ICreditPaymentsQuery
    {
        IEnumerable<CreditPaymentsDto> GetAllCreditPayments();
        Task<CreditPaymentsDto?> GetCreditPaymentByIdAsync(long id);
    }
}
