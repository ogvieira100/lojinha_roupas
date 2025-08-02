### Tenho um base code com classes base essas são minhas classes base 

```csharp

using Util.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Util.Data
{
    public enum TypeDatabase
    {
        SqlServer,
        Postgres,
        Mysql,
    }
    public abstract class BaseMapping<T> : IEntityTypeConfiguration<T> where T : BaseEntity
    {
        public TypeDatabase TypeDatabase { get; protected set; }
        public abstract TypeDatabase GetTypeDatabase();

        protected BaseMapping()
        {
            TypeDatabase = GetTypeDatabase();
        }
        public virtual void ConfigureDatePostgres(EntityTypeBuilder<T> builder)
        {
            builder.Property(u => u.DateCreated)
             .HasColumnName("DateCreated")
             .HasColumnType("timestamp without time zone") /*para o postgres*/
             .IsRequired();
            builder.Property(u => u.DateUpdated)
             .HasColumnName("DateUpdated")
             .HasColumnType("timestamp without time zone") /*para o postgres*/
             .IsRequired(false);
            builder.Property(u => u.DateDeleted)
             .HasColumnName("DateDeleted")
             .HasColumnType("timestamp without time zone") /*para o postgres*/
             .IsRequired(false);
        }

        public virtual void ConfigureDateSql(EntityTypeBuilder<T> builder)
        {
            builder.Property(u => u.DateCreated)
             .HasColumnName("DateCreated")
            .HasColumnType("datetime2")
             .IsRequired();
            builder.Property(u => u.DateUpdated)
             .HasColumnName("DateUpdated")
            .HasColumnType("datetime2")
             .IsRequired(false);
            builder.Property(u => u.DateDeleted)
             .HasColumnName("DateDeleted")
             .HasColumnType("datetime2")
             .IsRequired(false);
        }

        public virtual void ConfigureDateMySql(EntityTypeBuilder<T> builder)
        {
            builder.Property(u => u.DateCreated)
             .HasColumnName("DateCreated")
            .HasColumnType("datetime")
             .IsRequired();
            builder.Property(u => u.DateUpdated)
             .HasColumnName("DateUpdated")
            .HasColumnType("datetime")
             .IsRequired(false);
            builder.Property(u => u.DateDeleted)
             .HasColumnName("DateDeleted")
             .HasColumnType("datetime")
             .IsRequired(false);
        }
        public virtual void Configure(EntityTypeBuilder<T> builder)
        {

            builder.HasKey(u => u.Id);
            builder.Property(u => u.Id)
                   .ValueGeneratedOnAdd();

            switch (TypeDatabase)
            {
                case TypeDatabase.SqlServer:
                    ConfigureDateSql(builder);
                    break;
                case TypeDatabase.Postgres:
                    ConfigureDatePostgres(builder);
                    break;
                case TypeDatabase.Mysql:
                    ConfigureDateMySql(builder);
                    break;
                default:
                    ConfigureDateSql(builder);
                    break;
            }



            builder.Property(u => u.IdUserInserted)
                   .HasColumnName("IdUserInserted")
                   .IsRequired();

            builder.Property(u => u.Active)
                   .HasColumnName("Active")
                   .IsRequired();


            builder.Property(u => u.IdUserUpdated)
                    .HasColumnName("IdUserUpdated")
                    .IsRequired(false);

            builder.Property(u => u.IdUserDeleted)
                  .HasColumnName("IdUserDeleted")
                  .IsRequired(false);



        }
    }
}

using Util.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Util.Data
{
    public class BaseRepository<TEntity>
                          : IBaseRepository<TEntity> where TEntity : BaseEntity
    {

        public IUnitOfWork UnitOfWork { get; }

        public IRepositoryConsult<TEntity> RepositoryConsult { get; }

        readonly DbSet<TEntity> DbSet;

        readonly IDbContext _applicationContext;
        public BaseRepository(IUnitOfWork unitOfWork,
                              IRepositoryConsult<TEntity> repositoryConsult,
                              IDbContext applicationContext)
        {

            _applicationContext = applicationContext;
            UnitOfWork = unitOfWork;
            RepositoryConsult = repositoryConsult;
            DbSet = _applicationContext.Set<TEntity>();

        }
        public void Add(TEntity entity) => DbSet.Add(entity);

        public void Dispose() => GC.SuppressFinalize(this);

        public void Remove(TEntity entity) => DbSet.Remove(entity);

        public void Update(TEntity entity) => DbSet.Update(entity);

        public async Task AddAsync(TEntity entidade, CancellationToken cancellationToken = default) => await DbSet.AddAsync(entidade, cancellationToken);

        public async Task AddAsync<T>(T entidade, CancellationToken cancellationToken = default) where T : BaseEntity => await _applicationContext.Set<T>().AddAsync(entidade, cancellationToken);

        public void Remove<T>(T customer) where T : BaseEntity
             => _applicationContext.Set<T>().Remove(customer);

        public void RemoveRange(IEnumerable<TEntity> customer) => DbSet.RemoveRange(customer);
    }
}

using Util.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Util.Data
{
    public static class PagedDataResponseExtension
    {
        public static async Task<PagedDataResponse<TModel>> PaginateAsync<TModel>(
        this IQueryable<TModel> query,
        PagedDataRequest pagedDataRequest,
        CancellationToken cancellationToken = default   
        )
        where TModel : BaseEntity

        {

            var paged = new PagedDataResponse<TModel>();

            pagedDataRequest.Page = pagedDataRequest.Page < 0 ? 1 : pagedDataRequest.Page;

            paged.Page = pagedDataRequest.Page;
            paged.PageSize = pagedDataRequest.Limit;

            var totalItemsCountTask = await query.CountAsync(cancellationToken);

            var startRow = (pagedDataRequest.Page - 1) * pagedDataRequest.Limit;

            if (startRow > 0)
                query = query.Skip(startRow);

            paged.Items = await query
                       .Take(pagedDataRequest.Limit)
                       .ToListAsync(cancellationToken);

            paged.TotalItens = totalItemsCountTask;
            paged.TotalPages = (int)Math.Ceiling(paged.TotalItens / (double)pagedDataRequest.Limit);

            return paged;
        }
    }
}

using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Util.Data
{
    public class PaginatedList<T> : List<T> 
    {
        public int CurrentPage { get; private set; }
        public int TotalPages { get; private set; }
        public int PageSize { get; private set; }
        public int TotalCount { get; private set; }

        public bool HasPrevious => CurrentPage > 1;
        public bool HasNext => CurrentPage < TotalPages;

        public PaginatedList(List<T> items, int count, int pageNumber, int pageSize)
        {
            TotalCount = count;
            PageSize = pageSize;
            CurrentPage = pageNumber;
            TotalPages = (int)Math.Ceiling(count / (double)pageSize);

            AddRange(items);
        }

        public static async Task<PaginatedList<T>> CreateAsync(IQueryable<T> source,
            int pageNumber,
            int pageSize)
        {
            var count = await source.CountAsync();
            var items = await source.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
            return new PaginatedList<T>(items, count, pageNumber, pageSize);
        }
    }
}

using Dapper;
using Util.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Util.Data
{
    public class RepositoryConsult<TEntity> : IRepositoryConsult<TEntity> where TEntity : BaseEntity
    {
        readonly IDbContext _context;
        protected readonly DbSet<TEntity> DbSet;
        public RepositoryConsult(IDbContext Context)
        {
            _context = Context;
            DbSet = _context.Set<TEntity>();
        }

        public void Dispose() => GC.SuppressFinalize(this);
        public async Task<bool> ExistsAsync(Expression<Func<TEntity, bool>> predicate,bool asnoTracking = true, CancellationToken cancellationToken = default) => asnoTracking == true ? await DbSet.AsNoTracking().AnyAsync(predicate, cancellationToken) : await DbSet.AnyAsync(predicate, cancellationToken);
        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken cancellationToken = default, bool asnoTracking = true) => asnoTracking == true ? await DbSet.AsNoTracking().ToListAsync(cancellationToken) :  await DbSet.ToListAsync(cancellationToken);
        public async Task<IEnumerable<TEntity>> SearchAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default, bool asnoTracking = true) => asnoTracking == true ? await DbSet.Where(predicate).AsNoTracking().ToListAsync(cancellationToken) : await DbSet.Where(predicate).ToListAsync(cancellationToken);
        public IQueryable<TEntity> GetQueryable() => DbSet.AsQueryable();
        public async Task<IEnumerable<TEntity>> SearchAsync(string query, CancellationToken cancellationToken = default) => await _context.Connection.QueryAsync<TEntity>(new CommandDefinition(query, cancellationToken: cancellationToken));
        public async Task<TEntity?> GetByIdAsync(long id, CancellationToken cancellationToken = default, bool asnoTracking = true) => asnoTracking ? await DbSet.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id) :  await DbSet.FirstOrDefaultAsync(x => x.Id == id);
        public async Task<IEnumerable<TEntity2>> SearchAsync<TEntity2>(string query, CancellationToken cancellationToken = default ) where TEntity2 : class => await _context.Connection.QueryAsync<TEntity2>(new CommandDefinition(query, cancellationToken: cancellationToken));
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Util.Data
{
    public class UnitOfWork : IUnitOfWork
    {
        readonly IDbContext _dbContext;

        public UnitOfWork(IDbContext dbContext)
        {

            _dbContext = dbContext;

        }
        public async Task<bool> CommitAsync() => await _dbContext.SaveChangesAsync() > 0;

        public void Dispose() => GC.SuppressFinalize(this);
    }
}



```
