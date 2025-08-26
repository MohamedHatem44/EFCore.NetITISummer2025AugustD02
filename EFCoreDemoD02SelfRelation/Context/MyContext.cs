using EFCoreDemoD02SelfRelation.Models;
using Microsoft.EntityFrameworkCore;

namespace EFCoreDemoD02SelfRelation.Context
{
    public class MyContext : DbContext
    {
        /*------------------------------------------------------------------*/
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string connectionString = "Server=MOHAMED-HATEM\\SQLEXPRESS;Database=G3Self;Trusted_Connection=True;TrustServerCertificate=true";
            optionsBuilder.UseSqlServer(connectionString);
        }
        /*------------------------------------------------------------------*/
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder
                .Entity<Employee>()
                .HasOne(e => e.Manager)
                .WithMany(e=>e.ManagedEmployees)
                .HasForeignKey(e=>e.ManagerId)
                .OnDelete(DeleteBehavior.NoAction);

            base.OnModelCreating(modelBuilder);
        }
        /*------------------------------------------------------------------*/
        #region Tables
        public virtual DbSet<Employee> Employees { get; set; }
        #endregion
        /*------------------------------------------------------------------*/
    }
}
