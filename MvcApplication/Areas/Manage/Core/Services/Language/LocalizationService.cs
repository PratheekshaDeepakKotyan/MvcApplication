
using Azure;
using Microsoft.Extensions.Localization;
using System.Globalization;
using System.Reflection;

namespace MvcApplication.Areas.Manage.Core.Services.Language
{
  
    public class SharedResource { }
    public class LocalizationService
    {
        private readonly IStringLocalizer _localizer;
        public LocalizationService(IStringLocalizerFactory factory)
        {
            var type = typeof(SharedResource);
            var assemblyName = new AssemblyName(type.GetTypeInfo().Assembly.FullName);
            _localizer = factory.Create("SharedResource", assemblyName.Name); // §REVIEW_DJE: "SharedResource" or "ShareResource"
        }
        public LocalizedString Getkey(string key)
        {
          var a= _localizer[key];
            return a;
        }
        public void GetResources(string lang)
        {
            var cultureInfo = new CultureInfo(lang);
            Thread.CurrentThread.CurrentUICulture = cultureInfo;
            Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture(cultureInfo.Name);
            //Response.Cookies.Append("culture", lang, new CookieOptions()
            //{
            //    Expires = DateTimeOffset.UtcNow.AddYears(1)
            //});
        }
    }
}
