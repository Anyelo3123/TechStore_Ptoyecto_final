using System.ComponentModel.DataAnnotations;

namespace TechStore.Models
{
    public class MovimientoInventario
    {
        public int Id { get; set; }

        [Required]
        public int InventarioId { get; set; }
        public Inventario? Inventario { get; set; }

        public DateTime Fecha { get; set; } = DateTime.Now;

        public int Cantidad { get; set; }

        public string Tipo { get; set; } = string.Empty; 

        public string Nota { get; set; } = string.Empty;
    }
}
