using System.ComponentModel.DataAnnotations;

namespace TechStore.Models
{
    public class PerfilDto
    {
        [Required(ErrorMessage = "El nombre es obligatorio en este campo."), MaxLength(100)]
        public string Nombre { get; set; } = null!;
        [Required(ErrorMessage = "El apellido es obligatorio en este campo."), MaxLength(100)]
        public string Apellido { get; set; } = null!;
        [Required(ErrorMessage = "El correo es obligatorio en este campo."), EmailAddress]
        public string Correo { get; set; } = null!;
        [Phone(ErrorMessage = "El formato del número telefónico no es válido."), MaxLength(20)]
        public string? NumeroTel { get; set; }
        [Required, MaxLength(200)]
        public string Direccion { get; set; } = null!;

    }
}
