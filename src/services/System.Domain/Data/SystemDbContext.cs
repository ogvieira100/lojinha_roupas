using MediatR;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Domain.Mapping;
using System.Domain.Models;
using System.Data;
using System.IO;
using Util.Data;

namespace System.Domain.Data
{
    public class SystemDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, long>, IDbContext
    {
        public IDbConnection Connection
        => this.Database.GetDbConnection();

      
        public SystemDbContext(DbContextOptions<SystemDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfiguration(new ApplicationUserMapping());
            builder.ApplyConfiguration(new FunctionalityMapping());
            builder.ApplyConfiguration(new FunctionalityxProfilesMapping());
            builder.ApplyConfiguration(new ProfileMapping());
            builder.ApplyConfiguration(new ProfilexUsersMapping());
            builder.ApplyConfiguration(new CustomerMapping());

            
        }


    }
}
