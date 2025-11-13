using Microsoft.AspNetCore.Identity;

namespace TechStore.Models
{
    public class AplicationUser: IdentityUser
    {
        public string? Nombre { get; set; }
        public string? Apellido { get; set; }
        public string? Direccion { get; set; }
        public DateTime FechaIngreso { get; set; }
    }
}
