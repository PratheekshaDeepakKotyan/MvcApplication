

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
    public class BranchDetailsController : Controller
    {
        private IBranchDetailService _branchDetailService;
        private IBranchService _branchService;
        private readonly LocalizationService localizationService;
        private readonly IHttpContextAccessor httpContextAccessor;
        public BranchDetailsController(IBranchDetailService branchDetailService, IBranchService branchService, LocalizationService _localizationservice, IHttpContextAccessor _httpContextAccessor)
        {
            localizationService = _localizationservice;
            httpContextAccessor = _httpContextAccessor;
            _branchDetailService = branchDetailService;
            _branchService = branchService;
            var culture = httpContextAccessor.HttpContext.Request.Cookies["culture"];
            if (string.IsNullOrEmpty(culture))
                culture = Thread.CurrentThread.CurrentUICulture.Name;
            localizationService.GetResources(culture.ToString());
        }

        public IActionResult BranchDetail()
        {
            List<DropDownModel> model = new List<DropDownModel>();
            var branches = _branchService.GetAllBranches();
           
            foreach (var item in branches)
            {
                model.Add(new DropDownModel()
                {
                    Id = item.Id,
                    Name = item.Name,

                });


            }
            BranchDetailModel branchDetailModel= new BranchDetailModel();
            branchDetailModel.BranchListDropDown = model;
            return View(branchDetailModel);
        }
       

        public IActionResult SaveUpdateBranchDetail(BranchDetailModel model)
        {
            string successMessage = string.Empty;
            try
            {
                BranchDetail branchDetail = new BranchDetail();
                branchDetail.Id = model.Id;
                branchDetail.ProductName = model.ProductName;
                branchDetail.ProductCode = model.ProductCode;
                branchDetail.BranchId = model.BranchId;
                branchDetail.AvailableQty = 10;
                branchDetail.PurchasePrice =100;
                branchDetail.SellingPrice = 150;
                branchDetail.SoldQty = 15;

                if (model.Id != 0)
                {
                    _branchDetailService.UpdateBranchDetail(branchDetail);
                    successMessage = localizationService.Getkey("SuccefullyUpdated");
                }
                else {
                    _branchDetailService.AddBranchDetail(branchDetail);
                    successMessage= localizationService.Getkey("SuccefullySaved");
                }
            }
            catch (Exception ex)
            {
                return Json(new { Data = "Failed", message = ex.InnerException != null ? ex.InnerException : (ex.InnerException.InnerException != null ? ex.InnerException.InnerException : ex.InnerException.InnerException.InnerException) });
            }
         
            return Json(new { Data = "Success", message = successMessage });
        }
        public ActionResult GetAllBranchDetailNamesAndCodes(int branchId)
        {

            List<DropDownModel> modelNames = new List<DropDownModel>();
            List<DropDownModel> modelCodes = new List<DropDownModel>();
            try
            {
                var branches = _branchDetailService.GetAllBranchDetailsByBranchId(branchId);
                foreach (var item in branches)
                {
                    modelNames.Add(new DropDownModel { Id = item.Id, Name = item.ProductName });
                    modelCodes.Add(new DropDownModel { Id = item.Id, Name = item.ProductCode });

                }
            }
            catch (Exception ex)
            {
                return Json(new { Data = "Failed", message = ex.InnerException != null ? ex.InnerException : (ex.InnerException.InnerException != null ? ex.InnerException.InnerException : ex.InnerException.InnerException.InnerException) });

            }
            return Json(new { Names = modelNames, Codes = modelCodes, });
        }
        public ActionResult GetAllBranchDetails(BranchDetailModel model)
        {
            List<BranchDetailModel> modelList = new List<BranchDetailModel>();
            var totalCount = 0;
            try
            {
                if (string.IsNullOrEmpty(model.ProductName))
                    model.ProductName = string.Empty;
                if (string.IsNullOrEmpty(model.ProductCode))
                    model.ProductCode = string.Empty;

                var branchDetailes = _branchDetailService.GetAllBranchDetailsByBranchId(model.BranchId, model.ProductName, model.ProductCode, model.PageIndex, model.PageSize);
                foreach (var item in branchDetailes)
                {
                    modelList.Add(new BranchDetailModel { Id = item.Id, BranchId = item.BranchId, ProductName = item.ProductName, ProductCode = item.ProductCode, AvailableQty = item.AvailableQty, SoldQty = item.SoldQty, PurchasePrice = item.PurchasePrice, SellingPrice = item.SellingPrice });
                }

                totalCount = branchDetailes.Count() > 0 ? branchDetailes.FirstOrDefault().tempTotalCount : 0;

               
            }
            catch (Exception ex)
            {
                return Json(new { Data = "Failed", message = ex.InnerException != null ? ex.InnerException : (ex.InnerException.InnerException != null ? ex.InnerException.InnerException : ex.InnerException.InnerException.InnerException) });

            }
            return Json(new { Data = modelList, totalcount = totalCount });
        }
        public IActionResult DeleteBranchDetail(int id)
        {

            try
            {
               
                var branchDetail = _branchDetailService.GetBranchDetailById(id);
                branchDetail.IsDeleted = true;
                _branchDetailService.UpdateBranchDetail(branchDetail);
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
