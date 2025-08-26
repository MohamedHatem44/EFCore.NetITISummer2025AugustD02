using System.ComponentModel.DataAnnotations;

namespace EFCoreDemoD02ManyToManyV02.Models
{
    public class Course
    {
        /*------------------------------------------------------------------*/
        [Key]
        public int Crs_Id { get; set; }
        public string Crs_Name { get; set; }
        /*------------------------------------------------------------------*/
        public virtual ICollection<Student_Course> Student_Courses { get; set; } = new List<Student_Course>(); // Many
        /*------------------------------------------------------------------*/
    }
}
