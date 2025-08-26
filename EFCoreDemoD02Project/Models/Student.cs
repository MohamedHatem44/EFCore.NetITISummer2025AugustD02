using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EFCoreDemoD02Project.Models
{
    public class Student
    {
        /*------------------------------------------------------------------*/
        [Key]
        public int Std_Id { get; set; }
        public string Name { get; set; }
        /*------------------------------------------------------------------*/
        [ForeignKey("Department")]
        public int DepartmentId { get; set; }
        public virtual Department Department { get; set; }
        /*------------------------------------------------------------------*/
        public virtual ICollection<Student_Course> Student_Courses { get; set; } = new List<Student_Course>();
        /*------------------------------------------------------------------*/
    }
}
