using System.ComponentModel.DataAnnotations.Schema;

namespace EFCoreDemoD02OneToOneTP.Models
{
    public class Car
    {
        /*------------------------------------------------------------------*/
        public int Id { get; set; }
        public string CarModel { get; set; }    
        public string PlateNumber { get; set; }
        /*------------------------------------------------------------------*/
        [ForeignKey("Employee")]
        public int EmployeeId { get; set; }
        public virtual Employee Employee { get; set; }
        /*------------------------------------------------------------------*/
    }
}
