
using System.ComponentModel.DataAnnotations;

namespace TechStore.Models
{
    public class ProductosDto
    {
        [Required]
        public string Nombre { get; set; } = null!;
        [Required, MaxLength(100)]
        public string Marca { get; set; } = null!;
        [Required, MaxLength(100)]
        public string Categoria { get; set; } = null!;
        [Required]
        public decimal Precio { get; set; }
        [Required, MaxLength(500)]
        public string Descripcion { get; set; } = null!;
        
        public IFormFile? ImagenUrl { get; set; }
    }
}
