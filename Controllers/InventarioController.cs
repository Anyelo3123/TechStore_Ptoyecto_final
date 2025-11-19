using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using System;
using TechStore.Context;
using TechStore.Models;

public class InventarioController : Controller
{
    private readonly AplicacionDBContext _context;
    private readonly IWebHostEnvironment _env;

    public InventarioController(AplicacionDBContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    public IActionResult Crear()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Crear(InventarioProducto model, IFormFile ImagenFile)
    {
        // 1. Validar que haya imagen
        if (ImagenFile == null || ImagenFile.Length == 0)
        {
            ModelState.AddModelError("ImagenUrl", "Debes seleccionar una imagen.");
            return View(model);
        }

        // 2. Guardar imagen
        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(ImagenFile.FileName);
        var savePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img_device", fileName);

        using (var stream = new FileStream(savePath, FileMode.Create))
        {
            ImagenFile.CopyTo(stream);
        }

        // 3. Asignar la ruta al modelo
        model.ImagenUrl = fileName;

        // 4. Ahora sí validar el resto
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // 5. Guardar en la BD
        _context.InventarioProductos.Add(model);
        _context.SaveChanges();

        TempData["Success"] = "Producto agregado exitosamente al inventario.";

        return RedirectToAction("Index");
    }

    public IActionResult Index()
    {
        var lista = _context.InventarioProductos.ToList();
        return View(lista);
    }

    public IActionResult Publicar(int id)
    {
        var inv = _context.InventarioProductos.FirstOrDefault(x => x.Id == id);

        if (inv == null)
        {
            return NotFound();
        }

        var nuevoProducto = new Productos
        {
            Nombre = inv.Nombre,
            Marca = inv.Marca,
            Categoria = inv.Categoria,
            Precio = inv.PrecioVenta,
            Descripcion = "Producto agregado desde inventario",
            ImagenUrl = inv.ImagenUrl ?? string.Empty,
            FechaPublic = DateTime.Now
        };

        _context.Productos.Add(nuevoProducto);
        _context.SaveChanges();

        TempData["ok"] = "Producto publicado en la tienda correctamente.";

        return RedirectToAction("Index");
    }


    public IActionResult Eliminar(int id)
    {
        var producto = _context.InventarioProductos.Find(id);

        if (producto == null)
        {
            TempData["Error"] = "El producto no existe.";
            return RedirectToAction("Index");
        }

        // Eliminar imagen
        string FullImgPath = _env.WebRootPath + "/img_device/" + producto.ImagenUrl;
        if (System.IO.File.Exists(FullImgPath))
            System.IO.File.Delete(FullImgPath);

        // Eliminar BD
        _context.InventarioProductos.Remove(producto);
        _context.SaveChanges();

        TempData["Success"] = "Producto eliminado del inventario.";

        return RedirectToAction("Index");
    }


}
