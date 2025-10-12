using _2_CRUD_ef_std_dept_relation.DAL_DataAccessLayer;
using _2_CRUD_ef_std_dept_relation.Repos;
using Microsoft.EntityFrameworkCore;
using Model_Layer;

namespace _2_CRUD_ef_std_dept_relation
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            
            // dependency injection
            builder.Services.AddScoped<IEntityRepo<Department>, DepartmentRepo>(); 
            builder.Services.AddScoped<IEntityRepo<Student>, StudentRepo>();
            builder.Services.AddScoped<IStudentEmailExist, StudentRepo>();
            builder.Services.AddDbContext<ITIDbContext>(options => // now you can comment onConfiguration in ITIDbContext
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("con1")); // appsettings.json file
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

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}"); // "Home", "Index" are default values >>> "id" is optional

            app.Run();
        }
    }
}
