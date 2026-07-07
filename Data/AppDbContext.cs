using Microsoft.EntityFrameworkCore;
using ThreeTasksWpfApp.Models;

namespace ThreeTasksWpfApp.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Employee> Employees => Set<Employee>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Server=.\SQLEXPRESS;Database=ThreeTasksWpfAppDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}