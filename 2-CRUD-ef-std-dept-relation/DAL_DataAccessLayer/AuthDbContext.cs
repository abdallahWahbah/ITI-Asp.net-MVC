using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace _2_CRUD_ef_std_dept_relation.DAL_DataAccessLayer
{
    //public class ApplicationUser: IdentityUser 
    //{
    //    public int Age { get; set; }
    //    public bool HasFamily { get; set; }
    //}
    public class AuthDbContext : IdentityDbContext // <ApplicationUser> // if you wanna add more properties for the user
    { // download "Microsoft.AspNetCore.Identity.EntityFrameworkCore"
        public AuthDbContext(DbContextOptions<AuthDbContext> options) : base(options) { } // don't forget to allow injection "AddDbContext<AuthDbContext>" in program.cs, app.useAuthentication();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            string adminId = Guid.NewGuid().ToString();
            string studentId = Guid.NewGuid().ToString();
            string instructorId = Guid.NewGuid().ToString();
            string userId = Guid.NewGuid().ToString();

            List<IdentityRole> roles = new List<IdentityRole>()
            {
                new IdentityRole(){Id = adminId, Name = "Admin", NormalizedName = "ADMIN"},
                new IdentityRole(){Id = studentId, Name = "Student", NormalizedName = "STUDENT"},
                new IdentityRole(){Id = instructorId, Name = "Instrutor", NormalizedName = "INSTRUCTOR"},
            };
            IdentityUser user = new IdentityUser() { Id = userId, UserName = "admin@iti.gov", Email = "admin@iti.gov" }; // You must add NormalizeUserName, NormalizeEmail so as to be able to login as admin (modified it in DB)
            user.PasswordHash = new PasswordHasher<IdentityUser>().HashPassword(user, "admin123");

            // seeding data
            builder.Entity<IdentityRole>(e => e.HasData(roles));
            builder.Entity<IdentityUser>(e => e.HasData(user));
            builder.Entity<IdentityUserRole<string>>(s => // "string" defines the type of PK
            {
                s.HasData(
                    new IdentityUserRole<string>() { RoleId = adminId, UserId = userId} // now admin is a "user" and has role of "admin"
                );
            });

            base.OnModelCreating(builder);
        }
    }
}
