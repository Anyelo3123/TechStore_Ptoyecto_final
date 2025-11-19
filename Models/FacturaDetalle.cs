using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using TechStore.Models;

public class FacturaDetalle
{
    public int Id { get; set; }

    [Required]
    public int FacturaId { get; set; }
    public Factura? Factura { get; set; }

    [Required]
    public int ProductoId { get; set; }
    public Productos? Producto { get; set; }

    public int Cantidad { get; set; }

    [Precision(16, 2)]
    public decimal PrecioUnitario { get; set; }

    public decimal Subtotal => Cantidad * PrecioUnitario;
}
