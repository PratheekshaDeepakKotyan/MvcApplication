using Microsoft.EntityFrameworkCore;
using MvcApplication.Areas.Manage.Core.Domain;
using Microsoft.Data.SqlClient;
using iTextSharp.text;
using MvcApplication.Data;
using Microsoft.Web.Mvc.Controls;

namespace MvcApplication.Areas.Manage.Core.Services
{
    public class BranchService : IBranchService
    {
        private readonly DataBaseContext _appDbContext;
        private readonly DbSet<Branch> _branchRepository;
        public BranchService(DataBaseContext appDbContext)
        {
            this._appDbContext = appDbContext;
            this._branchRepository= _appDbContext.Set<Branch>();
           
        }
        public void AddBranch(Branch branch)
        {
            _branchRepository.Add(branch);
            _appDbContext.SaveChanges();
        }

        public IEnumerable<Branch> GetAllBranches(string name, string code,int pageIndex,int pageSize)
        {
          SqlParameter pName=  new SqlParameter("@Name", name);
          SqlParameter pCode=  new SqlParameter("@Code", code);
           SqlParameter pPageIndex= new SqlParameter("@PageIndex", pageIndex);
           SqlParameter pPageSize= new SqlParameter("@PageSize", pageSize);
           var branches= _branchRepository.FromSqlRaw(" Execute GetAllBranches @Name, @Code,@PageIndex,@PageSize", pName, pCode,pPageIndex,pPageSize);
            return branches.ToList();
        }

        public IEnumerable<Branch> GetAllBranches()
        {
            var branches = _branchRepository.Where(x => !x.IsDeleted);
            return branches.ToList();

        }

        public Branch GetBranchById(int branchId)
        {
          return _branchRepository.FirstOrDefault(x=>x.Id==branchId);
        }

        public void UpdateBranch(Branch branch)
        {
            _branchRepository.Update(branch);
            _appDbContext.SaveChanges();
        }
     
      
    }
}
