using System.ComponentModel.DataAnnotations;

namespace TechStore.Models
{
    public class Inventario
    {
        public int Id { get; set; }

        [Required]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        public string Marca { get; set; } = string.Empty;

        [Required]
        public string Categoria { get; set; } = string.Empty;

        [Required]
        public decimal PrecioVenta { get; set; }

        public string ImagenUrl { get; set; } = string.Empty;

        public int Stock { get; set; }

        public bool Publicado { get; set; } = false;
    }
}
