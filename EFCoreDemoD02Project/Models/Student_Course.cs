using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace EFCoreDemoD02Project.Models
{
    [PrimaryKey("StudentId", "CourseId")]
    public class Student_Course
    {
        /*------------------------------------------------------------------*/
        /// Relation With Student
        [ForeignKey("Student")]
        public int StudentId { get; set; }
        public virtual Student Student { get; set; } // One

        /*------------------------------------------------------------------*/
        /// Relation With Course
        [ForeignKey("Course")]
        public int CourseId { get; set; }
        public virtual Course Course { get; set; }
        /*------------------------------------------------------------------*/
        public int Grade { get; set; }
        /*------------------------------------------------------------------*/
    }
}
