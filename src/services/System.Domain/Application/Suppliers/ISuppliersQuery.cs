using System.Domain.Models.Suppliers;
using System.Linq;
using System.Threading.Tasks;

namespace System.Domain.Application.Suppliers
{
    public interface ISuppliersQuery
    {
        Task<Supplier?> GetSupplierByIdAsync(long id);
        IQueryable<Supplier> GetAllSuppliers();
    }

    public class SuppliersQuery : ISuppliersQuery
    {
        private readonly SystemDbContext _systemDbContext;
        private readonly DbSet<Supplier> _dbSet;

        public SuppliersQuery(SystemDbContext systemDbContext)
        {
            _systemDbContext = systemDbContext;
            _dbSet = _systemDbContext.Set<Supplier>();
        }

        public IQueryable<Supplier> GetAllSuppliers() => _dbSet.AsQueryable();

        public async Task<Supplier?> GetSupplierByIdAsync(long id)
            => await _dbSet.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
    }
}
