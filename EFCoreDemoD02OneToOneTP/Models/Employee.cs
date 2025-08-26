namespace EFCoreDemoD02OneToOneTP.Models
{
    public class Employee
    {
        /*------------------------------------------------------------------*/
        public int Id { get; set; }
        public string Name { get; set; }
        /*------------------------------------------------------------------*/
        public virtual Car Car { get; set; }
        /*------------------------------------------------------------------*/
    }
}
