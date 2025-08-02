using MediatR;
using System.Threading;
using System.Threading.Tasks;
using System.Domain.Models.CreditPayments;
using System.Domain.Application.CreditPayments.CreateCreditPayments;
using System.Domain.Application.CreditPayments.UpdateCreditPayments;
using System.Domain.Application.CreditPayments.DeleteCreditPayments;
using System.Domain.Data;

namespace System.Domain.Application.CreditPayments
{
    public class CreditPaymentsHandler :
        IRequestHandler<CreateCreditPaymentsCommand, CreateCreditPaymentsResult>,
        IRequestHandler<UpdateCreditPaymentsCommand, UpdateCreditPaymentsResult>,
        IRequestHandler<DeleteCreditPaymentsCommand, DeleteCreditPaymentsResult>
    {
        private readonly SystemDbContext _context;
        public CreditPaymentsHandler(SystemDbContext context)
        {
            _context = context;
        }

        public async Task<CreateCreditPaymentsResult> Handle(CreateCreditPaymentsCommand request, CancellationToken cancellationToken)
        {
            var entity = new CreditPayment
            {
                CustomerCreditId = request.CustomerCreditId,
                AmountPaid = request.AmountPaid,
                PaymentDate = request.PaymentDate,
                Note = request.Note,
                Active = true
            };
            _context.CreditPayments.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);
            return new CreateCreditPaymentsResult { Id = entity.Id, Success = true, Message = "Credit payment created successfully." };
        }

        public async Task<UpdateCreditPaymentsResult> Handle(UpdateCreditPaymentsCommand request, CancellationToken cancellationToken)
        {
            var entity = await _context.CreditPayments.FindAsync(request.Id);
            if (entity == null || !entity.Active)
                return new UpdateCreditPaymentsResult { Id = request.Id, Success = false, Message = "Credit payment not found." };
            entity.CustomerCreditId = request.CustomerCreditId;
            entity.AmountPaid = request.AmountPaid;
            entity.PaymentDate = request.PaymentDate;
            entity.Note = request.Note;
            await _context.SaveChangesAsync(cancellationToken);
            return new UpdateCreditPaymentsResult { Id = entity.Id, Success = true, Message = "Credit payment updated successfully." };
        }

        public async Task<DeleteCreditPaymentsResult> Handle(DeleteCreditPaymentsCommand request, CancellationToken cancellationToken)
        {
            var entity = await _context.CreditPayments.FindAsync(request.Id);
            if (entity == null || !entity.Active)
                return new DeleteCreditPaymentsResult { Id = request.Id, Success = false, Message = "Credit payment not found." };
            entity.Active = false;
            await _context.SaveChangesAsync(cancellationToken);
            return new DeleteCreditPaymentsResult { Id = entity.Id, Success = true, Message = "Credit payment deleted successfully." };
        }
    }
}
