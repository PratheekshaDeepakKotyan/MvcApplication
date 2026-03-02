
using Nop.Core;
using Nop.Web.Framework.Mvc;
using System.ComponentModel;

namespace MvcApplication.Areas.Manage.Models
{
    public class BranchModel: BaseNopEntityModel
    {
        [DisplayName("Name")]
        public String Name { get; set; }
        [DisplayName("Code")]
        public string Code { get; set; }
        [DisplayName("PageIndex")]
        public int PageIndex { get; set; }
        [DisplayName("PageSize")]
        public int PageSize { get; set; }
    }
}
