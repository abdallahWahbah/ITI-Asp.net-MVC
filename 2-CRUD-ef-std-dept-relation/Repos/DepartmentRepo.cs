using _2_CRUD_ef_std_dept_relation.DAL_DataAccessLayer;
using Microsoft.EntityFrameworkCore;
using Model_Layer;

namespace _2_CRUD_ef_std_dept_relation.Repos
{
    // We wanna make a layer (repo) between DAL and Controller
    public class DepartmentRepo : IEntityRepo<Department>, IDisposable
    {
        ITIDbContext dbContext; //  = new ITIDbContext();

        public DepartmentRepo(ITIDbContext _dbContext) { dbContext = _dbContext; } // using constructor injection
        public List<Department> GetAll()
        {
            return dbContext.Departments.Where(d => d.IsActive == true).ToList(); // only show active (not deleted) departments
        }
        public Department GetDepartmentWithStudents(int id)
        {
            return dbContext.Departments.Include(d => d.Students).FirstOrDefault(d => d.DeptId == id);
        }
        public Department Get(int id)
        {
            return dbContext.Departments.Find(id);
        }
        public Department Insert(Department dept)
        {
            dbContext.Departments.Add(dept); // dbContext.Add(dept);
            return dept;
        }
        public Department Update(Department dept)
        {
            dbContext.Departments.Update(dept); // dbContext.Update(dept);
            return dept;
        }
        public void Delete(int id)
        {
            Department dept = dbContext.Departments.Include(d => d.Students).FirstOrDefault(d => d.DeptId == id); // eager load
            if (dept.Students.Count() == 0)
                dbContext.Remove(dept); // hard delete
            else
            {
                dept.IsActive = false; // soft delete (we don't delete it actually, just set IsActive=false to prevent other students from selecting it)
                Update(dept);
            }
        }
        public int Save()
        {
            return dbContext.SaveChanges();
        }
        public void Dispose()
        {
            dbContext.Dispose();
        }
    }
}
