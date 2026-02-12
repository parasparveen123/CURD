using Microsoft.EntityFrameworkCore;

namespace CURD.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // This creates the "Students" table in the database
        public DbSet<Student> Students { get; set; }
    }
    
    
}
