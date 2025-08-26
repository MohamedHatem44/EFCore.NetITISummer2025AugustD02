using System.ComponentModel.DataAnnotations.Schema;

namespace EFCoreDemoD02TrySeading.Models
{
    public class Employee
    {
        /*------------------------------------------------------------------*/
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public decimal Salary { get; set; }
        /*------------------------------------------------------------------*/
        [ForeignKey("Department")]
        public int DeptId { get; set; }
        // Navigation Prop
        // Reference from class inside another class
        public Department Department { get; set; }
        /*------------------------------------------------------------------*/
    }
}
