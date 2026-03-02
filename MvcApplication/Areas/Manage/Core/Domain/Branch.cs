
using Nop.Core;
using System.ComponentModel.DataAnnotations;

namespace MvcApplication.Areas.Manage.Core.Domain
{
    public class Branch: BaseEntity
    {
     
        public String Name { get; set; }
        public string Code { get; set; }
        public bool IsDeleted { get; set; }
        public virtual int tempTotalCount { get; set; }
    }
}
