using EFCoreDemoD02ManyToManyV02.Models;
using Microsoft.EntityFrameworkCore;

namespace EFCoreDemoD02ManyToManyV02.Context
{
    public class MyContext : DbContext
    {
        /*------------------------------------------------------------------*/
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string connectionString = "Server=MOHAMED-HATEM\\SQLEXPRESS;Database=EFCoreMMV02;Trusted_Connection=True;TrustServerCertificate=true";
            optionsBuilder.UseSqlServer(connectionString);
        }
        /*------------------------------------------------------------------*/
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            /// Fluent API
            /// CPK
            modelBuilder
                .Entity<Student_Course>()
                .HasKey(e => new { e.StudentId, e.CourseId });

            base.OnModelCreating(modelBuilder);
        }
        /*------------------------------------------------------------------*/
        #region Tables
        public virtual DbSet<Student> Students { get; set; }
        public virtual DbSet<Course> Courses { get; set; }
        public virtual DbSet<Student_Course> Student_Courses { get; set; }
        #endregion
        /*------------------------------------------------------------------*/
    }
}
