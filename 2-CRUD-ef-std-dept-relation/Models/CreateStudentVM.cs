using Microsoft.AspNetCore.Mvc.Rendering;
using Model_Layer;

namespace _2_CRUD_ef_std_dept_relation.Models
{
    public class CreateStudentVM
    {
        public Student Student { get; set; }
        public SelectList DepartmentSelectList { get; set; }
    }
}
