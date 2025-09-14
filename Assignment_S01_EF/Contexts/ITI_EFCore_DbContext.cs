using Assignment_S01_EF.Models;
using Microsoft.EntityFrameworkCore;

namespace Assignment_S01_EF.Contexts
{
    internal class ITI_EFCore_DbContext : DbContext
    {
        public ITI_EFCore_DbContext() : base()
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog=ITI_EFCore_DB;Integrated Security=True;Encrypt=False");
            optionsBuilder.UseSqlServer("Server = .; Database = ITI_EFCore_DB; Trusted_Connection = true; TrustServerCertificate = true");
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; } 
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Topic> Topics { get; set; }
    }
}
