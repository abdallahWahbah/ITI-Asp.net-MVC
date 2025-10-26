using _2_CRUD_ef_std_dept_relation.DAL_DataAccessLayer;
using _2_CRUD_ef_std_dept_relation.Repos;
using Microsoft.AspNetCore.Identity;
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
            builder.Services.AddScoped< DepartmentRepo, DepartmentRepo> (); 
            builder.Services.AddScoped<IEntityRepo<Student>, StudentRepo>();
            builder.Services.AddScoped<IStudentEmailExist, StudentRepo>();
            builder.Services.AddScoped<DepartmentCourseRepo>();
            builder.Services.AddScoped<StudentCourseRepo>();
            // allow DI for DB // now you can comment onConfiguring in ITIDbContext
            builder.Services.AddDbContext<ITIDbContext>(options => 
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("con1")); // appsettings.json file
            });
            // allow DI for authentication 
            builder.Services.AddDbContext<AuthDbContext>(options =>
            {
                // add-migration adding_auth_db_context -context AuthDbContext // update-database -context AuthDbContext
                options.UseSqlServer(builder.Configuration.GetConnectionString("con2"));
            });
            // allow DI for UserManager, RoleManager (AccountController, AdminUsersController)
            builder.Services.AddIdentity<IdentityUser, IdentityRole>(e =>
            {
                // you can add more customization >> or neglect it >> AddIdentity<IdentityUser, IdentityRole>()
                e.Password.RequiredLength = 3;
                e.Password.RequireLowercase = false;
                e.Password.RequireUppercase = false;
                e.Password.RequireNonAlphanumeric = false;
                e.Password.RequireDigit = false;
            })
                            .AddEntityFrameworkStores<AuthDbContext>();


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
                pattern: "{controller=Home}/{action=Index}/{id?}"); // "Home", "Index" are default values >>> "id" is optional

            app.Run();
        }
    }
}
