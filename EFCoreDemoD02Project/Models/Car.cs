using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EFCoreDemoD02Project.Models
{
    public class Car
    {
        /*------------------------------------------------------------------*/
        [Key]
        public int CarId { get; set; }
        public string PlateNumber { get; set; }
        /*------------------------------------------------------------------*/
        [ForeignKey("Instructor")]
        public int InstructorId { get; set; }
        public Instructor Instructor { get; set; }
        /*------------------------------------------------------------------*/
    }
}
