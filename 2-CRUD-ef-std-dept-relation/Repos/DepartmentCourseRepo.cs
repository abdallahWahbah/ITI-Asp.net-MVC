using _2_CRUD_ef_std_dept_relation.DAL_DataAccessLayer;
using _2_CRUD_ef_std_dept_relation.Models.ViewModels;
using Microsoft.EntityFrameworkCore;
using Model_Layer;

namespace _2_CRUD_ef_std_dept_relation.Repos
{
    public class DepartmentCourseRepo
    {
        ITIDbContext dbContext;
        public DepartmentCourseRepo(ITIDbContext _dbContext)
        {
            dbContext = _dbContext;
        }
        public GetEditDepartmentCourseVM GetDepartmentCourse(int deptId)
        {
            GetEditDepartmentCourseVM model = new GetEditDepartmentCourseVM();
            model.Department = dbContext.Departments.Include(d => d.Courses).FirstOrDefault(s => s.DeptId == deptId);
            model.CoursesExistInDepartment = model.Department.Courses;
            var allCourses = dbContext.Courses.ToList();
            model.CoursesNotExistInDepartment = allCourses.Except(model.CoursesExistInDepartment).ToList();
            return model;
        }
        public void UpdateDepartmentCourses(PostDepartmentCourseUpdateMV model)
        {
            var dept = dbContext.Departments.Include(d => d.Courses).FirstOrDefault(s => s.DeptId == model.DeptId);
            if(model.CoursesToRemove != null)
                foreach(var i in model.CoursesToRemove)
                {
                    var course = dbContext.Courses.FirstOrDefault(c => c.Id == i);
                    dept.Courses.Remove(course);
                }
            if(model.CoursesToAdd != null)
                foreach (var i in model.CoursesToAdd)
                {
                    var course = dbContext.Courses.FirstOrDefault(c => c.Id == i);
                    dept.Courses.Add(course);
                }
        }
        public Department GetDepartmentWithCourses(int id)
        {
            return dbContext.Departments.Include(d => d.Courses).FirstOrDefault(s => s.DeptId == id);
        }
        public Department GetDepartmentWithStudents(int id)
        {
            return dbContext.Departments.Include(d => d.Students).FirstOrDefault(d => d.DeptId == id);
        }
        public Course GetCourseById(int id)
        {
            return dbContext.Courses.FirstOrDefault(c => c.Id == id);
        }
        public void Save()
        {
            dbContext.SaveChanges();
        }
    }
}
