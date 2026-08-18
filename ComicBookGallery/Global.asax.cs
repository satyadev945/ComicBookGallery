using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace ComicBookGallery
{
    // Migrated from System.Web.HttpApplication (IIS-specific) to ASP.NET Core middleware pipeline.
    // The IIS HttpApplication lifecycle is replaced by ASP.NET Core's Startup/Program pattern,
    // which runs on Kestrel without IIS dependencies.
    //
    // Cloud Readiness (cr-dotnet-0010): Web.config XDT transformations (Web.Debug.config,
    // Web.Release.config) have been replaced by ASP.NET Core's built-in environment-based
    // configuration system:
    //   - appsettings.json               → base settings for all environments
    //   - appsettings.Development.json   → overrides for Development (replaces Web.Debug.config)
    //   - appsettings.Production.json    → overrides for Production (replaces Web.Release.config)
    // The active environment is controlled at runtime via the ASPNETCORE_ENVIRONMENT
    // environment variable — no rebuild required.
    public class Startup
    {
        private readonly IConfiguration _configuration;

        public Startup(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void ConfigureServices(IServiceCollection services)
        {
            // Register MVC controllers with views (replaces AreaRegistration and RouteConfig)
            services.AddControllersWithViews();
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                // Development: detailed error pages — equivalent to debug="true" in Web.Debug.config
                app.UseDeveloperExceptionPage();
            }
            else
            {
                // Production: generic error handler — equivalent to <compilation xdt:Transform="RemoveAttributes(debug)" />
                // in Web.Release.config, which disabled debug mode for release builds.
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            // ASP.NET Core built-in static files middleware replaces IIS static file handler
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            // Replaces RouteConfig.RegisterRoutes(RouteTable.Routes) with attribute/conventional routing
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=ComicBooks}/{action=Detail}/{id?}");
            });
        }
    }
}
