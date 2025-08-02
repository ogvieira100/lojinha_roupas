using System.Domain.Models.Inventory;
using System.Linq;
using System.Threading.Tasks;

namespace System.Domain.Application.Inventory
{
    public interface IInventoryQuery
    {
        Task<Inventory?> GetInventoryByIdAsync(long id);
        IQueryable<Inventory> GetAllInventory();
    }

    public class InventoryQuery : IInventoryQuery
    {
        private readonly SystemDbContext _systemDbContext;
        private readonly DbSet<Inventory> _dbSet;

        public InventoryQuery(SystemDbContext systemDbContext)
        {
            _systemDbContext = systemDbContext;
            _dbSet = _systemDbContext.Set<Inventory>();
        }

        public IQueryable<Inventory> GetAllInventory() => _dbSet.AsQueryable();

        public async Task<Inventory?> GetInventoryByIdAsync(long id)
            => await _dbSet.AsNoTracking().FirstOrDefaultAsync(i => i.Id == id);
    }
}
