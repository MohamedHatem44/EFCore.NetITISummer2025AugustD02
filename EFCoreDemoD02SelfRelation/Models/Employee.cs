namespace EFCoreDemoD02SelfRelation.Models
{
    public class Employee
    {
        /*------------------------------------------------------------------*/
        public int Id { get; set; }
        public string Name { get; set; }
        /*------------------------------------------------------------------*/
        // Self Relation
        public int ManagerId { get; set; }
        public virtual Employee Manager { get; set; }
        /*------------------------------------------------------------------*/
        public virtual ICollection<Employee> ManagedEmployees { get; set; } = new List<Employee>();
        /*------------------------------------------------------------------*/
    }
}
