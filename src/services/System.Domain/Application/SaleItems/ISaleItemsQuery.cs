using System.Domain.Models.SaleItems;
using System.Linq;
using System.Threading.Tasks;

namespace System.Domain.Application.SaleItems
{
    public interface ISaleItemsQuery
    {
        Task<SaleItem?> GetSaleItemByIdAsync(long id);
        IQueryable<SaleItem> GetAllSaleItems();
    }

    public class SaleItemsQuery : ISaleItemsQuery
    {
        private readonly SystemDbContext _systemDbContext;
        private readonly DbSet<SaleItem> _dbSet;

        public SaleItemsQuery(SystemDbContext systemDbContext)
        {
            _systemDbContext = systemDbContext;
            _dbSet = _systemDbContext.Set<SaleItem>();
        }

        public IQueryable<SaleItem> GetAllSaleItems() => _dbSet.AsQueryable();

        public async Task<SaleItem?> GetSaleItemByIdAsync(long id)
            => await _dbSet.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
    }
}
