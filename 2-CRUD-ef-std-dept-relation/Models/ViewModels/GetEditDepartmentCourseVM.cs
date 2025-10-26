using Model_Layer;

namespace _2_CRUD_ef_std_dept_relation.Models.ViewModels
{
    public class GetEditDepartmentCourseVM
    {
        public Department Department { get; set; }
        public List<Course> CoursesExistInDepartment { get; set; }
        public List<Course> CoursesNotExistInDepartment { get; set; }

    }
}
