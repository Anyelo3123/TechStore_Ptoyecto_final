using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace TechStore.Models
{
    public class Productos
    {
        public int Id { get; set; }
        [MaxLength(100)]
        public string Nombre { get; set; } = null!;
        [MaxLength(100)]
        public string Marca { get; set; } = null!;
        [MaxLength(100)]
        public string Categoria { get; set; } = null!;
        [Precision (16, 2)]
        public decimal Precio { get; set; }
        [MaxLength(500)]
        public string Descripcion { get; set; } = null!;
        [MaxLength(100)]
        public string ImagenUrl { get; set; } = null!;
        public DateTime FechaPublic { get; set; }
    }
}
