using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using Model_Layer;

namespace _2_CRUD_ef_std_dept_relation.Models
{
    public class CreateStudentVM
    {
        public Student Student { get; set; }
        [ValidateNever]
        public List<Department> Departments { get; set; }
    }
}
