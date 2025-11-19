using System.ComponentModel.DataAnnotations;

namespace TechStore.Models
{
    public class ContraseñaDto
    {
        [Required(ErrorMessage = "Debe ingresar la contraseña actual.")]
        [DataType(DataType.Password)]
        public string ContraseñaActual { get; set; } = null!;

        [Required(ErrorMessage = "Debe ingresar una nueva contraseña.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres.")]
        [DataType(DataType.Password)]
        public string ContraseñaNueva { get; set; } = null!;

        [Required(ErrorMessage = "Debe confirmar la contraseña.")]
        [DataType(DataType.Password)]
        [Compare("ContraseñaNueva", ErrorMessage = "Las contraseñas no coinciden.")]
        public string ConfirmContraseña { get; set; } = null!;
    }
}
