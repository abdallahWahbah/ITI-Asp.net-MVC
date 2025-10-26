namespace _3_cookie_session_actionFilter_auth
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            //builder.Services.AddSession(); // inject session
            //// you can add more customization to the session
            builder.Services.AddSession(s =>
            {
                s.IdleTimeout = TimeSpan.FromMinutes(20); // setting session timeout (default is 20 minutes) (before 20 min is done, if you made a req, the timeout get computed from zero again)
                s.Cookie.Name = "MySessionCookie"; // seet a custom cookie name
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

            app.UseSession(); // enable session middleware
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
