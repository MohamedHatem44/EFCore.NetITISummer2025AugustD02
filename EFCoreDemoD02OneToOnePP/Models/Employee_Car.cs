using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace EFCoreDemoD02OneToOnePP.Models
{
    [PrimaryKey("EmployeeId", "CarId")]
    public class Employee_Car
    {
        /*------------------------------------------------------------------*/
        /// Relation With Employee
        [ForeignKey("Employee")]
        public int EmployeeId { get; set; }
        public virtual Employee Employee { get; set; }
        /*------------------------------------------------------------------*/
        /// Relation With Car
        [ForeignKey("Car")]
        public int CarId { get; set; }
        public Car Car { get; set; }
        /*------------------------------------------------------------------*/
    }
}
