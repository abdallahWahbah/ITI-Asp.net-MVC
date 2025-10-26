namespace _2_CRUD_ef_std_dept_relation.Models.ViewModels
{
    public class PostDepartmentCourseUpdateMV
    {
        public int DeptId { get; set; }
        public int[] CoursesToRemove { get; set; }
        public int[] CoursesToAdd { get; set; }
    }
}
