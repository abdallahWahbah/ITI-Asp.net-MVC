using System.ComponentModel.DataAnnotations.Schema;

namespace Model_Layer
{
    public class Student
    {

        // this project of type "class library"
        // don't forget to install sqlserver, tools
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }

        [ForeignKey("Department")]
        public int DeptId { get; set; }
        public Department Department { get; set; }

        public override string ToString()
        {
            return $"Id = {Id}, Name = {Name}, Age = {Age} years old";
        }
    }
}
