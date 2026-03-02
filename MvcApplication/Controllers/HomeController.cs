using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MvcApplication.Models;
using System.Diagnostics;
using System.Globalization;

namespace MvcApplication.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }
        public IActionResult DashBoard()
        {
            return View();
        }


        public IActionResult Privacy()
        {
            return View();
        }

        #region Localization


        public IActionResult ChangeLanguage(string language)
        {
            string lan = string.Empty;
            if (!string.IsNullOrEmpty(language))
            {
                if (language == "English")
                    lan = "en-US";
                if (language == "Hindi")
                    lan = "hi";
                if (language == "Arabic")
                    lan = "ar-AE";

            }

            var cultureInfo = new CultureInfo(lan);
            Thread.CurrentThread.CurrentUICulture = cultureInfo;
            Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture(cultureInfo.Name); ;

            Response.Cookies.Append("culture", lan, new CookieOptions()
            {
                Expires = DateTimeOffset.UtcNow.AddYears(1)
            });
            return Redirect(Request.Headers["Referer"].ToString());     //RETURNS //https://localhost:44328/
        }
        #endregion

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}