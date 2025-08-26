using EFCoreDemoD02OneToOneTP.Models;
using Microsoft.EntityFrameworkCore;

namespace EFCoreDemoD02OneToOneTP.Context
{
    public class MyContext : DbContext
    {
        /*------------------------------------------------------------------*/
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string connectionString = "Server=MOHAMED-HATEM\\SQLEXPRESS;Database=G3OneToOneTP;Trusted_Connection=True;TrustServerCertificate=true";
            optionsBuilder.UseSqlServer(connectionString);
        }
        /*------------------------------------------------------------------*/
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
        /*------------------------------------------------------------------*/
        #region Tables
        public virtual DbSet<Employee> Employees { get; set; }
        public virtual DbSet<Car> Cars { get; set; }
        #endregion
        /*------------------------------------------------------------------*/
    }
}
