using System.Domain.Models.Sales;
using System.Linq;
using System.Threading.Tasks;

namespace System.Domain.Application.Sales
{
    public interface ISalesQuery
    {
        Task<Sale?> GetSaleByIdAsync(long id);
        IQueryable<Sale> GetAllSales();
    }

    public class SalesQuery : ISalesQuery
    {
        private readonly SystemDbContext _systemDbContext;
        private readonly DbSet<Sale> _dbSet;

        public SalesQuery(SystemDbContext systemDbContext)
        {
            _systemDbContext = systemDbContext;
            _dbSet = _systemDbContext.Set<Sale>();
        }

        public IQueryable<Sale> GetAllSales() => _dbSet.AsQueryable();

        public async Task<Sale?> GetSaleByIdAsync(long id)
            => await _dbSet.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
    }
}
