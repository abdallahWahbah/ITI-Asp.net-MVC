using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model_Layer
{
    public class Course
    {
        public int Id { get; set; }
        public string CrsName { get; set; }
        public int CrsDuration { get; set; }

        public List<Department> Departments { get; set; }
        public List<StudentCourse> CourseStudents { get; set; } = new List<StudentCourse>();
    }
}
