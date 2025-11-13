using System.ComponentModel.DataAnnotations;

namespace TechStore.Models
{
    public class LoginDto
    {
        [Required]
        public string CorreoElectronico { get; set; } = null!;
        [Required]
        public string Contraseña { get; set; } = null!;
        public bool Recordarme { get; set; }

    }
}
