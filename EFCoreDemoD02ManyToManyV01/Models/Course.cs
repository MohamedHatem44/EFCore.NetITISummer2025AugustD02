using System.ComponentModel.DataAnnotations;

namespace EFCoreDemoD02ManyToManyV01.Models
{
    public class Course
    {
        /*------------------------------------------------------------------*/
        [Key]
        public int Crs_Id { get; set; }
        public string Crs_Name { get; set; }
        /*------------------------------------------------------------------*/
        public virtual ICollection<Student> Students { get; set; } = new List<Student>();
        /*------------------------------------------------------------------*/
    }
}
