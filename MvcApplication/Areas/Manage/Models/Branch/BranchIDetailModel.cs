using MvcApplication.Areas.Manage.Core.Domain;
using MvcApplication.Areas.Manage.Model;
using Nop.Core;
using Nop.Web.Framework.Mvc;
using System.ComponentModel;

namespace MvcApplication.Areas.Manage.Models
{
    public class BranchDetailModel:BaseNopEntityModel
    {
     
        public int BranchId { get; set; }
        [DisplayName("ProductName")]
        public string? ProductName { get; set; }
        [DisplayName("ProductCode")]
        public string? ProductCode { get; set; }
        public bool IsDeleted { get; set; }
        [DisplayName("PurchasePrice")]
        public decimal PurchasePrice { get; set; }
        [DisplayName("SellingPrice")]
        public decimal SellingPrice { get; set; }
        [DisplayName("AvailableQuantity")]
        public int AvailableQty { get; set; }
        [DisplayName("SoldQuantity")]
        public int SoldQty { get; set; }
        [DisplayName("PageIndex")]
        public int PageIndex { get; set; }
        [DisplayName("PageSize")]
        public int PageSize { get; set; }
        public virtual Branch Branch { get; set; }
        public IList<DropDownModel> BranchListDropDown { get; set; }
    }
}
