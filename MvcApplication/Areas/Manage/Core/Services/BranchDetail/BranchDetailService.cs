using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MvcApplication.Data;
using MvcApplication.Areas.Manage.Core.Domain;

namespace MvcApplication.Areas.Manage.Core.Services
{
    public class BranchDetailService : IBranchDetailService
    {
        private readonly DataBaseContext _appDbContext;
        private readonly DbSet<BranchDetail> _appRepository;
        public BranchDetailService(DataBaseContext appDbContext)
        {
            _appDbContext = appDbContext;
            _appRepository = _appDbContext.Set<BranchDetail>();
        }
        public void AddBranchDetail(BranchDetail branchDetail)
        {
           _appRepository.Add(branchDetail);
            _appDbContext.SaveChanges();
        }



        public IEnumerable<BranchDetail> GetAllBranchDetailsByBranchId(int branchId, string name, string code, int pageIndex, int pageSize)
        {
            SqlParameter pBranchId = new SqlParameter("@BranchId", branchId);
            SqlParameter pName = new SqlParameter("@Name", name);
            SqlParameter pCode = new SqlParameter("@Code", code);
            SqlParameter pPageIndex = new SqlParameter("@PageIndex", pageIndex);
            SqlParameter pPageSize = new SqlParameter("@PageSize", pageSize);
            var branchDetails = _appDbContext.BranchDetail.FromSqlRaw("Execute GetAllBranchDetailsByBranchId @BranchId,@Name,@Code,@PageIndex,@PageSize", pBranchId, pName, pCode, pPageIndex, pPageSize);

            return branchDetails.ToList();
        }

        public IEnumerable<BranchDetail> GetAllBranchDetailsByBranchId(int branchId)
        {
           return _appRepository.Where(x=>x.BranchId==branchId && !x.IsDeleted).ToList();
        }

        public BranchDetail GetBranchDetailById(int branchDetailId)
        {
          return _appRepository.FirstOrDefault(x=>x.Id == branchDetailId);
        }

        public void UpdateBranchDetail(BranchDetail branchDetail)
        {
            _appRepository.Update(branchDetail);
            _appDbContext.SaveChanges();
        }
    }
}
