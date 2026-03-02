using MvcApplication.Areas.Manage.Core.Domain;

namespace MvcApplication.Areas.Manage.Core.Services
{
    public interface IBranchDetailService
    {
        IEnumerable<BranchDetail> GetAllBranchDetailsByBranchId(int branchId, string name, string code, int pageIndex, int pageSize);
        IEnumerable<BranchDetail> GetAllBranchDetailsByBranchId(int branchId);
        BranchDetail GetBranchDetailById(int branchDetailId);
        void AddBranchDetail(BranchDetail branchDetail);
        void UpdateBranchDetail(BranchDetail branchDetail);
       
    }
}
