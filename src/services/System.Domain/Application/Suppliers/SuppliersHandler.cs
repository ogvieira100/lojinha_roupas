using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Domain.Application.Suppliers.CreateSuppliers;
using System.Domain.Application.Suppliers.UpdateSuppliers;
using System.Domain.Application.Suppliers.DeleteSuppliers;
using System.Domain.Models.Suppliers;
using System.Domain.Data;
using Util.Utils;

namespace System.Domain.Application.Suppliers
{
    public class SuppliersHandler :
        IRequestHandler<CreateSuppliersCommand, CreateSuppliersResult>,
        IRequestHandler<UpdateSuppliersCommand, UpdateSuppliersResult>,
        IRequestHandler<DeleteSuppliersCommand, DeleteSuppliersResult>
    {
        private readonly ISuppliersQuery _suppliersQuery;
        private readonly SystemDbContext _systemDbContext;

        public SuppliersHandler(ISuppliersQuery suppliersQuery, SystemDbContext systemDbContext)
        {
            _suppliersQuery = suppliersQuery;
            _systemDbContext = systemDbContext;
        }

        public async Task<CreateSuppliersResult> Handle(CreateSuppliersCommand request, CancellationToken cancellationToken)
        {
            var query = _suppliersQuery.GetAllSuppliers();
            var supplierFind = await query.Where(s => s.Document == request.Document).AsNoTracking().FirstOrDefaultAsync();
            if (supplierFind != null)
                throw new Exception("Fornecedor com o mesmo documento já existe.");

            var supplier = new Supplier
            {
                Name = request.Name,
                Document = request.Document,
                Phone = request.Phone,
                Email = request.Email,
                Address = request.Address,
                DateCreated = CommonMethods.GetDateTimeNow(),
                IdUserInserted = 1,
                Active = true
            };
            _systemDbContext.Add(supplier);
            await _systemDbContext.SaveChangesAsync(cancellationToken);
            return new CreateSuppliersResult { Id = supplier.Id };
        }

        public async Task<UpdateSuppliersResult> Handle(UpdateSuppliersCommand request, CancellationToken cancellationToken)
        {
            var query = _suppliersQuery.GetAllSuppliers();
            var supplierFind = await query.Where(s => s.Id == request.Id).FirstOrDefaultAsync();
            if (supplierFind == null)
                throw new Exception("Fornecedor não encontrado.");

            supplierFind.Name = request.Name;
            supplierFind.Document = request.Document;
            supplierFind.Phone = request.Phone;
            supplierFind.Email = request.Email;
            supplierFind.Address = request.Address;
            supplierFind.DateUpdated = CommonMethods.GetDateTimeNow();
            supplierFind.IdUserUpdated = 1;
            await _systemDbContext.SaveChangesAsync(cancellationToken);
            return new UpdateSuppliersResult();
        }

        public async Task<DeleteSuppliersResult> Handle(DeleteSuppliersCommand request, CancellationToken cancellationToken)
        {
            var query = _suppliersQuery.GetAllSuppliers();
            var supplierFind = await query.Where(s => s.Id == request.Id).FirstOrDefaultAsync();
            if (supplierFind == null)
                throw new Exception("Fornecedor não encontrado.");
            supplierFind.Active = false;
            supplierFind.DateUpdated = CommonMethods.GetDateTimeNow();
            supplierFind.IdUserUpdated = 1;
            await _systemDbContext.SaveChangesAsync(cancellationToken);
            return new DeleteSuppliersResult();
        }
    }
}
