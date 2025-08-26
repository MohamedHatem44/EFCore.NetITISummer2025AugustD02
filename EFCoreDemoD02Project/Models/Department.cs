using System.ComponentModel.DataAnnotations;

namespace EFCoreDemoD02Project.Models
{
    public class Department
    {
        /*------------------------------------------------------------------*/
        [Key]
        public int DeptId { get; set; }
        public int DeptName { get; set; }
        /*------------------------------------------------------------------*/
        public ICollection<Instructor> Instructors { get; set; } = new List<Instructor>();
        /*------------------------------------------------------------------*/
        public ICollection<Student> Students { get; set; } = new List<Student>();
        /*------------------------------------------------------------------*/
    }
}
