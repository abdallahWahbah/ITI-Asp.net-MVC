using _2_CRUD_ef_std_dept_relation.DAL_DataAccessLayer;
using Microsoft.EntityFrameworkCore;
using Model_Layer;

namespace _2_CRUD_ef_std_dept_relation.Repos
{
    // We wanna make a layer (repo) between DAL and Controller
    public interface IStudentEmailExist
    {
        public bool DoesEmailExist(string email);
    }
    public class StudentRepo : IEntityRepo<Student>, IDisposable, IStudentEmailExist
    {
        ITIDbContext dbContext; // = new ITIDbContext();
        public StudentRepo(ITIDbContext _dbContext) { dbContext = _dbContext; } // using constructor injection


        public List<Student> GetAll()
        {
            return dbContext.Students.Include(s => s.Department).ToList(); // eager laod
        }
        public Student Get(int id)
        {
            return dbContext.Students.Find(id); //dbContext.Students.FirstOrDefault(x => x.Id == id);
        }
        public Student Insert(Student std)
        {
            dbContext.Students.Add(std);
            return std;
        }
        public Student Update(Student std)
        {
            dbContext.Students.Update(std); // dbContext.Update(std);
            return std;
        }
        public void Delete(int id)
        {
            Student std = dbContext.Students.Find(id);
            dbContext.Students.Remove(std);
            //dbContext.Students.Where(s => s.Id == id).ExecuteDelete(); // immediate execution (no need to SaveChange())
        }
        public int Save()
        {
            return dbContext.SaveChanges(); // return num of rows affected
        }
        public void Dispose()
        {
            dbContext.Dispose();
        }

        public bool DoesEmailExist(string email)
        {
            return dbContext.Students.Any(s => s.Email == email);
        }
    }
}
