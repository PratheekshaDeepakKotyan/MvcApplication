using Microsoft.EntityFrameworkCore;
using MvcApplication.Areas.Manage.Core.Domain;
using MvcApplication.Areas.Manage.Core.Map;

namespace MvcApplication.Data
{
    public class DataBaseContext:DbContext
    {
        public DataBaseContext(DbContextOptions<DataBaseContext> options) : base(options) 
        {
                
        }
        public DbSet<Branch> Branch { get; set; }
        public DbSet<BranchDetail> BranchDetail { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfigurationsFromAssembly(typeof(BranchMap).Assembly);
            builder.ApplyConfigurationsFromAssembly(typeof(BranchDetailMap).Assembly);
        }
    }
}
