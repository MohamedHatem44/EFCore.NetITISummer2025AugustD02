using System.ComponentModel.DataAnnotations;

namespace EFCoreDemoD02ManyToManyV01.Models
{
    public class Student
    {
        /*------------------------------------------------------------------*/
        [Key]
        public int Std_Id { get; set; }
        public string Name { get; set; }
        /*------------------------------------------------------------------*/
        public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
        /*------------------------------------------------------------------*/
    }
}
