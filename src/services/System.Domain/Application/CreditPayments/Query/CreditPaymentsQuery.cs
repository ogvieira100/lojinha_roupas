using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System.Domain.Application.CreditPayments.Dto;
using System.Domain.Data;

namespace System.Domain.Application.CreditPayments.Query
{
    public class CreditPaymentsQuery : ICreditPaymentsQuery
    {
        private readonly SystemDbContext _context;
        public CreditPaymentsQuery(SystemDbContext context)
        {
            _context = context;
        }

        public IEnumerable<CreditPaymentsDto> GetAllCreditPayments()
        {
            return _context.CreditPayments
                .Where(x => x.Active)
                .Select(x => new CreditPaymentsDto
                {
                    Id = x.Id,
                    CustomerCreditId = x.CustomerCreditId,
                    AmountPaid = x.AmountPaid,
                    PaymentDate = x.PaymentDate,
                    Note = x.Note,
                    Active = x.Active
                })
                .ToList();
        }

        public async Task<CreditPaymentsDto?> GetCreditPaymentByIdAsync(long id)
        {
            return await _context.CreditPayments
                .Where(x => x.Id == id && x.Active)
                .Select(x => new CreditPaymentsDto
                {
                    Id = x.Id,
                    CustomerCreditId = x.CustomerCreditId,
                    AmountPaid = x.AmountPaid,
                    PaymentDate = x.PaymentDate,
                    Note = x.Note,
                    Active = x.Active
                })
                .FirstOrDefaultAsync();
        }
    }
}
