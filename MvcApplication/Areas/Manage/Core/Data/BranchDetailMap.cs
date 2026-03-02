using Microsoft.EntityFrameworkCore;
using MvcApplication.Areas.Manage.Core.Domain;
using System.Data.Entity.ModelConfiguration;

namespace MvcApplication.Areas.Manage.Core.Map
{
    public class BranchDetailMap:EntityTypeConfiguration<BranchDetail>
    {
        public BranchDetailMap(ModelBuilder modelBuilder) {
         var  builder= modelBuilder.Entity<BranchDetail>();
            builder.ToTable("BranchDetail");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.BranchId).IsRequired().HasColumnType("int");
            builder.Property(x => x.ProductCode).IsRequired().HasMaxLength(128);
            builder.Property(x => x.ProductName).IsRequired().HasMaxLength(128);
            builder.Property(x=>x.AvailableQty).HasColumnType("int");
            builder.Property(x=>x.SoldQty).HasColumnType("int");
            builder.Property(x => x.SellingPrice).IsRequired().HasPrecision(18, 4);
            builder.Property(x => x.PurchasePrice).IsRequired().HasPrecision(18, 4);
            builder.HasOne(x => x.Branch).WithMany().HasForeignKey(x => x.BranchId);
        }
    }
}
