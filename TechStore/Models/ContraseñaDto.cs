using System.ComponentModel.DataAnnotations;

namespace TechStore.Models
{
    public class ContraseñaDto
    {
        [Required(ErrorMessage = "La contraseña actual es requerida"), MaxLength(100)]
        public string ContraseñaActual { get; set; } = null!;

        [Required(ErrorMessage = "La nueva contraseña es requerida"), MaxLength(100)]
        public string ContraseñaNueva { get; set; } = null!;

        [Required(ErrorMessage = "Es requerido que se comparen las contraseñas!")]
        [Compare("ContraseñaNueva", ErrorMessage = "Las contraseñas no coinciden.")]
        public string ConfirmContraseña { get; set; } = null!;
    }
}
