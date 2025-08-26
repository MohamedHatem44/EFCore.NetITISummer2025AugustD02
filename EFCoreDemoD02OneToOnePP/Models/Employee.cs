namespace EFCoreDemoD02OneToOnePP.Models
{
    public class Employee
    {
        /*------------------------------------------------------------------*/
        public int Id { get; set; }
        public string Name { get; set; }
        /*------------------------------------------------------------------*/
        public virtual Employee_Car Employee_Car { get; set; }
        /*------------------------------------------------------------------*/
    }
}
