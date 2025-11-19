using System.ComponentModel.DataAnnotations;

namespace TechStore.Models
{
    public class RegistroDto
    {
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [MaxLength(100)]
        public string Nombre { get; set; } = null!;

        [Required(ErrorMessage = "El apellido es obligatorio.")]
        [MaxLength(100)]
        public string Apellido { get; set; } = null!;

        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "Debe ingresar un correo válido.")]
        public string Correo { get; set; } = null!;

        [Phone(ErrorMessage = "Número telefónico inválido."), MaxLength(20)]
        public string? NumeroTel { get; set; }

        [Required(ErrorMessage = "La dirección es obligatoria.")]
        [MaxLength(200)]
        public string Direccion { get; set; } = null!;

        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [StringLength(100, MinimumLength = 6)]
        public string Contraseña { get; set; } = null!;

        [Required(ErrorMessage = "Debe confirmar la contraseña.")]
        [Compare("Contraseña", ErrorMessage = "Las contraseñas no coinciden.")]
        public string ConfirmContraseña { get; set; } = null!;
        public string? CodigoAdmin { get; set; }



    }
}
