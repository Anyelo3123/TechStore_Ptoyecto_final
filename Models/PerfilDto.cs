using System.ComponentModel.DataAnnotations;

namespace TechStore.Models
{
    public class PerfilDto
    {
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [MaxLength(100)]
        public string Nombre { get; set; } = null!;

        [Required(ErrorMessage = "El apellido es obligatorio.")]
        [MaxLength(100)]
        public string Apellido { get; set; } = null!;

        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress]
        public string Correo { get; set; } = null!;

        [Phone(ErrorMessage = "Número telefónico inválido.")]
        [MaxLength(20)]
        public string? NumeroTel { get; set; }

        [Required]
        [MaxLength(200)]
        public string Direccion { get; set; } = null!;
    }
}
