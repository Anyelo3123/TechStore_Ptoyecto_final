using System.ComponentModel.DataAnnotations;

namespace TechStore.Models
{
    public class LoginDto
    {
        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "Debe ingresar un correo válido.")]
        public string CorreoElectronico { get; set; } = null!;

        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [DataType(DataType.Password)]
        public string Contraseña { get; set; } = null!;

        public bool Recordarme { get; set; }
    }
}
