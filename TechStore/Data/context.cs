using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TechStore.Models;
namespace TechStore.Context
{
    public class AplicacionDBContext: IdentityDbContext<AplicationUser>
    {
        public AplicacionDBContext(DbContextOptions<AplicacionDBContext> options):base(options)
        {
        }

        public DbSet<Productos> productos { get; set; }
    }
}
