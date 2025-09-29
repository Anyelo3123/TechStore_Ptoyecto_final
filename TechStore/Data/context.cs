using Microsoft.EntityFrameworkCore;
using TechStore.Models;
namespace TechStore.Context
{
    public class AplicacionDBContext: DbContext
    {
        public AplicacionDBContext(DbContextOptions<AplicacionDBContext> options):base(options)
        {
        }

        public DbSet<Productos> productos { get; set; }
    }
}
