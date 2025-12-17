using Abode.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace YourNamespace
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            // Other services registration...

            // Register AbodeDbContext with the DI container
            services.AddDbContext<AbodeDbContext>(options =>
                options.UseSqlServer(Configuration.GetConnectionString("DefaultConnection")));

            // Register controllers
            services.AddControllers();
        }


        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseRouting();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                const string appleAppSiteAssociationJson = @"{
  ""applinks"": {
    ""apps"": [],
    ""details"": [
      {
        ""appID"": ""FYYG7MA99V.com.abodingo.app"",
        ""paths"": [
          ""/open/*"",
          ""/reset-password/*""
        ]
      }
    ]
  }
}";

                // Apple Universal Links (AASA) file hosting
                endpoints.MapGet("/apple-app-site-association", async context =>
                {
                    context.Response.ContentType = "application/json";
                    await context.Response.WriteAsync(appleAppSiteAssociationJson);
                });

                // Common alternate location supported by Apple
                endpoints.MapGet("/.well-known/apple-app-site-association", async context =>
                {
                    context.Response.ContentType = "application/json";
                    await context.Response.WriteAsync(appleAppSiteAssociationJson);
                });

                endpoints.MapControllers(); // This maps the controller routes
            });
        }
    }
}
