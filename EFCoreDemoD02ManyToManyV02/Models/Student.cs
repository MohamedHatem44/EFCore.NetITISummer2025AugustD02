using System.ComponentModel.DataAnnotations;

namespace EFCoreDemoD02ManyToManyV02.Models
{
    public class Student
    {
        /*------------------------------------------------------------------*/
        [Key]
        public int Std_Id { get; set; }
        public string Name { get; set; }
        /*------------------------------------------------------------------*/
        public virtual ICollection<Student_Course> Student_Courses { get; set; } = new List<Student_Course>();
        /*------------------------------------------------------------------*/
    }
}
