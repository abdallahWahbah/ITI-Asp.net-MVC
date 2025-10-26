using Microsoft.EntityFrameworkCore;
using Model_Layer;

namespace _2_CRUD_ef_std_dept_relation.DAL_DataAccessLayer
{
    public class ITIDbContext: DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<StudentCourse> StudentCourses { get; set; }

        public ITIDbContext() { }
        public ITIDbContext(DbContextOptions<ITIDbContext> options):base(options) { }

        // after using dependency injection in "program.cs", you can comment "OnConfiguring" >>> then use DI in StudentRepo, DepartmentRepo

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog=DbTest3;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");
        //    base.OnConfiguring(optionsBuilder);
        //}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<StudentCourse>(sc =>
            {
                sc.HasKey(e => new { e.StudentId, e.CourseId });
            });

            // initial data
            modelBuilder.Entity<Course>(c =>
            {
                c.HasData(
                    new Course() { Id = 1, CrsName = "html", CrsDuration = 18},
                    new Course() { Id = 2, CrsName = "c#", CrsDuration = 36},
                    new Course() { Id = 3, CrsName = "js", CrsDuration = 15},
                    new Course() { Id = 4, CrsName = "asp", CrsDuration = 21}
                );
            });

            modelBuilder.Entity<Department>(d =>
            {
                d.HasData(
                    new Department() { DeptId = 1, DeptName = "CS", Capacity = 30},
                    new Department() { DeptId = 2, DeptName = "AI", Capacity = 20},
                    new Department() { DeptId = 3, DeptName = "ACC", Capacity = 40},
                    new Department() { DeptId = 4, DeptName = "VR", Capacity = 17}
                );
            });

            //modelBuilder.Entity<Student>(s =>
            //{
            //    // initial data
            //    s.HasData(
            //        new Student() { Id = 10, Age = 20, Name = "Abdallah", DeptId = 1},
            //        new Student() { Id = 11, Age = 30, Name = "Mahmoud", DeptId = 3},
            //        new Student() { Id = 12, Age = 21, Name = "Abdelbary", DeptId = 4},
            //        new Student() { Id = 13, Age = 45, Name = "Wahbah", DeptId = 2},
            //        new Student() { Id = 14, Age = 13, Name = "Mohammed", DeptId = 2},
            //        new Student() { Id = 15, Age = 31, Name = "Saleh", DeptId = 3},
            //        new Student() { Id = 16, Age = 56, Name = "sanaa", DeptId = 2},
            //        new Student() { Id = 17, Age = 12, Name = "Enrahim", DeptId = 4},
            //        new Student() { Id = 18, Age = 16, Name = "Nada", DeptId = 3},
            //        new Student() { Id = 19, Age = 19, Name = "Sara", DeptId = 2},
            //        new Student() { Id = 20, Age = 23, Name = "Alyaa", DeptId = 1}
            //    );
            //});
        }
    }
}
