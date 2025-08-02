using System.Domain.Data;
using System.Domain.Models;
using System.Linq;
using System.Threading.Tasks;
using Util.Data;

namespace System.Domain.Application.Customers
{
    public interface IQueryCustomers
    {
        Task<Customer?> GetCustomerByIdAsync(long id);
        IQueryable<Customer> GetAllCustomers();
    }

    public class QueryCustomers : IQueryCustomers
    {
        private readonly SystemDbContext _systemDbContext;
        IBaseRepository<Customer> _repositoryCustomer;

        public QueryCustomers(IBaseRepository<Customer> repositoryCustomer , SystemDbContext systemDbContext)
        {
            _systemDbContext = systemDbContext;
            _repositoryCustomer = repositoryCustomer;
        }

        public IQueryable<Customer> GetAllCustomers() => _repositoryCustomer.RepositoryConsult.GetQueryable();

        public async Task<Customer?> GetCustomerByIdAsync(long id)
            => (await _repositoryCustomer.RepositoryConsult.SearchAsync(x =>  x.Id == id)).FirstOrDefault();
    }
}
