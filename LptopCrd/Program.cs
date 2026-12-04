
using LptopCrd.Data;
using LptopCrd.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace LptopCrd
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            //Add services here like (datbase, Identity, etc)

            // Add services to the container.
            builder.Services.AddControllersWithViews();


            //Dependency injection setup
            builder.Services.AddScoped<IPaymentService, PaypalService>();
            builder.Services.AddDbContext<ApplicationDbContext>(options=>options.UseSqlServer(builder.Configuration.GetConnectionString("LaptopDbConnection")));

            var app = builder.Build();

            // Configure the HTTP request pipeline.
           
            app.UseStaticFiles();     // 2.Allowing serving of CSS, JS, Image etc
            
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();      // 3. Decide where the reQuest should go.

            app.UseAuthorization();  // 4.check the user is allowed..

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
