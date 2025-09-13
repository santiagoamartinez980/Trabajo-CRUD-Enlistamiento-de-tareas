using Microsoft.EntityFrameworkCore;

namespace RegistroDeTareas.Models
{
    public class ApplicationDbContext: DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Tareas> Tareas { get; set; }
        
    }
}
