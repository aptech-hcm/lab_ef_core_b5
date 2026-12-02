using ef_core.Model;
using Microsoft.EntityFrameworkCore;

namespace ef_core.Database
{
   public class AppDbContext : DbContext
   {
        private const string connectionString = @"
        Data Source=tcp:localhost,1433;
        Initial Catalog=ef_core;
        User ID=sa;
        Password=YourStrong@Passw0rd123;
        TrustServerCertificate=True;
        ";

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer(connectionString);
        }

        public DbSet<Course> Courses {get; set;}
        public DbSet<Category> Categories {get; set;}
   }
}