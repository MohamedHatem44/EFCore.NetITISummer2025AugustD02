using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EFCoreDemoD02Project.Models
{
    public class Instructor
    {
        /*------------------------------------------------------------------*/
        [Key]
        public int InstructorId { get; set; }
        public string Name { get; set; }
        /*------------------------------------------------------------------*/
        public virtual Car Car { get; set; }
        /*------------------------------------------------------------------*/
        [ForeignKey("Department")]
        public int DepartmentId { get; set; }
        public virtual Department Department { get; set; }
        /*------------------------------------------------------------------*/
        public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
        /*------------------------------------------------------------------*/
    }
}
