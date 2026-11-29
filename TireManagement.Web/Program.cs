using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Localization;
using TireManagement.BLL.Common;
using TireManagement.BLL.Services.Implementation;
using TireManagement.DAL.Common;
using TireManagement.DAL.Database;
using TireManagement.DAL.Interfaces;
using TireManagement.Web.Language;
using TireManagement.Web.ModelBinders;

namespace TireManagement.Web;

public class Program
{
	public static void Main(string[] args)
	{
		WebApplicationBuilder webApplicationBuilder = WebApplication.CreateBuilder(args);
		string connectionString = webApplicationBuilder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");
		webApplicationBuilder.Services.AddDbContext<ApplicationDbContext>((DbContextOptionsBuilder options) =>
		{
			options.UseSqlServer(connectionString);
		});
		webApplicationBuilder.Services.AddHttpContextAccessor();
		webApplicationBuilder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
		webApplicationBuilder.Services.AddBusinessInDAL();
		webApplicationBuilder.Services.AddBusinessInBll();
		webApplicationBuilder.Services.AddControllersWithViews((MvcOptions options) =>
		{
			options.ModelBinderProviders.Insert(0, new DecimalModelBinderProvider());
		}).AddViewLocalization(LanguageViewLocationExpanderFormat.Suffix).AddDataAnnotationsLocalization((MvcDataAnnotationsLocalizationOptions options) =>
		{
			options.DataAnnotationLocalizerProvider = (Type type, IStringLocalizerFactory factory) => factory.Create(typeof(SharedResource));
		});
		WebApplication webApplication = webApplicationBuilder.Build();
		if (!webApplication.Environment.IsDevelopment())
		{
			webApplication.UseExceptionHandler("/Home/Error");
			webApplication.UseHsts();
		}
		webApplication.UseHttpsRedirection();
		webApplication.UseStaticFiles();
		CultureInfo[] array = new CultureInfo[2]
		{
			new CultureInfo("ar-EG"),
			new CultureInfo("en-US")
		};
		webApplication.UseRequestLocalization(new RequestLocalizationOptions
		{
			DefaultRequestCulture = new RequestCulture("en-US"),
			SupportedCultures = array,
			SupportedUICultures = array,
			RequestCultureProviders = new List<IRequestCultureProvider>
			{
				new QueryStringRequestCultureProvider(),
				new CookieRequestCultureProvider()
			}
		});
		webApplication.UseRouting();
		webApplication.UseAuthorization();
        // Old bookmarks lead to the single Money page. Old POST actions are removed.
        webApplication.MapGet("/Accounts/{**path}", () => Microsoft.AspNetCore.Http.Results.Redirect("/Money"));
        webApplication.MapGet("/Transactions/{**path}", () => Microsoft.AspNetCore.Http.Results.Redirect("/Money"));
        webApplication.MapGet("/MoneyTransfers/{**path}", () => Microsoft.AspNetCore.Http.Results.Redirect("/Money"));
		webApplication.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
		webApplication.Run();
	}
}
