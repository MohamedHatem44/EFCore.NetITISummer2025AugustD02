using System.ComponentModel.DataAnnotations;

namespace EFCoreDemoD02Project.Models
{
    public class Course
    {
        /*------------------------------------------------------------------*/
        [Key]
        public int Crs_Id { get; set; }
        public string Crs_Name { get; set; }
        /*------------------------------------------------------------------*/
        public virtual ICollection<Instructor> Instructors { get; set; } = new List<Instructor>();
        /*------------------------------------------------------------------*/
        public virtual ICollection<Student_Course> Student_Courses { get; set; } = new List<Student_Course>();
        /*------------------------------------------------------------------*/
    }
}
