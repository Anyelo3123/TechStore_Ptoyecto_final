using System.ComponentModel.DataAnnotations;

namespace TechStore.Models
{
    public class Carrito
    {
        public int Id { get; set; }

        [Required]
        public string UsuarioId { get; set; } = string.Empty;

        public AplicationUser? Usuario { get; set; }

        [Required]
        public int ProductoId { get; set; }

        public Productos? Producto { get; set; }

        public int Cantidad { get; set; } 
    }
}
