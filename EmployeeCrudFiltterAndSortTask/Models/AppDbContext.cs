using Microsoft.EntityFrameworkCore;

namespace EmployeeCrudFiltterAndSortTask.Models
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options): base(options)
        {
        }
        public DbSet<Employeecs> Employees { get; set; }    
        public DbSet<Users> Users { get; set; } 
}
}
