using BAIS3130_Demonstration.Pages;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BAIS3130_Demonstration
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddHttpContextAccessor();

            builder.Services.Configure<CookiePolicyOptions>(options =>
            {
                options.CheckConsentNeeded = context => true;
                options.MinimumSameSitePolicy = Microsoft.AspNetCore.Http.SameSiteMode.None;
            });

            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(cookieOptions =>
                {
                    cookieOptions.LoginPath = "/Login";
                    cookieOptions.LogoutPath = "/Admin/Logout";
                    cookieOptions.SlidingExpiration = true;
                    cookieOptions.AccessDeniedPath = "/Admin/Forbidden";
                    cookieOptions.ExpireTimeSpan = TimeSpan.FromDays(2);
                    cookieOptions.Cookie.HttpOnly = true;
                });

            builder.Services.AddRazorPages();
            var app = builder.Build();

            // Configure the HTTP request pipleline
            if (!app.Environment.IsDevelopment())// check for production environment
            {
                app.UseDeveloperExceptionPage(); // not for production, remove for final release
                // app.UseExceptionHandler("/Error"); // customized error page, use for final release
            }

            app.UseStaticFiles(); // add for wwwroot
            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapRazorPages();

            app.Run();
        }
    }
}
