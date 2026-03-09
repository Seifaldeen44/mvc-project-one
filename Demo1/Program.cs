using ITIEntities;
using ITIEntities.Data;
using ITIEntities.Repo;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Demo1
    //DIC => Dependency Injection Container consists of key and value  the key in most cases is a name of
    //an "Interface" and the value is an "Object that i want tho create" 
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            //builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).
            //    AddCookie(s =>
            //    {
            //        //s.LoginPath = "/department";
            //    });
            builder.Services.AddIdentity<IdentityUser, IdentityRole>(s => 
            {
                s.SignIn.RequireConfirmedEmail = false;
                //s.Password.RequiredLength = 10;
                //s.Lockout.AllowedForNewUsers = true;
            }).
                AddEntityFrameworkStores<ITIContext>();
            builder.Services.AddScoped<IUnitofWork,UnitofWork>();
            //builder.Services.AddTransient<IEntityRepo<Department>, EntityRepo<Department>>();//here the key is the Interface called IEntityRepo and the value is DepartmentRepo as i want to create object from it
            //builder.Services.AddTransient<IEntityRepo<Student>, EntityRepo<Student>>();


            //builder.Services.AddDbContext<ITIContext,ITIContext>();//Scoped as default and this is not that much maintainable
            //builder.Services.AddDbContext<ITIContext>(s =>
            //{
            //    s.UseSqlServer("Server = .;Initial Catalog=itialex46;Integrated Security=true;Encrypt=True;Trust Server Certificate=True");//still not th Cadillac 
            //});
            builder.Services.AddDbContext<ITIContext>(s =>
            {
                s.UseSqlServer(builder.Configuration.GetConnectionString("conn1"));//this is the Cadillac go to app settings.json
            });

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
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
