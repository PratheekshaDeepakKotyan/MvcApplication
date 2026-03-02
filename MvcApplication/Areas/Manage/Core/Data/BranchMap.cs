using Microsoft.EntityFrameworkCore;
using MvcApplication.Areas.Manage.Core.Domain;
using System.Data.Entity.ModelConfiguration;

namespace MvcApplication.Areas.Manage.Core.Map
{
    public class BranchMap:EntityTypeConfiguration<Branch>
    {
        public BranchMap(ModelBuilder modelbuilder)
        {
           var builder=modelbuilder.Entity<Branch>();
            builder.ToTable("Branch");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Name).IsRequired().HasMaxLength(128);
            builder.Property(x=>x.Code).IsRequired().HasMaxLength(128);
            builder.Property(x => x.IsDeleted).IsRequired().HasColumnType("bit");
        }
    }
}
