using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using TechStore.Models;

public class Factura
{
    public int Id { get; set; }

    [Required]
    public string UsuarioId { get; set; } = string.Empty;

    public AplicationUser? Usuario { get; set; }

    public DateTime Fecha { get; set; } = DateTime.Now;

    [Precision(16, 2)]
    public decimal Total { get; set; }

    public ICollection<FacturaDetalle> Detalles { get; set; } = new List<FacturaDetalle>();
}
