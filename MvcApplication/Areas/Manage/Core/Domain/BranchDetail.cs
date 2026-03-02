using Nop.Core;

namespace MvcApplication.Areas.Manage.Core.Domain
{
    public class BranchDetail:BaseEntity
    {
      
        public int BranchId { get; set; }
        public string? ProductName { get; set; }
        public string? ProductCode { get; set; }
        public bool IsDeleted { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal SellingPrice { get; set; }
        public int AvailableQty { get; set; }
        public int SoldQty { get; set; }
        public virtual int tempTotalCount { get; set; }
        public virtual Branch Branch { get; set; }

    }
}
