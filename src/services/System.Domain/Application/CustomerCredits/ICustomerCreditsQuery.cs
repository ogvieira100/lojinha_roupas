using System.Domain.Models.CustomerCredits;
using System.Linq;
using System.Threading.Tasks;

namespace System.Domain.Application.CustomerCredits
{
    public interface ICustomerCreditsQuery
    {
        Task<CustomerCredit?> GetCustomerCreditByIdAsync(long id);
        IQueryable<CustomerCredit> GetAllCustomerCredits();
    }

    public class CustomerCreditsQuery : ICustomerCreditsQuery
    {
        private readonly SystemDbContext _systemDbContext;
        private readonly DbSet<CustomerCredit> _dbSet;

        public CustomerCreditsQuery(SystemDbContext systemDbContext)
        {
            _systemDbContext = systemDbContext;
            _dbSet = _systemDbContext.Set<CustomerCredit>();
        }

        public IQueryable<CustomerCredit> GetAllCustomerCredits() => _dbSet.AsQueryable();

        public async Task<CustomerCredit?> GetCustomerCreditByIdAsync(long id)
            => await _dbSet.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
    }
}
