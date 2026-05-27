using Microsoft.EntityFrameworkCore;  

namespace Repositories.Entity
{
    public class AppDbContext : DbContext  
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        
        public DbSet<TaskEntity> Tasks { get; set; } = null!;
    }
}