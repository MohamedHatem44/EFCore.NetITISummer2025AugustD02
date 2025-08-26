namespace EFCoreDemoD02OneToOnePP.Models
{
    public class Car
    {
        /*------------------------------------------------------------------*/
        public int Id { get; set; }
        public string CarModel { get; set; }
        public string PlateNumber { get; set; }
        /*------------------------------------------------------------------*/
        public virtual Employee_Car Employee_Car { get; set; }
        /*------------------------------------------------------------------*/
    }
}
