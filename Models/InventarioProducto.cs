using System.ComponentModel.DataAnnotations;

public class InventarioProducto
{
    public int Id { get; set; }

    [Required]
    public string Nombre { get; set; } = null!;

    [Required]
    public string Marca { get; set; } = null!;

    [Required]
    public string Categoria { get; set; } = null!;

    [Required]
    public decimal PrecioVenta { get; set; }

    public string? ImagenUrl { get; set; }


    [Required]
    public int Stock { get; set; }
}
