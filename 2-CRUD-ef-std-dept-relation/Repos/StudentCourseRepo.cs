using _2_CRUD_ef_std_dept_relation.DAL_DataAccessLayer;
using Microsoft.EntityFrameworkCore;
using Model_Layer;

namespace _2_CRUD_ef_std_dept_relation.Repos
{
    public class StudentCourseRepo
    {
        ITIDbContext dbContext;

        public StudentCourseRepo(ITIDbContext _ITIDbContext)
        {
            dbContext = _ITIDbContext;
        }
        public void AddStudentWithDegree(int courseId, int studentId, int degree)
        {
            dbContext.StudentCourses.Add(new StudentCourse() { CourseId = courseId, StudentId = studentId, degree = degree });
        }
        public void Save()
        {
            dbContext.SaveChanges();
        }
    }
}
