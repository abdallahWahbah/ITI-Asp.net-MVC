using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc;

namespace Model_Layer
{
    public class Student
    {

        // this project of type "class library"
        // don't forget to install sqlserver, tools
        public int Id { get; set; }

        [Required, StringLength(50, MinimumLength = 3, ErrorMessage = "name length ranges from 3-50")] // length 3-50
        //[MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
        public string Name { get; set; }

        [Range(7, 35, ErrorMessage = "Age must range from 7-35")]
        public int Age { get; set; }


        [Required(ErrorMessage = "Email is requirsssssssssed")]
        //[EmailAddress(ErrorMessage = "Invalid Email Address")]
        [Remote("checkEmailExistance", "student", ErrorMessage = "Email exists")] // to use Remote, you need to install "Microsoft.AspNetCore.Mvc"
        //[RegularExpression(@"a-zA-z0......")]
        public string Email { get; set; }

        //[DataType(DataType.Password)]
        //public string Password { get; set; }
        //[Compare("Password", ErrorMessage = "Passwords do not match")]
        //[NotMapped]
        //  [DataType(DataType.Password)]
        //public string ConfirmPassword { get; set; }


        [ForeignKey("Department")]
        public int DeptId { get; set; }
        public Department? Department { get; set; }
        public List<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();

        public override string ToString()
        {
            return $"Id = {Id}, Name = {Name}, Age = {Age} years old, Email = {Email}";
        }
    }
}
