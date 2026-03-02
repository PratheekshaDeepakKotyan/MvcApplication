using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using MvcApplication.Areas.Identity.Data;
using MvcApplication.Areas.Manage.Core.Services;
using MvcApplication.Areas.Manage.Core.Services.Language;
using MvcApplication.Data;
using System.Globalization;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("LogInIdentityContextConnection") ?? throw new InvalidOperationException("Connection string 'LogInIdentityContextConnection' not found.");
var connectionString1 = builder.Configuration.GetConnectionString("DataBaseContextConnection") ?? throw new InvalidOperationException("Connection string 'LogInIdentityContextConnection' not found.");

builder.Services.AddDbContext<LogInIdentityContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddDbContext<DataBaseContext>(options => options.UseSqlServer(connectionString1));

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true).AddEntityFrameworkStores<LogInIdentityContext>();

builder.Services.AddRazorPages();
// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<IBranchDetailService, BranchDetailService>();
builder.Services.AddScoped<IBranchService, BranchService>();
#region Localization
//Step 1
builder.Services.AddSingleton<LocalizationService>();
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");
builder.Services.AddMvc().AddViewLocalization().AddDataAnnotationsLocalization(options => {
    options.DataAnnotationLocalizerProvider = (type, factory) => {
        var assemblyName = new AssemblyName(typeof(SharedResource).GetTypeInfo().Assembly.FullName);
        return factory.Create("SharedResource", assemblyName.Name);
    };
});
builder.Services.Configure<RequestLocalizationOptions>(options => {
    var supportedCultures = new List<CultureInfo> {
        new CultureInfo("fr-FR"),
        new CultureInfo("hi"),
        new CultureInfo("en-US"),
        new CultureInfo("ar-AE")
    };
    options.DefaultRequestCulture = new RequestCulture(culture: "fr-FR", uiCulture: "fr-FR");
    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;
    options.RequestCultureProviders.Insert(0, new QueryStringRequestCultureProvider());
});


#endregion
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=Home}/{action=Index}/{id?}");
app.UseEndpoints(endpoints =>
{
    endpoints.MapControllerRoute(
      name: "Manage",
      pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
    );
    endpoints.MapControllerRoute(
name: "default",
pattern: "{controller=Home}/{action=Index}/{id?}"
);

});
app.MapDefaultControllerRoute();//Added for angular
app.MapRazorPages();
app.Run();
