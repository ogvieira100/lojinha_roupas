using System.Domain.Models.Products;
using System.Linq;
using System.Threading.Tasks;

namespace System.Domain.Application.Products
{
    public interface IProductsQuery
    {
        Task<Product?> GetProductByIdAsync(long id);
        IQueryable<Product> GetAllProducts();
    }

    public class ProductsQuery : IProductsQuery
    {
        private readonly SystemDbContext _systemDbContext;
        private readonly DbSet<Product> _dbSet;

        public ProductsQuery(SystemDbContext systemDbContext)
        {
            _systemDbContext = systemDbContext;
            _dbSet = _systemDbContext.Set<Product>();
        }

        public IQueryable<Product> GetAllProducts() => _dbSet.AsQueryable();

        public async Task<Product?> GetProductByIdAsync(long id)
            => await _dbSet.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
    }
}
