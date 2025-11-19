using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechStore.Context;
using TechStore.Models;

[Authorize(Roles = "Usuario")]
public class CarritoController : Controller
{
    private readonly AplicacionDBContext _context;
    private readonly UserManager<AplicationUser> _userManager;

    public CarritoController(AplicacionDBContext context, UserManager<AplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // =====================================================
    // VER CARRITO
    // =====================================================
    public async Task<IActionResult> VerCarrito()
    {
        var user = await _userManager.GetUserAsync(User);

        if (user == null)
            return RedirectToAction("Login", "Cuenta");

        var carrito = await _context.Carrito
            .Include(c => c.Producto)
            .Where(c => c.UsuarioId == user.Id)
            .ToListAsync();

        return View(carrito);
    }

    // =====================================================
    // AGREGAR PRODUCTO AL CARRITO
    // =====================================================
    public async Task<IActionResult> Agregar(int id)
{
    var user = await _userManager.GetUserAsync(User);

    if (user == null)
        return RedirectToAction("Login", "Cuenta");

    var producto = await _context.Productos.FindAsync(id);

    if (producto == null)
        return RedirectToAction("Index", "Tienda");

    var item = await _context.Carrito
        .FirstOrDefaultAsync(c => c.UsuarioId == user.Id && c.ProductoId == id);

    if (item == null)
    {
        item = new Carrito
        {
            UsuarioId = user.Id,
            ProductoId = id,
            Cantidad = 1
        };

        _context.Carrito.Add(item);
    }
    else
    {
        item.Cantidad += 1;
    }

    await _context.SaveChangesAsync();

        TempData["toast"] = "Producto agregado al carrito";
        return RedirectToAction("Index", "Tienda");

    }

    // =====================================================
    // ELIMINAR ÍTEM DEL CARRITO
    // =====================================================
    public async Task<IActionResult> Eliminar(int id)
    {
        var item = await _context.Carrito.FindAsync(id);

        if (item != null)
        {
            _context.Carrito.Remove(item);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction("VerCarrito");
    }

    // =====================================================
    // FINALIZAR COMPRA → CREAR FACTURA + DETALLES + LIMPIAR CARRITO
    // =====================================================
    public async Task<IActionResult> FinalizarCompra()
    {
        var user = await _userManager.GetUserAsync(User);

        if (user == null)
            return RedirectToAction("Login", "Cuenta");

        var carrito = await _context.Carrito
            .Include(c => c.Producto)
            .Where(c => c.UsuarioId == user.Id)
            .ToListAsync();

        if (!carrito.Any())
            return RedirectToAction("VerCarrito");

        // Crear factura
        var factura = new Factura
        {
            UsuarioId = user.Id,
            Fecha = DateTime.Now,
            Total = carrito.Sum(c => c.Cantidad * c.Producto!.Precio)
        };

        _context.Facturas.Add(factura);
        await _context.SaveChangesAsync();  // IMPORTANTE para obtener factura.Id

        // Crear los detalles
        foreach (var item in carrito)
        {
            var detalle = new FacturaDetalle
            {
                FacturaId = factura.Id,
                ProductoId = item.ProductoId,
                Cantidad = item.Cantidad,
                PrecioUnitario = item.Producto!.Precio
            };

            _context.FacturaDetalles.Add(detalle);
        }

        // Vaciar carrito
        _context.Carrito.RemoveRange(carrito);
        await _context.SaveChangesAsync();

        // 🔥 REDIRECCIÓN NUEVA
        return RedirectToAction("CompraCompletada", new { id = factura.Id });
    }

    // =====================================================
    // VER FACTURA
    // =====================================================
    public async Task<IActionResult> Factura(int id)
    {
        var user = await _userManager.GetUserAsync(User);

        var factura = await _context.Facturas
            .Include(f => f.Usuario)
            .Include(f => f.Detalles)
                .ThenInclude(d => d.Producto)
            .FirstOrDefaultAsync(f => f.Id == id && f.UsuarioId == user!.Id);

        if (factura == null)
            return RedirectToAction("Historial");

        return View(factura);
    }

    // =====================================================
    // HISTORIAL DE FACTURAS
    // =====================================================
    public async Task<IActionResult> Historial()
    {
        var user = await _userManager.GetUserAsync(User);

        var historial = await _context.Facturas
            .Where(f => f.UsuarioId == user!.Id)
            .OrderByDescending(f => f.Fecha)
            .ToListAsync();

        // TOTAL GLOBAL COMPRADO
        ViewBag.TotalComprado = historial.Sum(f => f.Total);

        return View(historial);
    }

    // =====================================================
    // 🔥 NUEVA ACCIÓN → PANTALLA DE COMPRA COMPLETADA
    // =====================================================
    public IActionResult CompraCompletada(int id)
    {
        return View("CompraCompletada", id);
    }


    [HttpPost]
    public async Task<IActionResult> LimpiarHistorial()
    {
        var user = await _userManager.GetUserAsync(User);

        // Obtener todas las facturas del usuario
        var facturas = await _context.Facturas
            .Where(f => f.UsuarioId == user!.Id)
            .ToListAsync();

        if (facturas.Any())
        {
            // Borrar los detalles primero
            var detalles = _context.FacturaDetalles
                .Where(d => facturas.Select(f => f.Id).Contains(d.FacturaId));

            _context.FacturaDetalles.RemoveRange(detalles);

            // Luego borrar las facturas
            _context.Facturas.RemoveRange(facturas);

            await _context.SaveChangesAsync();
        }

        TempData["HistorialLimpiado"] = "Historial de compras eliminado correctamente.";

        return RedirectToAction("Historial");
    }



}
