using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using MINI_STORE.Models;

using SwaggerModels = Microsoft.OpenApi.Models;

using MINI_STORE.Data;

namespace MINI_STORE
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddDbContext<AppDbContext>(options=>options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

            builder.Services.AddControllersWithViews().AddViewLocalization
                (Microsoft.AspNetCore.Mvc.Razor.LanguageViewLocationExpanderFormat.Suffix)
                .AddDataAnnotationsLocalization(options =>
                {
                    options.DataAnnotationLocalizerProvider = (type, factory) =>
                    factory.Create(typeof(SharedResource));
                });

            var supportedCultures = new[] { "ar", "en-US" };

            builder.Services.Configure<RequestLocalizationOptions>(options =>
            {
                options.SetDefaultCulture(supportedCultures[0]);
                options.AddSupportedCultures(supportedCultures);
                options.AddSupportedUICultures(supportedCultures);

                // «“«·… „“Êœ ·€… «·„ ’›Õ   
                var browserLanguageProvider = options.RequestCultureProviders
                .OfType < Microsoft.AspNetCore.Localization.AcceptLanguageHeaderRequestCultureProvider> ()
                .FirstOrDefault ();

                if(browserLanguageProvider != null)
                {
                    options.RequestCultureProviders.Remove(browserLanguageProvider);
                }
            });

            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredLength = 4;

            }).AddEntityFrameworkStores<AppDbContext> ().AddDefaultTokenProviders();

            builder.Services.AddSession();

            builder.Services.AddHttpClient();

            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new()
                {
                    Title = "Ê«ÃÂ… »—„Ã…  ÿ»Ìﬁ«  «·„ Ã— «·≈·Ìﬂ —Ê‰Ì -",
                    Version = "v1",
                    Description = "„” ‰œ«  ÊÊ«ÃÂ… «Œ »«— «·‹ API «·Œ«’… »‰Ÿ«„ «·„ﬁ«ÂÌ «·„ ﬂ«„·"
                });

                
                options.DocInclusionPredicate((docName, apiDesc) =>
                {

                    return apiDesc.ActionDescriptor.RouteValues.ContainsKey("controller") &&
                           !apiDesc.ActionDescriptor.DisplayName!.Contains("AccountController") &&
                           !apiDesc.ActionDescriptor.DisplayName!.Contains("HomeController") &&
                           !apiDesc.ActionDescriptor.DisplayName!.Contains("ProductsController") &&
                           !apiDesc.ActionDescriptor.DisplayName!.Contains("ProductsDetailsController");
                });
            });

            var app = builder.Build();

            app.UseRequestLocalization();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }
            

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint("/swagger/v1/swagger.json", "ıE-Commerce API v1");
                });
            }

            app.UseRouting();
            
            app.UseAuthentication();
            app.UseAuthorization();

            app.UseSession();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
