

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Build.Evaluation;
using MvcApplication.Areas.Manage.Core.Domain;
using MvcApplication.Areas.Manage.Core.Services;
using MvcApplication.Areas.Manage.Core.Services.Language;
using MvcApplication.Areas.Manage.Model;
using MvcApplication.Areas.Manage.Models;

namespace MvcApplication.Areas.Manage.Controllers
{
    [Area("Manage")]
    public class BranchsController : Controller
    {
        private IBranchService _branchService;
        private readonly LocalizationService localizationService;
        private readonly IHttpContextAccessor httpContextAccessor;
        public BranchsController(IBranchService branchService, LocalizationService _localizationservice, IHttpContextAccessor _httpContextAccessor)
        {
            localizationService = _localizationservice;
            httpContextAccessor = _httpContextAccessor;
            _branchService = branchService;
            var culture = httpContextAccessor.HttpContext.Request.Cookies["culture"];
            if (string.IsNullOrEmpty(culture))
                culture = Thread.CurrentThread.CurrentUICulture.Name;
            localizationService.GetResources(culture.ToString());
        }

        public IActionResult Branch()
        {

            return View();
        }
       

        public IActionResult SaveUpdateBranch(BranchModel model)
        {
            string successMessage = string.Empty;
            try
            {
                Branch branch = new Branch();
                branch.Id = model.Id;
                branch.Name = model.Name;
                branch.Code = model.Code;

                if (model.Id != 0)
                {
                    _branchService.UpdateBranch(branch);
                    successMessage = localizationService.Getkey("SuccefullyUpdated");
                }
                else {
                    _branchService.AddBranch(branch);
                    successMessage= localizationService.Getkey("SuccefullySaved");
                }
            }
            catch (Exception ex)
            {
                return Json(new { Data = "Failed", message = ex.InnerException != null ? ex.InnerException : (ex.InnerException.InnerException != null ? ex.InnerException.InnerException : ex.InnerException.InnerException.InnerException) });
            }
         
            return Json(new { Data = "Success", message = successMessage });
        }
        public ActionResult GetAllBrancNamesAndCodes()
        {

            List<DropDownModel> modelNames = new List<DropDownModel>();
            List<DropDownModel> modelCodes = new List<DropDownModel>();
            try
            {
                var branches = _branchService.GetAllBranches();
                foreach (var item in branches)
                {
                    modelNames.Add(new DropDownModel { Id = item.Id, Name = item.Name });
                    modelCodes.Add(new DropDownModel { Id = item.Id, Name = item.Code });

                }
            }
            catch (Exception ex)
            {
                return Json(new { Data = "Failed", message = ex.InnerException != null ? ex.InnerException : (ex.InnerException.InnerException != null ? ex.InnerException.InnerException : ex.InnerException.InnerException.InnerException) });

            }
            return Json(new { Names = modelNames, Codes = modelCodes, });
        }
        public ActionResult GetAllBranchs(BranchModel model)
        {
            List<BranchModel> modelList = new List<BranchModel>();
            var totalCount = 0;
            try
            {
                if (string.IsNullOrEmpty(model.Name))
                    model.Name = string.Empty;
                if (string.IsNullOrEmpty(model.Code))
                    model.Code = string.Empty;

                var branches = _branchService.GetAllBranches(model.Name,model.Code,model.PageIndex,model.PageSize);
              foreach (var item in branches)
                {
                    modelList.Add(new BranchModel {Id=item.Id, Name = item.Name, Code = item.Code });
                 } 
              
               totalCount = branches.Count() > 0 ? branches.FirstOrDefault().tempTotalCount : 0;

               
            }
            catch (Exception ex)
            {
                return Json(new { Data = "Failed", message = ex.InnerException != null ? ex.InnerException : (ex.InnerException.InnerException != null ? ex.InnerException.InnerException : ex.InnerException.InnerException.InnerException) });

            }
            return Json(new { Data = modelList, totalcount = totalCount });
        }
        public IActionResult DeleteBranch(int id)
        {

            try
            {
               
                var branch = _branchService.GetBranchById(id);
                branch.IsDeleted = true;
                _branchService.UpdateBranch(branch);
                string deleteMessage = localizationService.Getkey("SuccefullyDeleted");
                return Json(new { Data = "Success", message = deleteMessage });
            }
            catch (Exception ex)
            {
                return Json(new { Data = "Failed", message = ex.InnerException != null ? ex.InnerException : (ex.InnerException.InnerException != null ? ex.InnerException.InnerException : ex.InnerException.InnerException.InnerException) });
            }

        }
    }
}
