using MvcApplication.Areas.Manage.Core.Domain;

namespace MvcApplication.Areas.Manage.Core.Services
{
    public interface IBranchService
    {
        Branch GetBranchById(int branchId);
        void AddBranch(Branch branch);
        void UpdateBranch(Branch branch);
        IEnumerable<Branch> GetAllBranches(string name, string code, int pageIndex, int pageSize);
        IEnumerable<Branch> GetAllBranches();

    }
}
