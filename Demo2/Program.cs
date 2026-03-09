using ITIEntities.Data;
using ITIEntities.Repo;
using Microsoft.EntityFrameworkCore;

namespace Demo2
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorPages();


            //builder.Services.AddDbContext<ITIContext>(options =>
            //options.UseSqlServer(builder.Configuration.GetConnectionString("conn1")));///AI to scaffold
            //builder.Services.AddRazorPages();



            builder.Services.AddScoped<IUnitofWork, UnitofWork>();
            builder.Services.AddDbContext<ITIContext>(s =>
            {
                s.UseSqlServer(builder.Configuration.GetConnectionString("conn1"));//this is the Cadillac go to app settings.json
            });



            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapRazorPages();

            app.Run();
        }
    }
}
