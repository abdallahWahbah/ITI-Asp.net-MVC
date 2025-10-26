using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model_Layer
{
    public class StudentCourse
    {
        // relation between student and course is (many to many), but there is a property (degree) in that relation, so we have to write this model by hand (not just navigation properties)
        // don't forget to make (PK in DAL as (StudentId & CourseId)), DbSet<StudentCourse>
        
        [ForeignKey("Student")]
        public int StudentId { get; set; }
        [ForeignKey("Course")]
        public int CourseId { get; set; }
        public int? degree { get; set; }


        public Student Student { get; set; } // the relation must be (1 to many0)
        public Course Course {  get; set; } // the relation must be (1 to many0)

    }
}
